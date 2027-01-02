
using UnityEngine;

public class HoverEffect : MonoBehaviour
{
    public float hoverSize = 1.15f;
    public float smoothSpeed = 10f;

    private Vector3 originalSize;
    private Vector3 targetSize;

    private void Start()
    {
        originalSize = transform.localScale;
        targetSize = originalSize;
    }

    private void OnMouseEnter()
    {
        targetSize = originalSize * hoverSize;
    }

    private void OnMouseExit()
    {
        targetSize = originalSize;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetSize,
            Time.unscaledDeltaTime * smoothSpeed
        );
    }
}
