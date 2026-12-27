
using UnityEngine;

public class SafeZone : MonoBehaviour
{
    public float startRadius = 500f;
    public float endRadius = 20f;
    public float shrinkSpeed = 2f;

    private float currentRadius;

    void Start()
    {
        currentRadius = startRadius;
        UpdateZone();
    }

    void Update()
    {
        if (currentRadius > endRadius)
        {
            currentRadius -= shrinkSpeed * Time.deltaTime;
            currentRadius = Mathf.Max(currentRadius, endRadius);
            UpdateZone();
        }
    }

    void UpdateZone()
    {
        transform.localScale = new Vector3(
            currentRadius * 2,
            1,
            currentRadius * 2
        );
    }
}
