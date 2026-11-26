using Framework.Utility;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
public class LSafeLayout : MonoManualUpdate
{
	private bool s_Initialized;

	private Rect s_MinScreenRect = Rect.zero;

	private Vector2Int s_LastResolution = Vector2Int.zero;

	private Rect s_LastSafeArea = Rect.zero;

	private float DesignedRatio = 1.7777778f;

	[HideInInspector]
	[SerializeField]
	private float s_notchFit;

	[HideInInspector]
	[SerializeField]
	private float s_maxRatio = 2.3333f;

	private int refrenceCount;

	private Canvas _rootCanvas;

	private int _nextScreenCheckFrame;

	[SerializeField]
	private bool ignoreParent;

	private RectTransform m_RectTransform;

	public float CustomNotchFit
	{
		get
		{
			return s_notchFit;
		}
		set
		{
			SetCustomNotchFit(value);
		}
	}

	public float MaxRatio
	{
		get
		{
			return s_maxRatio;
		}
		set
		{
			SetCustomMaxRatio(value);
		}
	}

	public override string ClassName => "LSafeLayout";

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => false;

	protected override void OnEnable()
	{
		refrenceCount = 2;
		_nextScreenCheckFrame = Time.frameCount;
		EnsureNativeFallbackDriver();
		base.OnEnable();
		Singleton<ScreenAdapterManager>.GetInstance().RegisterSafeLayout(this);
	}

	private void Awake()
	{
		m_RectTransform = transform as RectTransform;
		FindRootCanvas();
		InitializeStaticVarsIfNeeded();
		ApplySafeArea();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<LSafeLayout, LSafeLayoutFallbackDriver>(this);
	}

