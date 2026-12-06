using UnityEngine;

public class ResetPosition : MonoBehaviour
{
    private Vector3 originalPosition;

    void Awake() =>  originalPosition = transform.position;
 
    public void ResetToOriginalPosition() => transform.position = originalPosition;    
}
