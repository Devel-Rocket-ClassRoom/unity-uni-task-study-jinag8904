using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnimController : MonoBehaviour
{
    public GameObject box;
    private Image boxImage;

    public Button startBtn;
    public Button resetBtn;
    public Button cancelBtn;

    public TMP_Text statusText;

    private CancellationTokenSource token;

    public float animDuration = 2.0f;

    private Vector3 boxPos;
    private Vector3 boxSize;
    private Quaternion boxRot;
    private Color boxColor;

    private Vector3 targetPos;
    private Vector3 targetSize;
    private Quaternion targetRot;

    private bool isMoving = false;

    private void Awake()
    {
        boxPos = box.transform.position;
        targetPos = boxPos + new Vector3(100, 0, 0);
        
        boxSize = box.transform.localScale;
        targetSize = boxSize * 2;

        boxRot = box.transform.rotation;
        targetRot = boxRot * Quaternion.Euler(0, 0, 180);

        boxImage = box.GetComponent<Image>();
        boxColor = boxImage.color;

        statusText.text = "준비";

        startBtn.onClick.AddListener(OnStart);
        resetBtn.onClick.AddListener(OnReset);
        cancelBtn.onClick.AddListener(OnCancel);
    }

    private void Init()
    {
        box.transform.position = boxPos;
        box.transform.localScale = boxSize;
        box.transform.rotation = boxRot;
        boxImage.color = boxColor;
    }

    // 페이드 인 -> 오른쪽 이동 -> 확대 -> 회전
    private async UniTask BoxAnimation(CancellationToken ct)
    {
        isMoving = true;

        try
        {
            await FadeIn(ct);
            await Go(ct);
            await Expand(ct);
            await Rotation(ct);

            statusText.text = "애니메이션 완료";
        }
        catch (OperationCanceledException)
        {
            statusText.text = "애니메이션 중지됨";
        }
        finally
        {
            isMoving = false;
        }
    }

    private async UniTask FadeIn(CancellationToken ct)
    {
        statusText.text = "페이드 인";

        boxImage.color = new Color(boxImage.color.r, boxImage.color.g, boxImage.color.b, 0);

        var elapsed = 0f;
        while (elapsed < animDuration)
            {
                elapsed += Time.deltaTime;
                var t = elapsed / animDuration;
                var a = Mathf.Lerp(0, 1, t);
                boxImage.color = new Color(boxImage.color.r, boxImage.color.g, boxImage.color.b, a);
                await UniTask.Yield(PlayerLoopTiming.Update, ct);
            }

            boxImage.color = new Color(boxImage.color.r, boxImage.color.g, boxImage.color.b, 1);
    }

    private async UniTask Go(CancellationToken ct)
    {
        statusText.text = "이동";

        box.transform.position = boxPos;

        var elapsed = 0f;
            while (elapsed < animDuration)
            {
                elapsed += Time.deltaTime;
                var t = elapsed / animDuration;
                var v = Vector3.Lerp(boxPos, targetPos, t);
                box.transform.position = v;
                await UniTask.Yield(PlayerLoopTiming.Update, ct);
            }

            box.transform.position = targetPos;
    }

    private async UniTask Expand(CancellationToken ct)
    {
        statusText.text = "확대";

        box.transform.localScale = boxSize;

        var elapsed = 0f;
            while (elapsed < animDuration)
            {
                elapsed += Time.deltaTime;
                var t = elapsed / animDuration;
                var v = Vector3.Lerp(boxSize, targetSize, t);
                box.transform.localScale = v;
                await UniTask.Yield(PlayerLoopTiming.Update, ct);
            }

            box.transform.localScale = targetSize;
    }

    private async UniTask Rotation(CancellationToken ct)
    {
        statusText.text = "회전";

        box.transform.rotation = boxRot;

        var elapsed = 0f;
        while (elapsed < animDuration)
        {
            elapsed += Time.deltaTime;
            var t = elapsed / animDuration;

            var q = Quaternion.Slerp(boxRot, targetRot, t);
            box.transform.rotation = q;
            await UniTask.Yield(PlayerLoopTiming.Update, ct);
        }

        box.transform.rotation = targetRot;
    }

    private void OnStart()
    {
        if (isMoving) return;

        Init();
        token = new CancellationTokenSource();
        BoxAnimation(token.Token).Forget();
    }

    private void OnReset()
    {
        OnCancel();
        Init();
    }

    private void OnCancel()
    {
        token?.Cancel();
        token?.Dispose();
        token = null;
    }

    private void OnDestroy()
    {
        token?.Cancel();
        token?.Dispose();
    }
}
