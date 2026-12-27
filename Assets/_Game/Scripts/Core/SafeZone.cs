
using UnityEngine;

public class SafeZone : MonoBehaviour
{
    [Header("Safe Zone Settings")]
    public float startRadius = 500f;
    public float endRadius = 50f;
    public float shrinkDuration = 300f;

    private float elapsedTime;

    public float CurrentRadius { get; private set; }

    void Start()
    {
        CurrentRadius = startRadius;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        float progress = Mathf.Clamp01(
            elapsedTime / shrinkDuration
        );

        CurrentRadius = Mathf.Lerp(
            startRadius,
            endRadius,
            progress
        );
    }

    public bool IsOutside(Vector3 playerPosition)
    {
        Vector2 player = new Vector2(
            playerPosition.x,
            playerPosition.z
        );

        Vector2 center = new Vector2(
            transform.position.x,
            transform.position.z
        );

        return Vector2.Distance(player, center) > CurrentRadius;
    }
}
