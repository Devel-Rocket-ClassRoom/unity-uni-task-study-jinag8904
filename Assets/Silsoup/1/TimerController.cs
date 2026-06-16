using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimerController : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text statusText;

    public Button startBtn;
    public Button pauseBtn;
    public Button resumeBtn;
    public Button resetBtn;

    public float targetTime;
    public float currtime;
    public float setInterval;
    private float f = 0f;

    private CancellationTokenSource token;

    private bool isRunning = false;

    private void Awake()
    {
        SetTimerText();

        startBtn.onClick.AddListener(OnStart);
        pauseBtn.onClick.AddListener(OnPause);
        resumeBtn.onClick.AddListener(OnResume);
        resetBtn.onClick.AddListener(OnReset);
    }

    private async UniTask RunTimer(CancellationToken ct)
    {
        SetTimerText();

        isRunning = true;
        try
        {
            while (currtime < targetTime)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, ct);
                f += Time.deltaTime;

                if (f >= setInterval)
                {
                    f -= setInterval;
                    DecreaseTime();
                }
            }

            statusText.text = "타이머 종료";
        }
        catch (OperationCanceledException)
        {
            statusText.text = "타이머 멈춤";
        }
        finally
        {
            isRunning = false;
        }
    }

    private void DecreaseTime()
    {
        currtime++;
        SetTimerText();
    }

    private void SetTimerText()
    {
        float remain = targetTime - currtime;
        int min = (int)(remain / 60);
        int sec = (int)(remain % 60);

        timerText.text = $"{min:00}:{sec:00}";
    }

    private void OnStart()
    {
        if (isRunning) return;

        OnReset();

        token = new CancellationTokenSource();
        RunTimer(token.Token).Forget();
        statusText.text = "타이머 시작";
    }

    private void OnPause()
    {
        if (!isRunning) return;

        isRunning = false;
        token?.Cancel();
        statusText.text = "타이머 정지";
    }

    private void OnResume()
    {
        if (isRunning) return;

        token = new CancellationTokenSource();    // 취소된 토큰은 다시 못 쓰므로 새로 발급
        RunTimer(token.Token).Forget();
        statusText.text = "타이머 재개";
    }

    private void OnReset()
    {
        token?.Cancel();
        token?.Dispose();
        token = null;

        SetTimerText();

        currtime = 0;
        f = 0;
        isRunning = false;

        statusText.text = "타이머 리셋";
    }

    private void OnDestroy()
    {
        token?.Cancel();
        token?.Dispose();
    }
}
