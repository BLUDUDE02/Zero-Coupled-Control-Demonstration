using System;
using System.Collections;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class TestManager : MonoBehaviour
{
    TestConfiguration tconfig;

    JellyFishController jfc;

    DiagnosticsManager dm;

    int sceneIndex = 1;

    public TextMeshProUGUI timeRemaining;

    void Awake()
    {
        Time.timeScale = 0;
        tconfig = SceneLoader.payload as TestConfiguration;
        jfc = FindFirstObjectByType<JellyFishController>();
        dm = FindFirstObjectByType<DiagnosticsManager>();
        configureJellyFish(jfc, tconfig.processingMode);
        StopAllCoroutines();
        StartCoroutine(BeginTest(tconfig.testLength));
    }

    void configureJellyFish(JellyFishController jfc, ProcessingMode procMode)
    {
        switch (procMode)
        {
            case ProcessingMode.Boid:
                jfc.centralMode = false;
                jfc.enableActuators = true;
                break;
            case ProcessingMode.Central:
                jfc.centralMode = true;
                jfc.enableActuators = false;
                break;
            case ProcessingMode.None:
                jfc.centralMode = false;
                jfc.enableActuators = false;
                break;
            default:
                break;
        }
    }

    private string getEnumName(ProcessingMode processingMode)
    {
        switch (processingMode)
        {
            case ProcessingMode.Boid:
                return "zcc-boid";

            case ProcessingMode.Central:
                return "central";

            case ProcessingMode.None:
                return "control";

            default:
                return "unknown";
        }
    }

    IEnumerator BeginTest(float totalTime)
    {
        float t = 0;
        Time.timeScale = 1;
        dm.canBegin = true;
        while (t < totalTime)
        {
            t += Time.deltaTime;
            timeRemaining.text = $"Test {tconfig.testId}, Time Remaining: {totalTime - t:F2}";
            yield return null;
        }
        dm.canBegin = false;
        Time.timeScale = 0;
        string path = @$"{tconfig.exportPath}/{tconfig.name}/{getEnumName(tconfig.processingMode)}-{tconfig.testId}.csv";
        string dir = Path.GetDirectoryName(path);
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        LoggingMethods.ExportData(path, dm.GetData());

        if (tconfig.testId + 1 < tconfig.testCount)
        {
            tconfig.testId += 1;
            SceneLoader.LoadWithPayload(sceneIndex, tconfig);
        }
        else
        {
            Application.Quit();
        }
    }
}
