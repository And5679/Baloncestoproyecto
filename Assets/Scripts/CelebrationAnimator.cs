using UnityEngine;

public class CelebrationAnimator : MonoBehaviour
{
    private RectTransform rt;
    private float timer;

    void OnEnable()
    {
        rt = GetComponent<RectTransform>();
        timer = 0f;
        if (rt != null) rt.localScale = Vector3.zero;
    }

    void Update()
    {
        if (rt == null) return;
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / 0.35f);
        float scale;
        if (t < 0.6f)
            scale = Mathf.Lerp(0f, 1.15f, t / 0.6f);
        else
            scale = Mathf.Lerp(1.15f, 1f, (t - 0.6f) / 0.4f);
        rt.localScale = Vector3.one * scale;
    }
}
