using UnityEngine;

public class VoiceMove : MonoBehaviour
{
    public float distanceMultiplier = 1f;
    public Vector3 moveDirection = Vector3.forward;

    public void Move(float volume)
    {
        float distance = volume * distanceMultiplier;
        
        transform.Translate(moveDirection * distance * Time.deltaTime, Space.Self);
    }
}
