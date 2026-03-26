using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform mainCamTransform;

    private void Start()
    {
        if (Camera.main != null)
            this.mainCamTransform = Camera.main.transform;
    }

    private void LateUpdate()
    {
        if (this.mainCamTransform == null) return;

        this.transform.LookAt(transform.position + this.mainCamTransform.rotation * Vector3.forward, this.mainCamTransform.rotation * Vector3.up);
    }
}