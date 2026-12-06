
using UnityEngine;

public class MenuAnchorFollower : MonoBehaviour
{
    [Header("Referência da câmera XR")]
    [SerializeField] private Transform cameraXR;

    private Vector3 offsetInicial;
    private bool inicializado = false;

    private void Start()
    {
        // Verifica se a câmera foi configurada no Inspector.
        if (cameraXR == null && Camera.main != null)
        {
            cameraXR = Camera.main.transform;
        }

        if (cameraXR == null)
        {
            Debug.LogError(
                "MenuAnchorFollower: câmera XR não configurada.",
                this
            );

            enabled = false;
            return;
        }

        // Guarda a distância e a direção iniciais
        // entre a câmera e o MenuAnchor.
        offsetInicial = transform.position - cameraXR.position;

        inicializado = true;
    }

    private void LateUpdate()
    {
        if (!inicializado || cameraXR == null)
            return;

        // Atualiza somente a posição.
        // A rotação original do MenuAnchor permanece intacta.
        transform.position = cameraXR.position + offsetInicial;
    }
}
