using UnityEngine;

public class FrameRateUnlimiter : MonoBehaviour

{
    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 144;
    }
}
