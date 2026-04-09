using UnityEngine;

public class CheckpointController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public CheckpointController next;
    public MeshRenderer left;
    public MeshRenderer right;
    public bool isFirstCheckpoint;

    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        VehicleController vehicle = other.gameObject.GetComponent<VehicleController>();
        if (vehicle != null && vehicle.target == this)
        {
            vehicle.target = next;

            next.left.materials[0].color = Color.red;
            next.right.materials[0].color = Color.red;
            left.materials[0].color = Color.white;
            right.materials[0].color = Color.white;

            if (vehicle.firstCheckpointHit == null)
            {
                vehicle.firstCheckpointHit = this;
            }
            else if (vehicle.firstCheckpointHit == this)
            {
                Debug.Log("Lap increased");
                vehicle.lapsDriven++;
                vehicle.starttime = Time.time;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
