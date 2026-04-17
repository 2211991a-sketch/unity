using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Range(0, 20), SerializeField, Tooltip("Velocidad Lineal del coche")]

    public float speed = 100f;

    [Range(0, 25), SerializeField, Tooltip("Velocidad del giro del coche")]

    public float turnSpeed = 1000f;

    public float horizontalInput, verticalInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        this.transform.Translate(speed * Time.deltaTime * Vector3.forward);
        transform.Rotate(turnSpeed * Time.deltaTime * Vector3.up * horizontalInput);

    }
}
