
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class MainMenuController : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject mainPanel;
    public GameObject optionsPanel;

    [Header("Opciones")]
    public TMP_Dropdown resolutionDropdown;
    public Slider brightnessSlider;
    public Slider volumeSlider;

    [Header("Brillo")]
    public Image brightnessOverlay;

    private Resolution[] resolutions;
    private bool changingResolution = false;

    void Start()
    {
        // Mostrar el menu principal
        mainPanel.SetActive(true);
        optionsPanel.SetActive(false);

        // Cargar resoluciones
        LoadResolutions();

        // Cargar brillo guardado
        brightnessSlider.minValue = 0f;
        brightnessSlider.maxValue = 1f;
        brightnessSlider.value =
            PlayerPrefs.GetFloat("Brightness", 1f);

        // Cargar volumen guardado
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        volumeSlider.value =
            PlayerPrefs.GetFloat("Volume", 1f);

        // Registrar eventos
        brightnessSlider.onValueChanged.AddListener(ChangeBrightness);
        volumeSlider.onValueChanged.AddListener(ChangeVolume);

        // Aplicar configuraciones
        ChangeBrightness(brightnessSlider.value);
        ChangeVolume(volumeSlider.value);
    }

    // INICIAR JUEGO
    public void StartGame()
    {
        SceneManager.LoadScene("MainScene");
    }

    // ABRIR OPCIONES
    public void OpenOptions()
    {
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    // VOLVER AL MENU
    public void BackToMenu()
    {
        optionsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    // CERRAR JUEGO
    public void QuitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // CARGAR RESOLUCIONES
    void LoadResolutions()
    {
        resolutions = Screen.resolutions;

        List<string> options = new List<string>();
        List<Resolution> uniqueResolutions =
            new List<Resolution>();

        foreach (Resolution resolution in resolutions)
        {
            string option = resolution.width + " x " +
                            resolution.height;

            if (!options.Contains(option))
            {
                options.Add(option);
                uniqueResolutions.Add(resolution);
            }
        }

        resolutions = uniqueResolutions.ToArray();

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);

        int currentIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            if (resolutions[i].width == Screen.width &&
                resolutions[i].height == Screen.height)
            {
                currentIndex = i;
                break;
            }
        }

        resolutionDropdown.value = currentIndex;
        resolutionDropdown.RefreshShownValue();

        resolutionDropdown.onValueChanged.AddListener(ChangeResolution);
    }

    // CAMBIAR RESOLUCION
    public void ChangeResolution(int index)
    {
        if (resolutions == null ||
            index < 0 ||
            index >= resolutions.Length)
        {
            return;
        }

        Resolution selected = resolutions[index];

        Screen.SetResolution(
            selected.width,
            selected.height,
            Screen.fullScreenMode
        );

        PlayerPrefs.SetInt("ResolutionWidth", selected.width);
        PlayerPrefs.SetInt("ResolutionHeight", selected.height);
        PlayerPrefs.Save();
    }

    // CAMBIAR BRILLO
    public void ChangeBrightness(float value)
    {
        if (brightnessOverlay == null)
            return;

        Color color = Color.black;
        color.a = 1f - value;

        brightnessOverlay.color = color;

        PlayerPrefs.SetFloat("Brightness", value);
        PlayerPrefs.Save();
    }

    // CAMBIAR VOLUMEN
    public void ChangeVolume(float value)
    {
        AudioListener.volume = value;

        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();
    }
}
