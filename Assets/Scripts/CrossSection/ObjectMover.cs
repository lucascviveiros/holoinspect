using UnityEngine;
using UnityEngine.UI;


public class ObjectMover : MonoBehaviour
{	
    public Transform pointA; 
    public Transform pointB; 
    public MixedReality.Toolkit.UX.Slider MRSLider; 

    void Update()
    {
        if (MRSLider != null)
        {
            float normalizedValue = MRSLider.NormalizedValue;  
            transform.position = Vector3.Lerp(pointA.position, pointB.position, normalizedValue);
        }
    }
}
