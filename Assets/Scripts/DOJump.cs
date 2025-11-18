using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class DoTween : MonoBehaviour
{
    [Header("UI First Scenario1 Buttons")]
    [SerializeField] private Button resetButton;
    [SerializeField] private Button playButton;

    [Header("Jump Settings")]
    [SerializeField] private Vector3 endValue;
    [SerializeField] private float jumpPower;
    [SerializeField] private int numJumps;
    [SerializeField] private float duration;
    [SerializeField] private bool snapping;
    
    private Tween currentTween;
    private Vector3 startPosition;

    private void Start() {
        startPosition = transform.position;    
    }

    private void OnEnable() {
        if (resetButton != null) resetButton.onClick.AddListener(ResetTween);
        if (playButton != null) playButton.onClick.AddListener(DOJump);
    }

    private void ResetTween() {
        // Si hay un tween activo, lo eliminamos
        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();

        // Volver a posición inicial
        transform.position = startPosition;
    }
    private void DOJump(){
        //Si existe un tween anterior lo eliminamos antes de ejecutar el nuevo para sobreescribirlo
        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();
        //Creamos nuevo tween
        currentTween = transform.DOJump(endValue, jumpPower, numJumps, duration, snapping);
    }

}
