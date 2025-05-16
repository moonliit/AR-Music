using UnityEngine;

public class Stage : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SnapDown(Vector3 position)
    {
        Transform parent = transform.parent;

        if (parent == null)
        {
            Debug.LogWarning("SnapToGround: No parent found to snap.");
            return;
        }

        RaycastHit hit;
        if (Physics.Raycast(position, Vector3.down, out hit, Mathf.Infinity))
        {
            parent.position = hit.point;

            Rigidbody rb = parent.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.useGravity = false;
                rb.constraints = RigidbodyConstraints.FreezeAll;
            }
        }
        else
        {
            Debug.LogWarning("SnapToGround: No ground detected below.");
        }
    }
}
