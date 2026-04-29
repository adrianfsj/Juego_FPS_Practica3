using UnityEngine;

public class GunAim : MonoBehaviour
{
    [SerializeField] private Vector3 hipPosition = new Vector3(0.285f, -0.222f, 0.446f);
    [SerializeField] private Vector3 aimPosition = new Vector3(0.0f, -0.1f, 0.4f);
    [SerializeField] private float aimSpeed = 10f;

    private bool isAiming;

    void Start()
    {
        transform.localPosition = hipPosition;
    }

    void Update()
    {
        isAiming = Input.GetMouseButton(1);

        Vector3 targetPosition;
        if (isAiming)
        {
            targetPosition = aimPosition;
            
            
        }
        else
        {
            targetPosition = hipPosition;
        }

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            aimSpeed * Time.deltaTime
        );

        
    }
}
