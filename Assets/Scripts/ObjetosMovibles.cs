using UnityEngine;

public class ObjetosMovibles : MonoBehaviour
{
    [Header("Configuración de Velocidad")]
    public float velocidadAvance = 5.0f; // Velocidad hacia adelante (eje Z)
    public float velocidadZigZag = 2.0f; // Qué tan rápido cambia de lado a lado
    public float amplitudZigZag = 2.0f;  // Qué tan lejos se mueve a los lados

    private Vector3 posicionInicial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Guardamos la posición inicial para tener una referencia local
        posicionInicial = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // 1. Mover hacia adelante constantemente
        transform.Translate(Vector3.forward * velocidadAvance * Time.deltaTime);

        // 2. Calcular el movimiento de zigzag en X usando PingPong
        // Mathf.PingPong oscila entre 0 y la amplitudZigZag
        float zigzag = Mathf.PingPong(Time.time * velocidadZigZag, amplitudZigZag);

        // Ajustamos para que oscile alrededor del centro en lugar de 0 a amplitud
        float offsetHorizontal = zigzag - (amplitudZigZag / 2f);

        // 3. Aplicar el movimiento lateral sin perder la posición Z que lleva
        Vector3 nuevaPosicion = transform.position;
        nuevaPosicion.x = posicionInicial.x + offsetHorizontal;
        transform.position = nuevaPosicion;
    }
}
