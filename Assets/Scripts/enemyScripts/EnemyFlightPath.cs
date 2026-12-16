
using UnityEngine;

public class EnemyFlightPath : MonoBehaviour
{
    public enum ExitSide
    {
        Left,
        Right
    }

    [Header("Exit Direction")]
    [SerializeField] private ExitSide exitSide = ExitSide.Right;

    [Header("Vertical Entry")]
    [SerializeField] private float entryDistance = 5f;
    [SerializeField] private float entrySpeed = 3f;

    [Header("Pause")]
    [SerializeField] private float waitTime = 1f;

    [Header("Curved Exit")]
    [SerializeField] private float exitDuration = 3f;
    [SerializeField] private float exitHorizontalDistance = 8f;
    [SerializeField] private float exitVerticalDistance = 8f;

    [SerializeField] private float horizontalCurve = 3f;
    [SerializeField] private float verticalCurve = 4f;
    [SerializeField] private float exitVariation = 1.5f;

    private enum FlightState
    {
        Entering,
        Waiting,
        Exiting
    }

    private FlightState state;

    private Vector3 entryEnd;

    private Vector3 p0;
    private Vector3 p1;
    private Vector3 p2;
    private Vector3 p3;

    private float timer;

    private void OnEnable()
    {
        Vector3 entryStart = transform.position;

        entryEnd = entryStart +
                   Vector3.down * entryDistance;

        state = FlightState.Entering;
        timer = 0f;
    }

    private void Update()
    {
        switch (state)
        {
            case FlightState.Entering:
                MoveDown();
                break;

            case FlightState.Waiting:
                WaitAtPosition();
                break;

            case FlightState.Exiting:
                FollowExitCurve();
                break;
        }
    }

    private void MoveDown()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            entryEnd,
            entrySpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, entryEnd) < 0.01f)
        {
            transform.position = entryEnd;

            state = FlightState.Waiting;
            timer = 0f;
        }
    }

    private void WaitAtPosition()
    {
        timer += Time.deltaTime;

        if (timer >= waitTime)
        {
            StartExitCurve();
        }
    }

    private void StartExitCurve()
    {
        float direction = exitSide == ExitSide.Right ? 1f : -1f;

        p0 = transform.position;

        float variation = Random.Range(-exitVariation, exitVariation);

        p3 = p0 + new Vector3(
            direction * (exitHorizontalDistance + variation),
            exitVerticalDistance,
            0f);

        // Initial horizontal movement
        p1 = p0 + new Vector3(
            direction * horizontalCurve,
            0f,
            0f
        );

        // Controls the final upward turn
        p2 = p3 + new Vector3(
            -direction * 2f,
            -verticalCurve,
            0f
        );

        state = FlightState.Exiting;
        timer = 0f;
    }

    private void FollowExitCurve()
    {
        timer += Time.deltaTime;

        float t = Mathf.Clamp01(timer / exitDuration);
        float u = 1f - t;

        Vector3 position =
            u * u * u * p0 +
            3f * u * u * t * p1 +
            3f * u * t * t * p2 +
            t * t * t * p3;

        transform.position = position;

        if (t >= 1f)
        {
            gameObject.SetActive(false);
        }
    }
}
