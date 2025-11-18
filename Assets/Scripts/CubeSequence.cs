using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class CubeSequence : MonoBehaviour {

    [Header("UI Second Scenario")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button resetButton;
    [Header("Cube Transform positions")]
    [SerializeField] private Transform cube1;
    [SerializeField] private Transform cube2;

    // Initial positions
    private Vector3 startPositionCube1;
    private Vector3 startPositionCube2;

    private Sequence seqInteraction;

    private void OnEnable() {
        playButton.onClick.AddListener(PlaySequence);
        resetButton.onClick.AddListener(ResetSequence);
    }
    private void Start() {
        // Store original positions
        startPositionCube1 = cube1.position;
        startPositionCube2 = cube2.position;

        CreateSequence();
    }
    private void OnDisable() {
        playButton.onClick.RemoveListener(PlaySequence);
        resetButton.onClick.RemoveListener(ResetSequence);
    }
    private void CreateSequence() {
        seqInteraction = DOTween.Sequence();

        //1. Mueve el cubo con DoMove 2 posiciones con una tiempo de 2 segundos
        seqInteraction.Append(cube1.DOMoveX(startPositionCube1.x + 2, 1f));

        // 2. Mueve el cubo2 hacía arriba 1 posicion durante 1 segundo
        seqInteraction.Join(cube2.DOMoveY(startPositionCube2.y + 1, 1f));

        // 3.Rota el cubo2 creando el efecto de giro, ya que gira 180 grados en el eje y
        seqInteraction.Append(cube1.DORotate(new Vector3(0, 180, 0), 1f));

        /* 4.Efecto de punch de escala del cubo2, crea el efecto de que se escala duranto 1 segundo,
         sucede a la vez del giro(paso3)*/
        seqInteraction.Join(cube2.DOPunchScale(Vector3.one * 0.3f, 1f));

        // 5.cubo1 se mueve al cubo2
        seqInteraction.Append(cube1.DOMove(cube2.position, 1f));
        //Pause para que en el Start no se inicie la sequencia
        seqInteraction.Pause();
        //Evitamos que DoTween elimine la sequencia al finalizar para usarla mas tarde
        seqInteraction.SetAutoKill(false);
    }

    private void PlaySequence() {
        seqInteraction.Restart();
    }

    private void ResetSequence() {
        DOTween.Kill(seqInteraction);

        cube1.position = startPositionCube1;
        cube2.position = startPositionCube2;

        cube1.rotation = Quaternion.identity;
        cube2.rotation = Quaternion.identity;

        cube1.localScale = Vector3.one;
        cube2.localScale = Vector3.one;

        CreateSequence();
    }
}