	public void MonoUpdate()
	{
		if (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE)
		{
			ExecuteUpdateTick(Time.deltaTime);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		_ = Macro._OPEN_MANUALUPDATE;
	}

	public override void ManualUpdate()
	{
		ExecuteUpdateTick(Time.deltaTime);
	}

	private void ExecuteUpdateTick(float deltaTime)
	{
		if (!Singleton<ScreenAdapterManager>.isInstanced || !Singleton<ScreenAdapterManager>.GetInstance().Active)
		{
			InternalUpdate(deltaTime);
			_nextScreenCheckFrame = Time.frameCount + 10;
		}
	}

	public virtual void InternalUpdate(float deltaTime)
	{
		if (isActiveAndEnabled)
		{
			if (Screen.width != s_LastResolution.x || Screen.height != s_LastResolution.y)
			{
				s_LastResolution.x = Screen.width;
				s_LastResolution.y = Screen.height;
				refrenceCount = 2;
			}
			if (UISafeAreaUtility.safeArea != s_LastSafeArea)
			{
				s_LastSafeArea = UISafeAreaUtility.safeArea;
				refrenceCount = 2;
			}
			if (refrenceCount > 0)
			{
				UpdateDefaultCustomNotchFit();
				ApplySafeArea();
				refrenceCount--;
			}
		}
	}

	protected override void OnDisable()
	{
		if (Singleton<ScreenAdapterManager>.isInstanced)
		{
			Singleton<ScreenAdapterManager>.GetInstance().UnregisterSafeLayout(this);
		}
		base.OnDisable();
	}

	private void InitializeStaticVarsIfNeeded()
	{
		if (!s_Initialized)
		{
			UpdateDefaultCustomNotchFit();
			s_Initialized = true;
		}
	}

	public void UpdateDefaultCustomNotchFit()
	{
		Rect zero = Rect.zero;
		Rect safeArea = UISafeAreaUtility.safeArea;
		float num = Mathf.Max(safeArea.min.x, (float)Screen.width - safeArea.max.x);
		float num2 = 0f;
		float num3 = 0f;
		Vector2 customSafeAreaMargin = ScreenAdapterManager.GetCustomSafeAreaMargin();
		if (customSafeAreaMargin != Vector2.zero)
		{
			num += customSafeAreaMargin.x;
			num2 += customSafeAreaMargin.y;
			num3 += customSafeAreaMargin.y;
		}
		float num4 = (float)Screen.width - num * 2f;
		float num5 = (float)Screen.height - num2 - num3;
		if (Screen.width > Screen.height)
		{
			if (num4 / num5 > s_maxRatio)
			{
				num4 = Mathf.Min(num5 * s_maxRatio, num4);
			}
			num4 -= s_notchFit * 2f;
		}
		else
		{
			if (num5 / num4 > s_maxRatio)
			{
				num5 = Mathf.Min(num4 * s_maxRatio, num5);
			}
			num5 -= s_notchFit * 2f;
		}
		zero.width = num4;
		zero.height = num5;
		zero.center = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
		s_MinScreenRect = zero;
	}

	public void SetCustomNotchFit(float factor)
	{
		InitializeStaticVarsIfNeeded();
		s_notchFit = factor;
		refrenceCount = 2;
		RequestRefresh();
	}

	public void SetCustomMaxRatio(float factor)
	{
		InitializeStaticVarsIfNeeded();
		s_maxRatio = factor;
		refrenceCount = 2;
		RequestRefresh();
	}

	private void RequestRefresh()
	{
		if (Singleton<ScreenAdapterManager>.isInstanced && Singleton<ScreenAdapterManager>.GetInstance().Active)
		{
			Singleton<ScreenAdapterManager>.GetInstance().RequestSafeLayoutRefresh(this);
		}
		else
		{
			MarkDirty();
		}
	}

	internal void RefreshFromScreenAdapter()
	{
		if (isActiveAndEnabled)
		{
			UpdateDefaultCustomNotchFit();
			ApplySafeArea();
		}
	}

	private void ApplySafeArea()
	{
		Vector2 position = s_MinScreenRect.position;
		Vector2 anchorMax = s_MinScreenRect.position + s_MinScreenRect.size;
		int width = Screen.width;
		int height = Screen.height;
		position.x /= width;
		position.y /= height;
		anchorMax.x /= width;
		anchorMax.y /= height;
		if (!ignoreParent)
		{
			m_RectTransform.anchorMin = position;
			m_RectTransform.anchorMax = anchorMax;
			return;
		}
		m_RectTransform.anchorMin = new Vector2(0.5f, 0f);
		m_RectTransform.anchorMax = new Vector2(0.5f, 1f);
		m_RectTransform.pivot = new Vector2(0.5f, 0.5f);
		Vector2 viewSize = GetViewSize();
		viewSize.x *= anchorMax.x - position.x;
		Vector2 sizeDelta = m_RectTransform.sizeDelta;
		sizeDelta.x = viewSize.x;
		m_RectTransform.sizeDelta = sizeDelta;
	}

	private Vector2 GetViewSize()
	{
		if (_rootCanvas == null)
		{
			return new Vector2(Screen.width, Screen.height);
		}
		if (_rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay || _rootCanvas.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Vector2 renderingDisplaySize = _rootCanvas.renderingDisplaySize;
			float scaleFactor = _rootCanvas.scaleFactor;
			return new Vector2(renderingDisplaySize.x / scaleFactor, renderingDisplaySize.y / scaleFactor);
		}
		RectTransform component = _rootCanvas.GetComponent<RectTransform>();
		if (component != null)
		{
			return component.rect.size;
		}
		return new Vector2(Screen.width, Screen.height);
	}

	private void FindRootCanvas()
	{
		Canvas[] componentsInParent = GetComponentsInParent<Canvas>();
		if (componentsInParent.Length != 0)
		{
			for (int num = componentsInParent.Length - 1; num >= 0; num--)
			{
				if (componentsInParent[num].isRootCanvas)
				{
					_rootCanvas = componentsInParent[num];
					break;
				}
			}
			if (_rootCanvas == null && componentsInParent.Length != 0)
			{
				_rootCanvas = componentsInParent[0];
			}
		}
		if (_rootCanvas == null)
		{
			Canvas[] array = Object.FindObjectsOfType<Canvas>();
			foreach (Canvas canvas in array)
			{
				if (canvas.isRootCanvas)
				{
					_rootCanvas = canvas;
					break;
				}
			}
		}
		_ = _rootCanvas == null;
	}

	protected override bool CheckDirty()
	{
		if (isActiveAndEnabled && (!Singleton<ScreenAdapterManager>.isInstanced || !Singleton<ScreenAdapterManager>.GetInstance().Active))
		{
			return Time.frameCount >= _nextScreenCheckFrame;
		}
		return false;
	}
}
