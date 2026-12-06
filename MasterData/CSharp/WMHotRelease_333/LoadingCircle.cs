using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LoadingCircle : WMBaseScene
{
	public GameObject CircleProgress;

	public Text textProgress;

	public Text textTips;

	public CanvasGroup canvasGroup;

	public Text TextVersion;

	public CanvasGroup WhiteMask;

	public RectTransform noiseLineMask;

	private static LoadingCircle _loadingCircle;

	private const float MIN_LOADING_DURATION = 2f;

	private bool _finished;

	private float _progress;

	private float _curProgress;

	private CallbackVoid _callback;

	private float _curBaseProgress;

	private float _nextBaseProgress;

	private const float BAR_LENGTH = 800f;

	public long initTick { get; private set; }

	public static LoadingCircle Show()
	{
		if (_loadingCircle != null)
		{
			return _loadingCircle;
		}
		Transform transform = Common.AddChild(UIRootCtrl.inst.defaultPanel.transform, "UIPrefabsScenes/Common/LoadingCircle");
		Common.InitFullRect(transform);
		LoadingCircle hotComponent = transform.gameObject.GetHotComponent<LoadingCircle>();
		hotComponent.Init();
		_loadingCircle = hotComponent;
		return hotComponent;
	}

	public void Init()
	{
		HotCommon.RefreshVersion(TextVersion);
		initTick = WMUtilTime.TickMS();
		WhiteMask.alpha = 1f;
		_finished = false;
		WhiteMask.DOFade(0f, 0.5f).OnComplete(() =>
		{
			SetProgress(0f);
		});
	}

	public override void Update()
	{
		if (!_finished)
		{
			UpdateProgressBar();
		}
	}

	public void Destroy()
	{
		_loadingCircle = null;
		Object.Destroy(gameObject);
	}

	public void InitNextBaseProgress(float nextBaseProgress)
	{
		if (_nextBaseProgress != nextBaseProgress)
		{
			_curBaseProgress = _nextBaseProgress;
			_nextBaseProgress = nextBaseProgress;
		}
	}

	public void SetProgress(float progress, CallbackVoid callback = null, string logText = null, string debugLog = null)
	{
		if (debugLog != null && Startup.buildConfig.buildType == WMBuildType.Debug)
		{
			textTips.text = debugLog;
		}
		_progress = _curBaseProgress + progress * (_nextBaseProgress - _curBaseProgress);
		if (callback != null)
		{
			_callback = callback;
		}
	}

	private void UpdateProgressBar()
	{
		if (_curProgress < _progress)
		{
			_curProgress += Time.deltaTime / 2f;
			_curProgress = Mathf.Min(_curProgress, _progress);
		}
		float x = _curProgress * 800f;
		float x2 = Mathf.Lerp(-400f, 0f, _curProgress);
		noiseLineMask.sizeDelta = new Vector2(x, 100f);
		noiseLineMask.anchoredPosition = new Vector2(x2, 0f);
		textProgress.text = WMUtils.Text(textProgress, (_curProgress * 100f).ToString("#0")) + "%";
		if (!(_curProgress >= 1f))
		{
			return;
		}
		_finished = true;
		NeteaseLog.SendLoadMessage();
		textProgress.text = WMUtils.Text(textProgress, "100") + "%";
		canvasGroup.alpha = 1f;
		canvasGroup.DOFade(0f, 1f).OnComplete(() =>
		{
			if (_callback != null)
			{
				_callback();
			}
			Destroy();
		});
	}
}
