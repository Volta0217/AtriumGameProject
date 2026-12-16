using UnityEngine;

public class parallaxscroller : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 1f;
    [SerializeField] private float direction = -1f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        transform.position += Vector3.up * (direction * scrollSpeed * Time.deltaTime);
    }
}