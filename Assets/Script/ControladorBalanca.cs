using UnityEngine;

public class ControladorBalanca : MonoBehaviour
{
    public Transform barraBalanca;

    // Armazena o torque atual de cada lado
    public float torqueEsquerdo = 0f;
    public float torqueDireito = 0f;

    void Update()
    {
        // Calcula a diferença de peso entre os lados
        float diferencaTorque = torqueDireito - torqueEsquerdo;

        // Define um ângulo alvo com base na diferença (limitado entre -20 e 20 graus)
        float anguloAlvo = Mathf.Clamp(diferencaTorque * 5f, -20f, 20f);

        // Rotaciona a barra suavemente até o ângulo calculado
        float zRot = Mathf.Lerp(barraBalanca.eulerAngles.z, anguloAlvo, Time.deltaTime * 5f);
        barraBalanca.rotation = Quaternion.Euler(0, 0, zRot);
    }
}
