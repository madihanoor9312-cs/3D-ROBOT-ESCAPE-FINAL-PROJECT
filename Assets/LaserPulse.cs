using UnityEngine;

public class LaserPulse : MonoBehaviour
{
    public float activeTime = 2.0f;
    public float inactiveTime = 1.5f;
    public bool startActive = true;

    private Collider col;
    private Renderer rend;
    private float timer;
    private bool isOn;

    void Start()
    {
        col = GetComponent<Collider>();
        rend = GetComponent<Renderer>();
        isOn = startActive;
        timer = isOn ? activeTime : inactiveTime;
        ApplyState();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            isOn = !isOn;
            timer = isOn ? activeTime : inactiveTime;
            ApplyState();
        }
    }

    private void ApplyState()
    {
        if (col != null) col.enabled = isOn;
        if (rend != null) rend.enabled = isOn;
    }
}