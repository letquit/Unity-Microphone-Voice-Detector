using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MicrophoneDetector : MonoBehaviour
{
    public Image volumeMeter;
    public Slider sensitivitySlider;
    
    public float sensitivity = 1f;

    public int sampleSize = 256;

    public float triggerThreshold = 0.5f;

    public UnityEvent<float> onVolumeChange;

    private AudioClip _micClip;
    private string _micName;
    private float[] _samples;

    private void Start()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogWarning("Microphone device not found");
            enabled = false;
            return;
        }

        _micName = Microphone.devices[0];

        _micClip = Microphone.Start(_micName, true, 10, 16000);

        _samples = new float[sampleSize];
    }

    private void Update()
    {
        float volume = GetVolume01();

        if (volume > triggerThreshold)
        {
            onVolumeChange?.Invoke(volume);
        }
        
        volumeMeter.fillAmount = volume;
        volumeMeter.color = Color.Lerp(Color.green, Color.red, volume);
    }

    public void ChangeSensitivitySliderEvent()
    {
        sensitivity = sensitivitySlider.value;
    }

    public float GetVolume01()
    {
        int micPosition = Microphone.GetPosition(_micName) - sampleSize;

        if (micPosition < 0)
            return 0f;

        _micClip.GetData(_samples, micPosition);

        float level = 0f;

        for (int i = 0; i < sampleSize; i++)
        {
            level += Mathf.Abs(_samples[i]);
        }

        level /= sampleSize;

        level *= sensitivity;

        level = (float)System.Math.Round((double)level, 1);

        level = Mathf.Clamp01(level);

        return level;
    }
}
