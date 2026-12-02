using UnityEngine;
using DG.Tweening;

public class Shake : MonoBehaviour
{
    [SerializeField] float duration = 1f;
    [SerializeField] float strength = 0.3f;
    [SerializeField] int vibrato = 15;

    Vector3 origin;
    Tween tween;

    void Awake()
    {
        origin = transform.position;
    }
    public void Shaking()
    {
        tween?.Kill();
        transform.position = origin;

        tween = transform
            .DOShakePosition(duration, strength, vibrato)
            .SetUpdate(UpdateType.Fixed)
            .OnComplete(() => transform.position = origin);
    }
}