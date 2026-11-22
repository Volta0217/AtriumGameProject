using System.Collections;
using UnityEngine;

public class EnemyFlightPath : MonoBehaviour
{
        [Header("Vertical Entry")]
    [SerializeField] private float entryDistance = 3f;
    [SerializeField] private float entrySpeed = 3f;

    [Header("Pause")]
    [SerializeField] private float waitTime = 1f;

    [Header("Curved Exit")]
    [SerializeField] private Vector2 exitOffset = new Vector2(8f, 8f);
    [SerializeField] private float exitDuration = 3f;

    [SerializeField] private Vector2 firstControlPoint = new Vector2(2f, 0f);
    [SerializeField] private Vector2 secondControlPoint = new Vector2(-1.5f, -3f);

    private enum FlightState
    {
        Entering,
        Waiting,
        Exiting
    }

    private FlightState state;

    private Vector3 entryStart;
    private Vector3 entryEnd;

    private Vector3 p0;
    private Vector3 p1;
    private Vector3 p2;
    private Vector3 p3;

    private float timer;

    private void start()
    {
        entryStart = transform.position;
        entryEnd = entryStart + Vector3.down * entryDistance;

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
        p0 = transform.position;
        p3 = p0 + (Vector3)exitOffset;

        // Controls the initial direction of the curve.
        p1 = p0 + (Vector3)firstControlPoint;

        // Controls how the curve bends towards its exit.
        p2 = p3 + (Vector3)secondControlPoint;

        state = FlightState.Exiting;
        timer = 0f;
    }

    private void FollowExitCurve()
    {
        timer += Time.deltaTime;

        float t = Mathf.Clamp01(timer / exitDuration);

        // Cubic Bezier curve.
        float u = 1f - t;

        Vector3 position =
            u * u * u * p0 +
            3f * u * u * t * p1 +
            3f * u * t * t * p2 +
            t * t * t * p3;

        transform.position = position;

        if (t >= 1f)
        {
            Destroy(gameObject);
        }
    }
}
