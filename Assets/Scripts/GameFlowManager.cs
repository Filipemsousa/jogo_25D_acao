using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameFlowManager : MonoBehaviour
{
    [Header("Painéis do Canvas")]
    public GameObject startMenuPanel;
    public GameObject cutscenePanel;
    public GameObject hudPanel;
    public GameObject victoryPanel;
    public GameObject gameOverPanel;
    public TMP_Text readyText; // caso role de inserir um texto "READY?" dentro do CutscenePanel, em ref a megaman

    [Header("Controladores e Animação")]
    public PlayerCombatMovement playerMovement;
    public WaveSpawner waveSpawner;
    public Animator playerAnimator; // linkar o objeto Visual-Player pra cutscene da meditacao

    [Header("Câmera e Pontos da Cutscene")]
    public Camera mainCamera;
    public Transform menuCameraTarget;    // Ponto no alto (Lua, estrelas e templo) - meu inicial
    public Transform closeupCameraTarget; // Ponto próximo do Player - Momento meditando

    [Header("Tempos da Cutscene (Segundos)")]
    public float descendDuration = 2.2f;  // Tempo da câmera descendo até o Player
    public float meditatePause = 0.6f;    // Pausa dramática no close antes de levantar
    public float pulloutDuration = 1.8f;  // Tempo afastando enquanto ele levanta
    public float readyDuration = 0.8f;    // Tempo exibindo "READY?" antes da luta (se rolar)

    private Vector3 gameplayCamPos;
    private Quaternion gameplayCamRot;
    private bool isInCutscene = false;
    private Coroutine cutsceneRoutine;

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;

        // Memoriza a posição exata de combate já configurada na Main Camera
        if (mainCamera != null)
        {
            gameplayCamPos = mainCamera.transform.position;
            gameplayCamRot = mainCamera.transform.rotation;

            // Move a câmera para o alto para exibir o Menu Inicial
            if (menuCameraTarget != null)
            {
                mainCamera.transform.position = menuCameraTarget.position;
                mainCamera.transform.rotation = menuCameraTarget.rotation;
            }
        }

        // Coloca o personagem sentado meditando desde a tela inicial
        SetPlayerMeditating(true);

        SetPanelState(startMenuPanel, true);
        SetPanelState(cutscenePanel, false);
        SetPanelState(hudPanel, false);
        SetPanelState(victoryPanel, false);
        SetPanelState(gameOverPanel, false);
        if (readyText != null) readyText.gameObject.SetActive(false);

        if (playerMovement != null) playerMovement.enabled = false;
        if (waveSpawner != null) waveSpawner.enabled = false;
    }

    void Update()
    {
        if (!isInCutscene) return;

        bool skipPressed = false;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null &&
            (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame))
            skipPressed = true;
        if (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)
            skipPressed = true;
#else
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            skipPressed = true;
#endif

        if (skipPressed)
        {
            if (cutsceneRoutine != null) StopCoroutine(cutsceneRoutine);
            SkipToGameplay();
        }
    }

    public void OnStartButtonClicked()
    {
        SetPanelState(startMenuPanel, false);
        cutsceneRoutine = StartCoroutine(PlayIntroCutscene());
    }

    private IEnumerator PlayIntroCutscene()
    {
        isInCutscene = true;
        SetPanelState(cutscenePanel, true);

        // 1. Câmera desce do céu/templo até o close no Player meditando
        if (mainCamera != null && closeupCameraTarget != null)
        {
            yield return MoveCameraSmooth(
                mainCamera.transform.position, closeupCameraTarget.position,
                mainCamera.transform.rotation, closeupCameraTarget.rotation,
                descendDuration
            );
        }

        // 2. Breve pausa mostrando o personagem meditando mais de perto
        yield return new WaitForSeconds(meditatePause);

        // 3. Personagem começa a se levantar enquanto a câmera afasta para o enquadramento de luta
        SetPlayerMeditating(false);

        if (mainCamera != null)
        {
            yield return MoveCameraSmooth(
                mainCamera.transform.position, gameplayCamPos,
                mainCamera.transform.rotation, gameplayCamRot,
                pulloutDuration
            );
        }

        // 4. Exibe "READY?" por um instante antes de liberar os inimigos
        if (readyText != null)
        {
            readyText.gameObject.SetActive(true);
            yield return new WaitForSeconds(readyDuration);
            readyText.gameObject.SetActive(false);
        }

        StartGameplay();
    }

    private IEnumerator MoveCameraSmooth(Vector3 startPos, Vector3 endPos, Quaternion startRot, Quaternion endRot, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            // SmoothStep cria aceleração e desaceleração suaves na câmera
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.transform.position = Vector3.Lerp(startPos, endPos, smoothT);
            mainCamera.transform.rotation = Quaternion.Slerp(startRot, endRot, smoothT);
            yield return null;
        }

        mainCamera.transform.position = endPos;
        mainCamera.transform.rotation = endRot;
    }

    private void SkipToGameplay()
    {
        if (mainCamera != null)
        {
            mainCamera.transform.position = gameplayCamPos;
            mainCamera.transform.rotation = gameplayCamRot;
        }
        SetPlayerMeditating(false);
        if (readyText != null) readyText.gameObject.SetActive(false);
        StartGameplay();
    }

    public void StartGameplay()
    {
        isInCutscene = false;
        SetPanelState(cutscenePanel, false);
        SetPanelState(hudPanel, true);

        if (playerMovement != null) playerMovement.enabled = true;
        if (waveSpawner != null) waveSpawner.enabled = true;
    }

    public void ShowVictory()
    {
        if (playerMovement != null) playerMovement.enabled = false;
        SetPanelState(victoryPanel, true);
    }

    public void ShowGameOver()
    {
        SetPanelState(gameOverPanel, true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetPlayerMeditating(bool meditating)
    {
        if (playerAnimator == null) return;
        foreach (AnimatorControllerParameter param in playerAnimator.parameters)
        {
            if (param.name == "IsMeditating")
            {
                playerAnimator.SetBool("IsMeditating", meditating);
                return;
            }
        }
    }

    private void SetPanelState(GameObject panel, bool active)
    {
        if (panel != null)
            panel.SetActive(active);
    }
}