using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum ProcessingMode
{
    Boid,
    Central,
    None
}

public class ConfigurationManager : MonoBehaviour
{
    [Header("Config")]
    public ProcessingMode controlState;
    public float timeInSeconds;
    public int testCount;

    [Header("Assingments")]
    public Slider timeSlider;
    public Slider countSlider;
    public TMP_Dropdown procModeDropDown;
    public TMP_InputField nameField;
    public TMP_InputField exportField;

    public int sceneIndex;

    public void OnStartPressed()
    {
        TestConfiguration tconfig = new TestConfiguration
        {
            testLength = timeSlider.value,
            testCount = (int)countSlider.value,
            testId = 0,
            processingMode = GetEnumFromIndex(procModeDropDown.value),
            name = string.IsNullOrEmpty(nameField.text) ? "unnamed" : nameField.text,
            exportPath = string.IsNullOrEmpty(exportField.text) ? "exports/" : exportField.text
        };
        SceneLoader.LoadWithPayload(sceneIndex, tconfig);
    }

    private ProcessingMode GetEnumFromIndex(int index)
    {
        switch(index)
        {
            case 0:
                return ProcessingMode.Boid;
            case 1:
                return ProcessingMode.Central;
            case 2:
                return ProcessingMode.None;
            default:
                return ProcessingMode.None;
        }
    }

}
