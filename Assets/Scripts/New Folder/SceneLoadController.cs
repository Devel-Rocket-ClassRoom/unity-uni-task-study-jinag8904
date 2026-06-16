using Cysharp.Threading.Tasks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoadController : MonoBehaviour
{
    public Button loadSceneButton;
    public Slider progressBar;
    public TMP_Text progressText;

    public FadeController fadeController;

    public string targetSceneName;
    public float minimumLoadTime = 2f;

    private bool isloading = false;

    private void Start()
    {
        loadSceneButton.onClick.AddListener(OnLoadSceneClicked);
        fadeController = FindFirstObjectByType<FadeController>();
        gameObject.SetActive(false);
    }

    private void OnLoadSceneClicked()
    {
        LoadSceneWithFadeAsync().Forget();
    }

    private async UniTaskVoid LoadSceneWithFadeAsync()
    {
        progressBar.value = 0f;
        progressText.text = "0%";

        await fadeController.FadeOut();

        gameObject.SetActive(true);
        isloading = true;
        loadSceneButton.interactable = false;

        await LoadSceneAsync();

        await fadeController.FadeIn();

        isloading = false;
        loadSceneButton.interactable = true;
    }

    private async UniTask LoadSceneAsync()
    {
        var progress = Progress.Create<float>(p =>
        {
            progressBar.value = p;
            progressText.text = $"{(int)(p * 100)}%";
            Debug.Log($"Loading progress: {(int)(p * 100)}%");
        });

        var asyncOp = SceneManager.LoadSceneAsync(targetSceneName);
        asyncOp.allowSceneActivation = false;

        float startTime = Time.time;

        while (asyncOp.progress < 0.9f)
        {
            progress.Report(Mathf.Clamp01(asyncOp.progress / 0.9f));
            await UniTask.Yield();
        }

        float elapsedTime = Time.time - startTime;
        if (elapsedTime < minimumLoadTime)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(minimumLoadTime - elapsedTime));
        }

        progress.Report(1.0f);
        asyncOp.allowSceneActivation = true;

        await asyncOp.ToUniTask();
    }
}
