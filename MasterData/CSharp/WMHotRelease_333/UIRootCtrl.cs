using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class UIRootCtrl : HotBehaviour
{
	public Canvas defaultCanvas;

	public Canvas canvas_top;

	public GameObject defaultPanel;

	private CanvasGroup _defaultPanelCanvasGroup;

	public Camera defaultCamera;

	public Camera uiCamera;

	public Camera unitCamera;

	private PointerClickEffect _clickPointer;

	private RectTransform _defaultCanvasRectTs;

	private GameObject _loadingMask;

	private Transform _storyAnchor;

	private Transform _blackBG;

	private CanvasScaler _defaultCanvasScaler;

	private CanvasScaler _canvasTopScaler;

	private RectTransform _defaultPanelRect;

	private RectTransform _defaultPanelAdapitionMask;

	private Vector2 _canvasSize;

	protected static UIRootCtrl _inst;

	public const string UIAdaptationKey = "UIAdaptation";

	public const float MaxUIOffset = 100f;

	private Coroutine _waitCoroutine;

	public Transform storyAnchor
	{
		[CompilerGenerated]
		get
		{
			return _storyAnchor;
		}
	}

	public RectTransform defaultCanvasRectTs
	{
		[CompilerGenerated]
		get
		{
			return _defaultCanvasRectTs;
		}
	}

	public PointerClickEffect clickPointer
	{
		get
		{
			return _clickPointer;
		}
		protected set
		{
			_clickPointer = value;
		}
	}

	public Vector2 canvasSize
	{
		get
		{
			if (WMUtilPlatform.IsPC || WMUtilPlatform.IsEditor)
			{
				return defaultCanvas.GetComponent<RectTransform>().sizeDelta;
			}
			return _canvasSize;
		}
	}

	public CanvasScaler defaultCanvasScaler
	{
		[CompilerGenerated]
		get
		{
			return _defaultCanvasScaler;
		}
	}

	public static UIRootCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public static void Init()
	{
		if (!(_inst != null))
		{
			GameObject gameObject = GameObject.Find("GameRoot");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			UIRootCtrl uIRootCtrl = gameObject.RequireHotComponent<UIRootCtrl>();
			uIRootCtrl.InitComponents();
			_inst = uIRootCtrl;
		}
	}

	private void InitComponents()
	{
		defaultCamera = transform.Find("Camera3D").GetComponent<Camera>();
		uiCamera = transform.Find("CameraUI").GetComponent<Camera>();
		unitCamera = transform.Find("Camera3D/CameraUnit").GetComponent<Camera>();
		defaultPanel = transform.Find("Canvas/SceneAnchor").gameObject;
		_defaultPanelCanvasGroup = defaultPanel.GetComponent<CanvasGroup>();
		_defaultPanelRect = defaultPanel.transform as RectTransform;
		_defaultPanelAdapitionMask = transform.Find("Canvas/UIAdaptionMask") as RectTransform;
		_storyAnchor = transform.Find("Canvas/StoryAnchor");
		defaultCanvas = transform.Find("Canvas").GetComponent<Canvas>();
		canvas_top = transform.Find("Canvas_Top").GetComponent<Canvas>();
		canvas_top.sortingOrder = WMSDKUIHelper.SORT_ORDER_LOGIN_VIEW;
		_defaultCanvasScaler = defaultCanvas.GetComponent<CanvasScaler>();
		_canvasTopScaler = canvas_top.GetComponent<CanvasScaler>();
		_defaultCanvasRectTs = defaultCanvas.GetComponent<RectTransform>();
		_canvasSize = _defaultCanvasRectTs.sizeDelta;
		_blackBG = transform.Find("Canvas/bg");
		_loadingMask = transform.Find("Canvas/LoadingMask").gameObject;
		Close3DCamera();
		if (!defaultCanvas)
		{
			Debug.LogError("defaultScreenSpaceCanvas is not assign properly");
		}
		if (!canvas_top)
		{
			Debug.LogError("CanvasTop is not assign properly");
		}
		if (!defaultPanel)
		{
			Debug.LogError("dafaultPanel is not assign properly");
		}
		if (!defaultCamera)
		{
			Debug.LogError("defaultCamera is not assign properly");
		}
		if (canvasSize == Vector2.zero)
		{
			Debug.LogError("canvasSize is not assign properly");
		}
		_clickPointer = canvas_top.gameObject.RequireHotComponent<PointerClickEffect>();
		ChangeMatchWidthOrHeight();
	}

	public override void Update()
	{
		if (WMUtilPlatform.IsEditor)
		{
			double num = Screen.height;
			double num2 = Screen.width;
			double num3 = Math.Round(num2 / num, 2);
			double num4 = Math.Round(1.7777777777777777, 2);
			if (num3 > num4)
			{
				_defaultCanvasScaler.matchWidthOrHeight = 1f;
				_canvasTopScaler.matchWidthOrHeight = 1f;
			}
			else
			{
				_defaultCanvasScaler.matchWidthOrHeight = 0f;
				_canvasTopScaler.matchWidthOrHeight = 0f;
			}
		}
	}

	private void ChangeMatchWidthOrHeight()
	{
		double num = Screen.height;
		double num2 = Screen.width;
		double num3 = Math.Round(num2 / num, 2);
		double num4 = Math.Round(1.7777777777777777, 2);
		if (num3 > num4)
		{
			_defaultCanvasScaler.matchWidthOrHeight = 1f;
			_canvasTopScaler.matchWidthOrHeight = 1f;
		}
		else
		{
			_defaultCanvasScaler.matchWidthOrHeight = 0.1f;
			_canvasTopScaler.matchWidthOrHeight = 0.1f;
		}
	}

	public void InitDefaultPanelHorizontalOffset()
	{
		float uIAdaptation = float.Parse(Cookie.GetPublic("UIAdaptation", "0"));
		SetUIAdaptation(uIAdaptation);
	}

	public void SetUIAdaptation(float value)
	{
		_defaultPanelRect.offsetMin = new Vector2(value * 100f, 0f);
		_defaultPanelRect.offsetMax = new Vector2((0f - value) * 100f, 0f);
		_defaultPanelAdapitionMask.offsetMin = new Vector2(value * 100f, 0f);
		_defaultPanelAdapitionMask.offsetMax = new Vector2((0f - value) * 100f, 0f);
		_defaultCanvasScaler.referenceResolution = new Vector2(1920f + 100f * value * 2f, 1080f);
	}

	public void Close3DCamera()
	{
		unitCamera.enabled = false;
		defaultCamera.enabled = false;
	}

	public void Open3DCamera()
	{
		unitCamera.enabled = true;
		defaultCamera.enabled = true;
	}

	public void OnDestroy()
	{
		_inst = null;
	}

	public void HideUIPanel()
	{
		_defaultPanelCanvasGroup.alpha = 0f;
	}

	public void ShowUIPanel()
	{
		_defaultPanelCanvasGroup.alpha = 1f;
	}

	public void ShowBlackBG(bool show)
	{
		_blackBG.localScale = ((!show) ? Vector3.zero : Vector3.one);
	}

	public void ShowLoadingMaskWhenUnloading(AsyncOperation asyncOperation, Action action)
	{
		_loadingMask.SetActive(value: true);
		if (_waitCoroutine != null)
		{
			StopCoroutine(_waitCoroutine);
		}
		_waitCoroutine = StartCoroutine(WaitOperationDone(asyncOperation, action));
	}

	private IEnumerator WaitOperationDone(AsyncOperation asyncOperation, Action action)
	{
		while (!asyncOperation.isDone)
		{
			yield return new WaitForEndOfFrame();
		}
		_loadingMask.SetActive(value: false);
		action();
	}
}
