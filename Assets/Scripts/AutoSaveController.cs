using TMPro;
using System;
using UnityEngine;
using UnityEngine.UI;
using System.Threading;
using Cysharp.Threading.Tasks;

public class AutoSaveController : MonoBehaviour
{
    public TMP_InputField inputField;
    public Button manualSaveButton;
    public TMP_Text lastSaveText;
    public TMP_Text statusText;
    public Toggle autoSaveToggle;

    private CancellationTokenSource debounceCts;
    private bool isSaving = false;
    private string saveData = string.Empty;

    public int saveDuration = 2;
    public float autoSaveInterval = 10f;
    public int debounceDuration = 3;

    private void Start()
    {
        manualSaveButton.onClick.AddListener(OnClickManualSave);
        autoSaveToggle.isOn = true;
        autoSaveToggle.onValueChanged.AddListener(OnAutoSaveToggleChanged);
        inputField.onValueChanged.AddListener(OnInputChanged);

        AutoSaveLoop().Forget();

        statusText.text = "준비";
        lastSaveText.text = string.Empty;
    }

    private async UniTaskVoid AutoSaveLoop()
    {
        var ct = this.GetCancellationTokenOnDestroy();

        try
        {
            while (true)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(autoSaveInterval), cancellationToken: ct);

                if (autoSaveToggle.isOn)
                {
                    await Save("자동 저장");
                }
            }
        }
        catch (OperationCanceledException)
        {
            Debug.Log("자동 저장 취소됨");
        }

    }

    private void OnClickManualSave()
    {
        Save("수동 저장").Forget();
    }

    private void OnAutoSaveToggleChanged(bool value)
    {
        statusText.text = $"자동 저장 켬: {value}";
    }

    private void OnInputChanged(string text)
    {
        debounceCts?.Cancel();
        debounceCts?.Dispose();
        debounceCts = new CancellationTokenSource();

        DebounceAndSave(debounceCts).Forget();
    }

    private async UniTaskVoid DebounceAndSave(CancellationTokenSource ct)
    {
        try 
        {
            statusText.text = "추가 입력 대기 중";
            await UniTask.Delay(TimeSpan.FromSeconds(debounceDuration), cancellationToken: ct.Token);
            await Save("디바운스 저장");
        }
        catch (OperationCanceledException)
        {
            Debug.Log("디바운스 저장 취소됨");
        }
    }

    private async UniTask Save(string message)
    {
        if (isSaving)
        {
            statusText.text = "이미 저장 중";
            return;
        }

        isSaving = true;
        try
        {
            statusText.text = "저장중...";
            await UniTask.Delay(saveDuration);
            saveData = inputField.text;
            statusText.text = $"\"{message}\" 저장 완료";
            lastSaveText.text = $"마지막 저장: {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception)
        {
            statusText.text = "저장 실패";
        }
        finally
        {
            isSaving = false;
        }
    }

    private void OnDestroy()
    {
        debounceCts?.Cancel();
        debounceCts?.Dispose();
    }
}
