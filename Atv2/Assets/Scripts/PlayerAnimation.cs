using UnityEngine;
using DG.Tweening;

public class PlayerAnimation : MonoBehaviour
{
    public float duration = 2;
    public Ease ease = Ease.Linear;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.DOMoveX(3, duration).SetEase(ease);
        //transform.DOMoveX(-2.5, duration * 2).SetEase(ease);
        //transform.DOMoveX(0, duration).SetEase(ease);
    }
}
