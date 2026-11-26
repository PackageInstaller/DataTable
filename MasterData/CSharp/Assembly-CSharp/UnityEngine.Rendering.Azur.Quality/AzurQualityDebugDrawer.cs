using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Tools.RuntimeDebug;
using UnityEngine.UIElements;
using YooAsset;

namespace UnityEngine.Rendering.Azur.Quality;

public class AzurQualityDebugDrawer : MonoBehaviour
{
	public class QualityAgentForDrawing
	{
		public QualityAgent Agent;

		public bool Foldout;

		public VisualElement FoldoutVe;

		public string Header;
	}

	private struct ToggleStyleInfo
	{
		public VisualElement Element;

		public Color UncheckedBg;

		public Color CheckedBg;

		public Color UncheckedBorder;

		public Color CheckedBorder;
	}

	public class DragableElement
	{
		public readonly VisualElement Element;

		private Vector2 _startMousePosition;

		private float _startLeft;

		private float _startTop;

		private bool _isDragging;

		private Action _onClick;

		private Action<float, float> _onPositionChanged;

		private const float ClickThresholdSqr = 0.9f;

		public DragableElement(VisualElement element)
		{
			Element = element;
		}

		public void RegisterDragEvents(Action onClick, Action<float, float> onPositionChanged = null)
		{
			Element.RegisterCallback<PointerDownEvent>(OnMouseDown, TrickleDown.TrickleDown);
			Element.RegisterCallback<PointerMoveEvent>(OnMouseMove);
			Element.RegisterCallback<PointerUpEvent>(OnMouseUp);
			_onClick = onClick;
			_onPositionChanged = onPositionChanged;
		}

		private void OnMouseDown(PointerDownEvent evt)
		{
			_startMousePosition = evt.position;
			float num = Element.resolvedStyle.left;
			float num2 = Element.resolvedStyle.top;
			if (float.IsNaN(num) || float.IsNaN(num2))
			{
				Rect worldBound = Element.worldBound;
				VisualElement visualElement = Element.panel?.visualTree;
				if (visualElement != null)
				{
					Matrix4x4 worldTransform = visualElement.worldTransform;
					float magnitude = new Vector4(worldTransform.m00, worldTransform.m10, worldTransform.m20, worldTransform.m30).magnitude;
					float magnitude2 = new Vector4(worldTransform.m01, worldTransform.m11, worldTransform.m21, worldTransform.m31).magnitude;
					num = worldBound.x / magnitude;
					num2 = worldBound.y / magnitude2;
				}
				else
				{
					num = worldBound.x;
					num2 = worldBound.y;
				}
			}
			_startLeft = num;
			_startTop = num2;
			_isDragging = true;
			evt.StopPropagation();
		}

		private void OnMouseMove(PointerMoveEvent evt)
		{
			if (_isDragging)
			{
				Vector2 vector = (Vector2)evt.position - _startMousePosition;
				VisualElement visualElement = Element.panel?.visualTree;
				if (visualElement != null)
				{
					Matrix4x4 worldTransform = visualElement.worldTransform;
					float magnitude = new Vector4(worldTransform.m00, worldTransform.m10, worldTransform.m20, worldTransform.m30).magnitude;
					float magnitude2 = new Vector4(worldTransform.m01, worldTransform.m11, worldTransform.m21, worldTransform.m31).magnitude;
					float num = vector.x / magnitude;
					float num2 = vector.y / magnitude2;
					float value = _startLeft + num;
					float value2 = _startTop + num2;
					float width = visualElement.resolvedStyle.width;
					float height = visualElement.resolvedStyle.height;
					float width2 = Element.resolvedStyle.width;
					float height2 = Element.resolvedStyle.height;
					value = Mathf.Clamp(value, 0f, width - width2);
					value2 = Mathf.Clamp(value2, 0f, height - height2);
					Element.style.left = value;
					Element.style.top = value2;
				}
				else
				{
					Element.style.left = _startLeft + vector.x;
					Element.style.top = _startTop + vector.y;
				}
				evt.StopPropagation();
			}
		}

		private void OnMouseUp(PointerUpEvent evt)
		{
			if (_isDragging)
			{
				_isDragging = false;
				evt.StopPropagation();
				float left = Element.resolvedStyle.left;
				float top = Element.resolvedStyle.top;
				_onPositionChanged?.Invoke(left, top);
				if (new Vector2(left - _startLeft, top - _startTop).sqrMagnitude < 0.9f)
				{
					_onClick?.Invoke();
				}
			}
		}
	}

	public const string UIDocPath = "Pipeline/Debug/pre_azur_quality_debugger.prefab";

	public const string FontPath = "UI/StaticPages/Fonts/a00_origin.otf";

	public const string ObjectName = "[AzurQualityDebugger]";

	private static bool _isDebuggerRegistered;

	private int _azurQualityStamp;

	private List<QualityAgentForDrawing> _qualityAgents = new List<QualityAgentForDrawing>();

	private PerformanceMetrics _performanceMetrics;

	private string _deviceSpecialState;

	private int _counter;

	private const float DefaultTransparency = 0.66666f;

	private bool _autoTransparent;

	private float _backgroundTransparency = 0.66666f;

	private float _autoTransparentStep;

	private readonly StringBuilder _stringBuilder = new StringBuilder(1024);

	private readonly StringBuilder _frameTimeStringBuilder = new StringBuilder(16);

	private Color _lastBgColor = Color.clear;

	private float _lastPanelOpacity = -1f;

	private float _lastCardAlpha = -1f;

	private readonly List<VisualElement> _cardElements = new List<VisualElement>();

	private readonly List<ToggleStyleInfo> _toggleInputElements = new List<ToggleStyleInfo>();

	private readonly List<(VisualElement element, Color baseColor)> _sliderTrackerElements = new List<(VisualElement, Color)>();

	private readonly List<(ScriptableRendererFeature feature, Toggle toggle)> _rendererFeatureToggles = new List<(ScriptableRendererFeature, Toggle)>();

	private readonly List<(RenderDataHub.DynamicPassRegistration registration, Toggle toggle)> _dynamicPassToggles = new List<(RenderDataHub.DynamicPassRegistration, Toggle)>();

	private ScriptableRendererData _rendererFeatureData;

	private int _dynamicPassVersion = -1;

	private static readonly Color QualityCardBgColor = new Color(0.671f, 0.82f, 0.929f, 0.55f);

	public static readonly string[] PresetNames = new string[5] { "Custom", "Low", "Medium", "High", "Ultra" };

	private float _miniBarLeft = float.NaN;

	private float _miniBarTop = float.NaN;

	private const float MiniBarDefaultWidth = 52f;

	private const float MiniBarDefaultHeight = 48f;

	private UIDocument _document;

	private AssetHandle _fontHandle;

	private DragableElement _miniBar;

	private VisualElement _topBar;

	private VisualElement _mainPanel;

	private ScrollView _contentPanel;

	private Label _frameTimeLabel;

	private Label _metricsLabel;

	private Button _expandButton;

	private VisualElement _detailRow;

	private Label _timingLabel;

	private Label _memoryLabel;

	private Label _deviceLabel;

	private VisualElement _bottomBarRow;

	private VisualElement _gradeRow;

	private Label _gradeLabel;

	private DropdownField _gradeDropdown;

	private int _originalGradeLevel;

	private bool _bottomBarExpanded;

	private readonly StringBuilder _detailStringBuilder = new StringBuilder(512);

	private static readonly Color DefaultButtonColor = new Color(0.875f, 0.867f, 0.847f);

	private static readonly Color ActiveButtonColor = new Color(0.675f, 0.824f, 0.933f);

	private static readonly Color GroupNameColor = new Color(0.478f, 0.482f, 0.671f);

	private static readonly Color CardBgColor = new Color(0.96f, 0.96f, 0.95f, 0.55f);

	private static readonly Color DynamicPassHeaderColor = new Color(0.93f, 0.72f, 0.82f, 0.5f);

	private static readonly Color DescBgColor = new Color(0.937f, 0.878f, 0.514f, 0.22f);

	private static readonly Color DescBorderColor = new Color(0.937f, 0.878f, 0.514f, 0.5f);

	private static readonly Color FpsGoodColor = new Color(0.31f, 0.56f, 0.38f);

	private static readonly Color FpsWarnColor = new Color(0.67f, 0.48f, 0.49f);

	private static readonly Color FpsBadColor = new Color(0.67f, 0.48f, 0.49f);

	private static readonly Color MetricsBgColor = new Color(0.949f, 0.953f, 0.945f, 0.75f);

	private static readonly Color FoldoutToggleUncheckedBg = new Color(0.882f, 0.878f, 0.863f, 0.2f);

	private static readonly Color FoldoutToggleCheckedBg = new Color(0.478f, 0.482f, 0.671f, 0.4f);

	private static readonly Color FoldoutToggleUncheckedBorder = new Color(0.784f, 0.776f, 0.76f, 0.25f);

	private static readonly Color FoldoutToggleCheckedBorder = new Color(0.478f, 0.482f, 0.671f, 0.6f);

	private static readonly Color ItemToggleUncheckedBg = new Color(0.941f, 0.937f, 0.925f, 0.6f);

	private static readonly Color ItemToggleCheckedBg = new Color(0.608f, 0.765f, 0.686f, 1f);

	private static readonly Color ItemToggleUncheckedBorder = new Color(0.745f, 0.737f, 0.714f, 0.5f);

	private static readonly Color ItemToggleCheckedBorder = new Color(0.471f, 0.627f, 0.549f, 0.6f);

	private static readonly Color SliderTrackerBaseColor = new Color(0.784f, 0.776f, 0.753f, 0.6f);

	private static readonly Color InputFieldBorderColor = new Color(0.72f, 0.72f, 0.74f);

	private static readonly Color InputFieldBgColor = new Color(0.94f, 0.94f, 0.93f);

	private static readonly Color InputFieldTextColor = new Color(0.2f, 0.35f, 0.65f);

	private Vector2 _scrollPosition;

	public static List<QualityAgentForDrawing> GetAllQualityAgents()
	{
		List<QualityAgentForDrawing> list = new List<QualityAgentForDrawing>();
		foreach (QualityAgent allAgent in AzurQuality.GetAllAgents())
		{
			list.Add(new QualityAgentForDrawing
			{
				Agent = allAgent,
				Foldout = false,
				Header = allAgent.AgentName
			});
		}
		list.Sort((QualityAgentForDrawing x, QualityAgentForDrawing y) =>
		{
			int priority = x.Agent.Priority;
			int num = priority.CompareTo(y.Agent.Priority);
			if (num != 0)
			{
				return num;
			}
			char c = ((x.Header.Length > 0) ? char.ToLower(x.Header.get_Chars(0)) : '\0');
			char value = ((y.Header.Length > 0) ? char.ToLower(y.Header.get_Chars(0)) : '\0');
			return c.CompareTo(value);
		});
		return list;
	}

	public static void RegisterDebugger()
	{
		if (!_isDebuggerRegistered)
		{
			RuntimeDebugActionHelper.RegisterButton("管线调试", "画质设置UI", () =>
			{
				InitDebugger();
			});
			_isDebuggerRegistered = true;
		}
	}

	public static GameObject InitDebugger()
	{
		GameObject gameObject = GameObject.Find("[AzurQualityDebugger]");
		if (gameObject == null)
		{
			gameObject = new GameObject("[AzurQualityDebugger]");
			Object.DontDestroyOnLoad(gameObject);
		}
		if (gameObject.GetComponentInChildren<UIDocument>() == null && AzurAssets.InstantiateSync("Pipeline/Debug/pre_azur_quality_debugger.prefab", gameObject.transform).Result == null)
		{
			Debug.LogError("Failed to init prefab at Pipeline/Debug/pre_azur_quality_debugger.prefab.");
		}
		if (!gameObject.TryGetComponent<AzurQualityDebugDrawer>(out var component))
		{
			gameObject.AddComponent<AzurQualityDebugDrawer>();
		}
		else
		{
			component.ExpandFromMiniBar();
		}
		return gameObject;
	}

	private void RefreshQualityAgents()
	{
		_qualityAgents = GetAllQualityAgents();
	}

	public void Refresh()
	{
		if (_azurQualityStamp != AzurQuality.AgentStamp)
		{
			_azurQualityStamp = AzurQuality.AgentStamp;
			RefreshQualityAgents();
			if (_contentPanel != null)
			{
				UpdateContent();
			}
		}
		else
		{
			foreach (QualityAgentForDrawing qualityAgent in _qualityAgents)
			{
				qualityAgent.Agent.Refresh();
				if (ForceUpdateAgentItemsUitk(qualityAgent))
				{
					UpdatePresetButton(qualityAgent);
				}
			}
		}
		ScriptableRendererData scriptableRendererData = UniversalRenderPipeline.asset?.sceneRendererData;
		int dynamicPassVersion = RenderDataHub.Instance.DynamicPassVersion;
		if (_contentPanel != null && (_rendererFeatureData != scriptableRendererData || _dynamicPassVersion != dynamicPassVersion))
		{
			UpdateContent();
			return;
		}
		RefreshRendererFeatureToggles();
		RefreshDynamicPassToggles();
	}

	private void RefreshRendererFeatureToggles()
	{
		foreach (var (scriptableRendererFeature, toggle) in _rendererFeatureToggles)
		{
			if (scriptableRendererFeature != null && toggle.value != scriptableRendererFeature.isActive)
			{
				toggle.SetValueWithoutNotify(scriptableRendererFeature.isActive);
			}
		}
	}

	private void RefreshDynamicPassToggles()
	{
		foreach (var (dynamicPassRegistration, toggle) in _dynamicPassToggles)
		{
			if (toggle.value != dynamicPassRegistration.IsActive)
			{
				toggle.SetValueWithoutNotify(dynamicPassRegistration.IsActive);
			}
		}
	}

	private void SetInputBlocked(bool block, bool setCursor = true)
	{
		try
		{
			InputManager.ForbidInput(block, InputManager.EForbidInputReason.RuntimeDebugWindow);
			InputManager.ForbidPlayerActions(block);
			CameraManager.SetControlCameraWithMouse(!block);
			if (setCursor)
			{
				CameraManager.SetCursor(block);
			}
		}
		catch (Exception arg)
		{
			Debug.LogError($"AzurQualityDebugDrawer: Failed to set input blocked: {arg}");
		}
	}

	private void OnEnable()
	{
		Refresh();
		TryInitUitk();
		if (_performanceMetrics == null)
		{
			_performanceMetrics = new PerformanceMetrics();
		}
		_deviceSpecialState = GetDeviceSpecialState();
		SetInputBlocked(block: true);
	}

	private void OnDisable()
	{
		SetInputBlocked(block: false, setCursor: false);
	}

	private void OnDestroy()
	{
		try
		{
			_fontHandle?.Release();
			_fontHandle = null;
		}
		catch (Exception)
		{
		}
	}

	private void Update()
	{
		if (_mainPanel != null && _mainPanel.resolvedStyle.display == DisplayStyle.Flex && !CameraManager.showCursor)
		{
			try
			{
				CameraManager.SetCursor(isShow: true);
			}
			catch (Exception)
			{
			}
		}
		_performanceMetrics.OnUpdate(Time.deltaTime);
		if (_mainPanel == null)
		{
			return;
		}
		if (_autoTransparent)
		{
			bool flag = false;
			if (Input.touchCount > 0)
			{
				if (Input.GetTouch(0).phase <= TouchPhase.Stationary)
				{
					flag = true;
				}
			}
			else if (Input.GetMouseButton(0))
			{
				flag = true;
			}
			if (flag)
			{
				_autoTransparentStep += Time.deltaTime;
			}
			else
			{
				_autoTransparentStep = 0f;
			}
			float num = 1f - SmoothModifier(_autoTransparentStep);
			if (!Mathf.Approximately(num, _lastPanelOpacity))
			{
				_mainPanel.style.opacity = num;
				_lastPanelOpacity = num;
			}
		}
		Color color = new Color(0.949f, 0.953f, 0.945f, _backgroundTransparency);
		if (color != _lastBgColor)
		{
			_mainPanel.style.backgroundColor = color;
			_miniBar.Element.style.backgroundColor = color;
			_lastBgColor = color;
		}
		float num2 = CardBgColor.a * _backgroundTransparency;
		if (!Mathf.Approximately(num2, _lastCardAlpha))
		{
			_lastCardAlpha = num2;
			foreach (VisualElement cardElement in _cardElements)
			{
				Color backgroundColor = cardElement.resolvedStyle.backgroundColor;
				cardElement.style.backgroundColor = new Color(backgroundColor.r, backgroundColor.g, backgroundColor.b, num2);
			}
		}
		float num3 = Mathf.Pow(_backgroundTransparency, 0.4f);
		using (List<ToggleStyleInfo>.Enumerator enumerator2 = _toggleInputElements.GetEnumerator())
		{
			Color color3;
			Color color2;
			Color color4;
			int num4;
			ToggleStyleInfo current2;
			for (; enumerator2.MoveNext(); color3 = color2, color4 = ((num4 != 0) ? current2.CheckedBorder : current2.UncheckedBorder), current2.Element.style.backgroundColor = new Color(color3.r, color3.g, color3.b, color3.a * num3), SetBorderColor(current2.Element, new Color(color4.r, color4.g, color4.b, color4.a * num3)))
			{
				current2 = enumerator2.Current;
				Toggle firstAncestorOfType = current2.Element.GetFirstAncestorOfType<Toggle>();
				if (firstAncestorOfType != null)
				{
					num4 = (firstAncestorOfType.value ? 1 : 0);
					if (num4 != 0)
					{
						color2 = current2.CheckedBg;
						continue;
					}
				}
				else
				{
					num4 = 0;
				}
				color2 = current2.UncheckedBg;
			}
		}
		foreach (var (visualElement, color5) in _sliderTrackerElements)
		{
			visualElement.style.backgroundColor = new Color(color5.r, color5.g, color5.b, color5.a * num3);
		}
		bool flag2 = ++_counter % 30 == 0;
		if (flag2)
		{
			Refresh();
		}
		if (_miniBar.Element.resolvedStyle.display == DisplayStyle.Flex)
		{
			((Button)_miniBar.Element).text = _performanceMetrics.FPS.ToString();
			return;
		}
		if (_frameTimeLabel != null)
		{
			float frameTime = _performanceMetrics.FrameTime;
			_frameTimeStringBuilder.Clear();
			_frameTimeStringBuilder.AppendFormat("{0:F1}ms", frameTime);
			_frameTimeLabel.text = _frameTimeStringBuilder.ToString();
			IStyle style = _frameTimeLabel.style;
			Color color6;
			if (frameTime <= 18f)
			{
				color6 = FpsGoodColor;
			}
			else
			{
				color6 = ((frameTime <= 33f) ? FpsWarnColor : FpsBadColor);
			}
			style.color = color6;
		}
		if (flag2 && _metricsLabel != null)
		{
			string value = ColorUtility.ToHtmlStringRGBA(GetFpsColor(_performanceMetrics.FPS));
			int realTargetFrameRate = AzurCommonSettings.GetRealTargetFrameRate();
			int targetFrameRate = Application.targetFrameRate;
			_stringBuilder.Clear();
			_stringBuilder.Append("<color=#").Append(value).Append(">")
				.Append("FPS: ")
				.AppendFormat("{0,4}", _performanceMetrics.FPS)
				.Append("/")
				.Append((realTargetFrameRate > 0) ? realTargetFrameRate.ToString() : "-")
				.Append("/")
				.Append((targetFrameRate > 0) ? targetFrameRate.ToString() : "-")
				.Append("</color>")
				.Append(" | ")
				.Append("<color=#7A7BAB>")
				.Append("Grade: ")
				.Append(DeviceGradingManager.deviceGrade)
				.Append("(")
				.Append(DeviceGradingManager.deviceGradeLevel)
				.Append(") ")
				.AppendFormat("{0:F1}", DeviceGradingManager.deviceScore)
				.Append(" | ")
				.Append("Game: ")
				.Append(PresetNames[DeviceGradingManager.GraphicsQualityLevel])
				.Append("(")
				.Append(DeviceQualityValueHandler.MapLegacyLevel(DeviceGradingManager.GraphicsQualityLevel))
				.Append(") ")
				.Append("</color>")
				.Append(" | ")
				.Append(_performanceMetrics.RenderWidth)
				.Append("x")
				.Append(_performanceMetrics.RenderHeight)
				.Append(" (")
				.Append(_performanceMetrics.ResolutionWidth)
				.Append("x")
				.Append(_performanceMetrics.ResolutionHeight)
				.Append(") ")
				.AppendFormat("{0:F2}", _performanceMetrics.RenderScale)
				.Append(" | ")
				.Append("Tex: ")
				.Append(_performanceMetrics.TextureMemoryMB)
				.Append("MB");
			_metricsLabel.text = _stringBuilder.ToString();
			_metricsLabel.enableRichText = true;
		}
		if ((_bottomBarExpanded && _timingLabel != null) & flag2)
		{
			_detailStringBuilder.Clear();
			PerformanceMetrics performanceMetrics = _performanceMetrics;
			_detailStringBuilder.Append("<color=#7A7BAB>▌ Timing</color>\n");
			_detailStringBuilder.AppendFormat("  CPU Main:     {0,7:F2}ms\n", performanceMetrics.CpuMainThreadTime);
			_detailStringBuilder.AppendFormat("  CPU Render:   {0,7:F2}ms\n", performanceMetrics.CpuRenderThreadTime);
			_detailStringBuilder.AppendFormat("  GPU:          {0,7:F2}ms\n", performanceMetrics.GpuFrameTime);
			_detailStringBuilder.AppendFormat("  Present Wait: {0,7:F2}ms\n", performanceMetrics.CpuPresentWaitTime);
			_timingLabel.text = _detailStringBuilder.ToString();
			_detailStringBuilder.Clear();
			_detailStringBuilder.Append("<color=#7A7BAB>▌ Memory</color>\n");
			_detailStringBuilder.AppendFormat("  Unity Alloc:    {0}MB / {1}MB\n", (int)performanceMetrics.UnityMemUsage, (int)performanceMetrics.UnityTotalMemUsage);
			_detailStringBuilder.AppendFormat("  Graphics Driver: {0}MB\n", (int)performanceMetrics.UnityGraphicsMemUsage);
			_detailStringBuilder.AppendFormat("  Texture:         {0}MB\n", performanceMetrics.TextureMemoryMB);
			_detailStringBuilder.AppendFormat("  System:          {0}MB / {1}MB\n", (int)performanceMetrics.MemUsage, (int)performanceMetrics.TotalMem);
			_memoryLabel.text = _detailStringBuilder.ToString();
			_detailStringBuilder.Clear();
			_detailStringBuilder.Append("<color=#7A7BAB>▌ Device</color>\n");
			if (!string.IsNullOrEmpty(performanceMetrics.GraphicsDeviceName))
			{
				_detailStringBuilder.AppendFormat("  GPU: {0} ({1}MB)\n", performanceMetrics.GraphicsDeviceName, performanceMetrics.GraphicsMemorySize);
			}
			if (!string.IsNullOrEmpty(performanceMetrics.OperatingSystem))
			{
				_detailStringBuilder.AppendFormat("  OS:  {0}\n", performanceMetrics.OperatingSystem);
			}
			if (!string.IsNullOrEmpty(performanceMetrics.DeviceModel))
			{
				_detailStringBuilder.AppendFormat("  Device: {0}\n", performanceMetrics.DeviceModel);
			}
			if (!string.IsNullOrEmpty(_deviceSpecialState))
			{
				_detailStringBuilder.AppendFormat("  Special: {0}\n", _deviceSpecialState);
			}
			DeviceGradeHelper.SocInfo socInfo = DeviceGradeHelper.GetSocInfo();
			if (!string.IsNullOrEmpty(socInfo.SocModel))
			{
				_detailStringBuilder.AppendFormat("  SOC:  {0}\n", socInfo.SocModel);
			}
			if (!string.IsNullOrEmpty(socInfo.Hardware))
			{
				_detailStringBuilder.AppendFormat("  HW:   {0}\n", socInfo.Hardware);
			}
			if (!string.IsNullOrEmpty(socInfo.Board))
			{
				_detailStringBuilder.AppendFormat("  Board: {0}\n", socInfo.Board);
			}
			if (socInfo.AndroidApiLevel > 0)
			{
				_detailStringBuilder.AppendFormat("  API:  {0}\n", socInfo.AndroidApiLevel);
			}
			_deviceLabel.text = _detailStringBuilder.ToString();
		}
	}

	private static string GetDeviceSpecialState()
	{
		int brandGradeLevelOffset = DeviceGradeHelper.GetBrandGradeLevelOffset(SystemInfo.deviceModel, SystemInfo.operatingSystem);
		string text;
		if (brandGradeLevelOffset > 0)
		{
			text = "OpenHarmony Grade +1";
		}
		else
		{
			text = ((brandGradeLevelOffset >= 0) ? null : "Xiaomi Grade -1");
		}
		string text2 = text;
		bool flag = DevicePerformanceSettings.IsPadDevice();
		if (flag && text2 != null)
		{
			return "Pad | " + text2;
		}
		if (flag)
		{
			return "Pad";
		}
		return text2 ?? "None";
	}

	private static float SmoothModifier(float input)
	{
		return 1f / (1f + Mathf.Exp((0f - input) * 5f + 5f));
	}

	private void PositionMiniBarTopRight()
	{
		VisualElement element = _miniBar.Element;
		element.style.position = Position.Absolute;
		element.style.right = StyleKeyword.Auto;
		element.style.bottom = StyleKeyword.Auto;
		element.style.width = 52f;
		element.style.height = 48f;
		element.transform.position = Vector3.zero;
		if (!float.IsNaN(_miniBarLeft) && !float.IsNaN(_miniBarTop))
		{
			element.style.left = _miniBarLeft;
			element.style.top = _miniBarTop;
		}
		else
		{
			element.style.left = element.parent.resolvedStyle.width * 0.8f;
			element.style.top = element.parent.resolvedStyle.height * 0.1f;
		}
	}

	public void ExpandFromMiniBar()
	{
		if (_miniBar?.Element == null || _mainPanel == null || _miniBar.Element.resolvedStyle.display != DisplayStyle.Flex)
		{
			return;
		}
		_miniBar.Element.style.display = DisplayStyle.None;
		_mainPanel.style.display = DisplayStyle.Flex;
		SetInputBlocked(block: true);
		if (_contentPanel != null)
		{
			_contentPanel.schedule.Execute(() =>
			{
				_contentPanel.scrollOffset = _scrollPosition;
			}).ExecuteLater(1L);
		}
	}

	private static Color GetFpsColor(int fps)
	{
		if (fps >= 55)
		{
			return FpsGoodColor;
		}
		if (fps >= 30)
		{
			return FpsWarnColor;
		}
		return FpsBadColor;
	}

	private static void SetBorderColor(VisualElement el, Color c)
	{
		el.style.borderLeftColor = c;
		el.style.borderRightColor = c;
		el.style.borderTopColor = c;
		el.style.borderBottomColor = c;
	}

	private static void StyleInputField<T>(BaseField<T> field)
	{
		field.style.width = 60f;
		field.style.marginLeft = 4f;
		field.style.backgroundColor = Color.clear;
		field.style.borderLeftWidth = 0f;
		field.style.borderRightWidth = 0f;
		field.style.borderTopWidth = 0f;
		field.style.borderBottomWidth = 0f;
		field.style.paddingLeft = 0f;
		field.style.paddingRight = 0f;
		field.style.paddingTop = 0f;
		field.style.paddingBottom = 0f;
		field.RemoveFromClassList(BaseField<T>.ussClassName + "__label");
		VisualElement visualElement = field.Q(null, BaseField<T>.inputUssClassName);
		if (visualElement != null)
		{
			visualElement.style.backgroundColor = InputFieldBgColor;
			visualElement.style.borderBottomLeftRadius = 4f;
			visualElement.style.borderBottomRightRadius = 4f;
			visualElement.style.borderTopLeftRadius = 4f;
			visualElement.style.borderTopRightRadius = 4f;
			visualElement.style.borderBottomWidth = 1f;
			visualElement.style.borderRightWidth = 1f;
			visualElement.style.borderLeftWidth = 1f;
			visualElement.style.borderTopWidth = 1f;
			SetBorderColor(visualElement, InputFieldBorderColor);
			visualElement.style.color = InputFieldTextColor;
			visualElement.style.fontSize = 12f;
			visualElement.style.unityTextAlign = TextAnchor.MiddleCenter;
			visualElement.style.paddingTop = 1f;
			visualElement.style.paddingBottom = 1f;
			visualElement.style.paddingLeft = 2f;
			visualElement.style.paddingRight = 2f;
		}
	}

	private void TryInitUitk()
	{
		_document = gameObject.GetComponentInChildren<UIDocument>();
		if (_document == null)
		{
			Debug.LogError("AzurQualityDebugDrawer: UIDocument not found.");
			return;
		}
		VisualElement rootVisualElement = _document.rootVisualElement;
		if (_fontHandle == null)
		{
			try
			{
				AssetHandle assetHandle = AzurAssets.LoadAssetSync<Font>("UI/StaticPages/Fonts/a00_origin.otf");
				Font font = assetHandle?.AssetObject as Font;
				if (font != null)
				{
					_fontHandle = assetHandle;
					rootVisualElement.style.unityFontDefinition = FontDefinition.FromFont(font);
				}
				else
				{
					assetHandle?.Release();
					Debug.LogError("AzurQualityDebugDrawer: font not loaded at UI/StaticPages/Fonts/a00_origin.otf; using default.");
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("AzurQualityDebugDrawer: skip font loading at UI/StaticPages/Fonts/a00_origin.otf: " + ex.Message);
			}
		}
		_miniBar = new DragableElement(rootVisualElement.Q<Button>("MiniBar"));
		_mainPanel = rootVisualElement.Q<VisualElement>("Main");
		_contentPanel = _mainPanel.Q<ScrollView>("Content");
		_miniBar.RegisterDragEvents(() =>
		{
			_miniBar.Element.style.display = DisplayStyle.None;
			_mainPanel.style.display = DisplayStyle.Flex;
			SetInputBlocked(block: true);
			_contentPanel.schedule.Execute(() =>
			{
				_contentPanel.scrollOffset = _scrollPosition;
			}).ExecuteLater(1L);
		}, (float left, float top) =>
		{
			_miniBarLeft = left;
			_miniBarTop = top;
		});
		_topBar = _mainPanel.Q<VisualElement>("TopBar");
		InitTopBar();
		UpdateContent();
		_frameTimeLabel = _mainPanel.Q<Label>("FrameTime");
		_metricsLabel = _mainPanel.Q<Label>("Metrics");
		if (_frameTimeLabel != null)
		{
			_frameTimeLabel.style.fontSize = 13f;
			_frameTimeLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
			_frameTimeLabel.style.paddingLeft = 6f;
			_frameTimeLabel.style.paddingRight = 6f;
		}
		if (_metricsLabel != null)
		{
			_metricsLabel.style.fontSize = 12f;
			_metricsLabel.style.paddingLeft = 6f;
			_metricsLabel.style.paddingRight = 6f;
		}
		VisualElement visualElement = _mainPanel.Q<VisualElement>("BottomBar");
		if (visualElement == null)
		{
			return;
		}
		visualElement.style.backgroundColor = MetricsBgColor;
		visualElement.style.borderBottomLeftRadius = 8f;
		visualElement.style.borderBottomRightRadius = 8f;
		visualElement.style.borderTopLeftRadius = 4f;
		visualElement.style.borderTopRightRadius = 4f;
		visualElement.style.paddingTop = 4f;
		visualElement.style.paddingBottom = 4f;
		visualElement.style.flexDirection = FlexDirection.Column;
		VisualElement visualElement2 = new VisualElement();
		visualElement2.style.flexDirection = FlexDirection.Row;
		visualElement2.style.flexGrow = 1f;
		visualElement2.style.alignItems = Align.Stretch;
		_bottomBarRow = visualElement2;
		visualElement.Remove(_metricsLabel);
		visualElement.Remove(_frameTimeLabel);
		_bottomBarRow.Add(_metricsLabel);
		_bottomBarRow.Add(_frameTimeLabel);
		Button button = new Button();
		button.text = "▲";
		button.style.fontSize = 12f;
		button.style.paddingTop = 2f;
		button.style.paddingBottom = 2f;
		button.style.paddingLeft = 4f;
		button.style.paddingRight = 4f;
		button.style.width = 28f;
		button.style.backgroundColor = DefaultButtonColor;
		button.style.borderBottomLeftRadius = 4f;
		button.style.borderBottomRightRadius = 4f;
		button.style.borderTopLeftRadius = 4f;
		button.style.borderTopRightRadius = 4f;
		button.style.color = new Color(0.25f, 0.25f, 0.35f);
		button.style.flexShrink = 0f;
		button.style.alignSelf = Align.Center;
		_expandButton = button;
		_expandButton.RegisterCallback((ClickEvent _) =>
		{
			_bottomBarExpanded = !_bottomBarExpanded;
			_expandButton.text = (_bottomBarExpanded ? "▼" : "▲");
			_detailRow.style.display = ((!_bottomBarExpanded) ? DisplayStyle.None : DisplayStyle.Flex);
			if (_gradeRow != null)
			{
				_gradeRow.style.display = ((!_bottomBarExpanded) ? DisplayStyle.None : DisplayStyle.Flex);
			}
			if (_bottomBarExpanded)
			{
				UpdateGradeDropdown();
			}
		});
		_bottomBarRow.Add(_expandButton);
		VisualElement visualElement3 = new VisualElement();
		visualElement3.style.flexDirection = FlexDirection.Row;
		visualElement3.style.paddingLeft = 6f;
		visualElement3.style.paddingRight = 6f;
		visualElement3.style.paddingTop = 2f;
		visualElement3.style.paddingBottom = 4f;
		visualElement3.style.display = DisplayStyle.None;
		_detailRow = visualElement3;
		Color color = new Color(0.25f, 0.25f, 0.35f);
		Label label = new Label();
		label.style.fontSize = 11f;
		label.style.flexGrow = 1f;
		label.style.flexBasis = 0f;
		label.style.whiteSpace = WhiteSpace.Normal;
		label.style.color = color;
		_timingLabel = label;
		_timingLabel.enableRichText = true;
		Label label2 = new Label();
		label2.style.fontSize = 11f;
		label2.style.flexGrow = 1f;
		label2.style.flexBasis = 0f;
		label2.style.whiteSpace = WhiteSpace.Normal;
		label2.style.color = color;
		_memoryLabel = label2;
		_memoryLabel.enableRichText = true;
		Label label3 = new Label();
		label3.style.fontSize = 11f;
		label3.style.flexGrow = 1f;
		label3.style.flexBasis = 0f;
		label3.style.whiteSpace = WhiteSpace.Normal;
		label3.style.color = color;
		_deviceLabel = label3;
		_deviceLabel.enableRichText = true;
		_detailRow.Add(_timingLabel);
		_detailRow.Add(_memoryLabel);
		_detailRow.Add(_deviceLabel);
		visualElement.Insert(0, _bottomBarRow);
		VisualElement visualElement4 = new VisualElement();
		visualElement4.style.flexDirection = FlexDirection.Row;
		visualElement4.style.alignItems = Align.Center;
		visualElement4.style.paddingLeft = 6f;
		visualElement4.style.paddingRight = 6f;
		visualElement4.style.paddingTop = 2f;
		visualElement4.style.paddingBottom = 2f;
		visualElement4.style.display = DisplayStyle.None;
		_gradeRow = visualElement4;
		Label label4 = new Label("DeviceGrade:");
		label4.style.fontSize = 11f;
		label4.style.color = new Color(0.478f, 0.482f, 0.671f);
		label4.style.unityFontStyleAndWeight = FontStyle.Bold;
		label4.style.marginRight = 6f;
		label4.style.alignSelf = Align.Center;
		_gradeLabel = label4;
		_gradeRow.Add(_gradeLabel);
		DropdownField dropdownField = new DropdownField();
		dropdownField.name = "GradeDropdown";
		dropdownField.style.fontSize = 11f;
		dropdownField.style.flexGrow = 1f;
		dropdownField.style.flexShrink = 1f;
		dropdownField.style.alignSelf = Align.Center;
		dropdownField.style.overflow = Overflow.Hidden;
		_gradeDropdown = dropdownField;
		_gradeDropdown.choices.Clear();
		_originalGradeLevel = DeviceGradingManager.deviceGradeLevel;
		for (int num = 0; num <= 9; num++)
		{
			string text = AzurQuality.GetQualityDisplayName((EAzurQuality)num);
			if (num == _originalGradeLevel)
			{
				text += " (当前设备)";
			}
			_gradeDropdown.choices.Add(text);
		}
		_gradeDropdown.index = 0;
		_gradeDropdown.RegisterValueChangedCallback((ChangeEvent<string> evt) =>
		{
			int num2 = _gradeDropdown.choices.IndexOf(evt.newValue);
			if (num2 >= 0)
			{
				DeviceGradingManager.ForceSetDeviceGradeLevel(num2);
				UpdateGradeDropdown();
			}
		});
		_gradeRow.Add(_gradeDropdown);
		visualElement.Add(_gradeRow);
		visualElement.Add(_detailRow);
	}

	private void InitTopBar()
	{
		Slider slider = _topBar.Q<Slider>("Transparency");
		slider.value = _backgroundTransparency;
		slider.RegisterValueChangedCallback((ChangeEvent<float> evt) =>
		{
			_backgroundTransparency = evt.newValue;
			_autoTransparentStep = 0f;
		});
		Button autoTransButton = _topBar.Q<Button>("AutoTransButton");
		autoTransButton.RegisterCallback((ClickEvent _) =>
		{
			_autoTransparent = !_autoTransparent;
			autoTransButton.style.backgroundColor = (_autoTransparent ? ActiveButtonColor : DefaultButtonColor);
		});
		autoTransButton.style.backgroundColor = (_autoTransparent ? ActiveButtonColor : DefaultButtonColor);
		_topBar.Q<Button>("MiniButton").RegisterCallback((ClickEvent _) =>
		{
			_scrollPosition = _contentPanel.scrollOffset;
			_mainPanel.style.display = DisplayStyle.None;
			_miniBar.Element.style.display = DisplayStyle.Flex;
			SetInputBlocked(block: false, setCursor: false);
			PositionMiniBarTopRight();
		});
		Button button = _topBar.Q<Button>("CloseButton");
		button.style.width = button.style.height;
		button.RegisterCallback((ClickEvent _) =>
		{
			Object.DestroyImmediate(gameObject);
		});
	}

	private void UpdateContent()
	{
		if (_contentPanel == null)
		{
			Debug.LogError("AzurQualityDebugDrawer: Content panel not found.");
			return;
		}
		_contentPanel.Clear();
		_cardElements.Clear();
		_toggleInputElements.Clear();
		_sliderTrackerElements.Clear();
		_rendererFeatureToggles.Clear();
		_dynamicPassToggles.Clear();
		InitRendererFeaturesUitk();
		InitDynamicPassesUitk();
		foreach (QualityAgentForDrawing qualityAgent in _qualityAgents)
		{
			VisualElement visualElement = CreateCard();
			qualityAgent.FoldoutVe = new Foldout
			{
				text = qualityAgent.Header,
				value = false
			};
			StyleFoldout(qualityAgent.FoldoutVe);
			VisualElement child = InitPresetLevelBar(qualityAgent);
			List<VisualElement> list = InitAgentItemsUitk(qualityAgent);
			qualityAgent.FoldoutVe.Add(child);
			foreach (VisualElement item in list)
			{
				qualityAgent.FoldoutVe.Add(item);
			}
			visualElement.Add(qualityAgent.FoldoutVe);
			_contentPanel.Add(visualElement);
			_cardElements.Add(visualElement);
			if (qualityAgent.Agent.HasQualityLevel)
			{
				visualElement.style.backgroundColor = new Color(QualityCardBgColor.r, QualityCardBgColor.g, QualityCardBgColor.b, CardBgColor.a * _backgroundTransparency);
				UpdatePresetButton(qualityAgent);
			}
		}
	}

	private VisualElement CreateCard()
	{
		VisualElement visualElement = new VisualElement();
		visualElement.style.backgroundColor = new Color(CardBgColor.r, CardBgColor.g, CardBgColor.b, CardBgColor.a * _backgroundTransparency);
		visualElement.style.borderBottomLeftRadius = 8f;
		visualElement.style.borderBottomRightRadius = 8f;
		visualElement.style.borderTopLeftRadius = 8f;
		visualElement.style.borderTopRightRadius = 8f;
		visualElement.style.marginTop = 4f;
		visualElement.style.marginBottom = 2f;
		visualElement.style.paddingLeft = 4f;
		visualElement.style.paddingRight = 4f;
		visualElement.style.paddingBottom = 3f;
		visualElement.style.paddingTop = 2f;
		return visualElement;
	}

	private void StyleFoldout(VisualElement foldout)
	{
		foldout.style.backgroundColor = Color.clear;
		VisualElement visualElement = foldout.Q<VisualElement>(null, Foldout.ussClassName + "__content");
		if (visualElement != null)
		{
			visualElement.style.backgroundColor = Color.clear;
		}
		Toggle toggle = foldout.Q<Toggle>();
		if (toggle != null)
		{
			toggle.style.color = new Color(0.25f, 0.25f, 0.35f);
			toggle.style.backgroundColor = Color.clear;
			VisualElement visualElement2 = toggle.Q<VisualElement>(null, Toggle.ussClassName + "__input");
			if (visualElement2 != null)
			{
				_toggleInputElements.Add(new ToggleStyleInfo
				{
					Element = visualElement2,
					UncheckedBg = FoldoutToggleUncheckedBg,
					CheckedBg = FoldoutToggleCheckedBg,
					UncheckedBorder = FoldoutToggleUncheckedBorder,
					CheckedBorder = FoldoutToggleCheckedBorder
				});
			}
			Label label = toggle.Q<Label>();
			if (label != null)
			{
				label.style.color = new Color(0.25f, 0.25f, 0.35f);
			}
		}
	}

	private void InitRendererFeaturesUitk()
	{
		_rendererFeatureData = UniversalRenderPipeline.asset?.sceneRendererData;
		if (_rendererFeatureData?.rendererFeatures == null)
		{
			return;
		}
		VisualElement visualElement = CreateCard();
		Foldout foldout = new Foldout
		{
			text = "Render Features (" + _rendererFeatureData.name + ")",
			value = false
		};
		StyleFoldout(foldout);
		Toggle toggle = foldout.Q<Toggle>();
		if (toggle != null)
		{
			toggle.style.backgroundColor = DescBgColor;
			toggle.style.borderTopLeftRadius = 4f;
			toggle.style.borderTopRightRadius = 4f;
			toggle.style.borderBottomLeftRadius = 4f;
			toggle.style.borderBottomRightRadius = 4f;
		}
		foreach (ScriptableRendererFeature feature in _rendererFeatureData.rendererFeatures)
		{
			if (!(feature == null))
			{
				string text = feature.GetType().Name;
				string text2 = ((string.IsNullOrEmpty(feature.name) || feature.name == text) ? text : (feature.name + " (" + text + ")"));
				Toggle toggle2 = new Toggle();
				toggle2.text = text2;
				toggle2.value = feature.isActive;
				toggle2.style.fontSize = 13f;
				toggle2.style.marginTop = 1f;
				toggle2.style.marginBottom = 1f;
				Toggle toggle3 = toggle2;
				VisualElement visualElement2 = toggle3.Q<VisualElement>(null, Toggle.ussClassName + "__input");
				if (visualElement2 != null)
				{
					_toggleInputElements.Add(new ToggleStyleInfo
					{
						Element = visualElement2,
						UncheckedBg = ItemToggleUncheckedBg,
						CheckedBg = ItemToggleCheckedBg,
						UncheckedBorder = ItemToggleUncheckedBorder,
						CheckedBorder = ItemToggleCheckedBorder
					});
				}
				toggle3.RegisterValueChangedCallback((ChangeEvent<bool> evt) =>
				{
					feature.SetActive(evt.newValue);
				});
				foldout.Add(toggle3);
				_rendererFeatureToggles.Add((feature, toggle3));
			}
		}
		visualElement.Add(foldout);
		_contentPanel.Add(visualElement);
		_cardElements.Add(visualElement);
	}

	private void InitDynamicPassesUitk()
	{
		RenderDataHub renderDataHub = RenderDataHub.Instance;
		_dynamicPassVersion = renderDataHub.DynamicPassVersion;
		if (renderDataHub.DynamicPasses.Count == 0)
		{
			return;
		}
		VisualElement visualElement = CreateCard();
		Foldout foldout = new Foldout
		{
			text = "Dynamic Passes",
			value = false
		};
		StyleFoldout(foldout);
		Toggle toggle = foldout.Q<Toggle>();
		if (toggle != null)
		{
			toggle.style.backgroundColor = DynamicPassHeaderColor;
			toggle.style.borderTopLeftRadius = 4f;
			toggle.style.borderTopRightRadius = 4f;
			toggle.style.borderBottomLeftRadius = 4f;
			toggle.style.borderBottomRightRadius = 4f;
		}
		foreach (RenderDataHub.DynamicPassRegistration dynamicPass in renderDataHub.DynamicPasses)
		{
			ScriptableRenderPass pass = dynamicPass.Pass;
			if (pass != null)
			{
				string arg = dynamicPass.RenderType.ToString();
				Toggle toggle2 = new Toggle();
				toggle2.text = $"[{arg}] {pass.GetType().Name} ({pass.renderPassEvent})";
				toggle2.value = dynamicPass.IsActive;
				toggle2.style.fontSize = 13f;
				toggle2.style.marginTop = 1f;
				toggle2.style.marginBottom = 1f;
				Toggle toggle3 = toggle2;
				VisualElement visualElement2 = toggle3.Q<VisualElement>(null, Toggle.ussClassName + "__input");
				if (visualElement2 != null)
				{
					_toggleInputElements.Add(new ToggleStyleInfo
					{
						Element = visualElement2,
						UncheckedBg = ItemToggleUncheckedBg,
						CheckedBg = ItemToggleCheckedBg,
						UncheckedBorder = ItemToggleUncheckedBorder,
						CheckedBorder = ItemToggleCheckedBorder
					});
				}
				toggle3.RegisterValueChangedCallback((ChangeEvent<bool> evt) =>
				{
					renderDataHub.SetDynamicPassActive(pass, evt.newValue);
				});
				foldout.Add(toggle3);
				_dynamicPassToggles.Add((dynamicPass, toggle3));
			}
		}
		visualElement.Add(foldout);
		_contentPanel.Add(visualElement);
		_cardElements.Add(visualElement);
	}

	private VisualElement InitPresetLevelBar(QualityAgentForDrawing agentWrapper)
	{
		VisualElement visualElement = new VisualElement();
		visualElement.style.flexGrow = 0f;
		visualElement.style.flexDirection = FlexDirection.Row;
		visualElement.style.paddingTop = 1f;
		visualElement.style.paddingBottom = 1f;
		visualElement.style.paddingRight = 2f;
		VisualElement visualElement2 = visualElement;
		QualityAgent agent = agentWrapper.Agent;
		Label label = new Label(agent.DataGeneric.GetType().Name);
		label.style.flexGrow = 1f;
		label.style.unityTextAlign = TextAnchor.MiddleLeft;
		label.style.fontSize = 13f;
		label.style.unityFontStyleAndWeight = FontStyle.Bold;
		label.style.color = new Color(0.25f, 0.25f, 0.35f);
		label.style.paddingLeft = 4f;
		Label child = label;
		visualElement2.Add(child);
		visualElement2.Add(InitPresetButton(agentWrapper, EAzurQuality.Default, "O", 28f));
		foreach (EAzurQuality key in agent.QualityPresets.Keys)
		{
			if (key != EAzurQuality.Default)
			{
				string qualityDisplayName = AzurQuality.GetQualityDisplayName(key);
				visualElement2.Add(InitPresetButton(agentWrapper, key, qualityDisplayName));
			}
		}
		return visualElement2;
	}

	private Button InitPresetButton(QualityAgentForDrawing agentWrapper, EAzurQuality quality, string text, float fixedWidth = 0f)
	{
		Color color = new Color(DefaultButtonColor.r * 0.85f, DefaultButtonColor.g * 0.85f, DefaultButtonColor.b * 0.85f);
		Button button = new Button();
		button.name = quality.ToString();
		button.text = text;
		button.style.backgroundColor = DefaultButtonColor;
		button.style.borderBottomWidth = 1f;
		button.style.borderRightWidth = 1f;
		button.style.borderLeftWidth = 1f;
		button.style.borderTopWidth = 1f;
		button.style.borderBottomLeftRadius = 4f;
		button.style.borderBottomRightRadius = 4f;
		button.style.borderTopLeftRadius = 4f;
		button.style.borderTopRightRadius = 4f;
		button.style.borderBottomColor = color;
		button.style.borderRightColor = color;
		button.style.borderLeftColor = color;
		button.style.borderTopColor = color;
		button.style.unityTextAlign = TextAnchor.MiddleCenter;
		button.style.marginLeft = 1f;
		button.style.marginRight = 1f;
		button.style.paddingTop = 1f;
		button.style.paddingBottom = 1f;
		button.style.color = new Color(0.25f, 0.25f, 0.35f);
		button.style.width = ((fixedWidth > 0f) ? fixedWidth : 75f);
		button.style.flexShrink = 0f;
		button.RegisterCallback((ClickEvent _) =>
		{
			agentWrapper.Agent.ChangeQuality(quality, applyChange: true, force: true);
			ForceUpdateAgentItemsUitk(agentWrapper);
			UpdatePresetButton(agentWrapper);
		});
		return button;
	}

	private List<VisualElement> InitAgentItemsUitk(QualityAgentForDrawing agentWrapper)
	{
		QualityAgent agent = agentWrapper.Agent;
		List<VisualElement> list = new List<VisualElement>();
		string text = "";
		foreach (KeyValuePair<string, QualityItem> qualityItem3 in agent.QualityItems)
		{
			var (id, qualityItem2) = qualityItem3;
			string text3 = qualityItem2.Name;
			string text4 = "";
			bool isQualityControlled = IsQualityControlled(agent, id);
			string[] array = text3.Split("/");
			if (array.Length > 1)
			{
				text4 = array[0];
				text3 = array[1];
			}
			if (text4 != "" && text4 != text)
			{
				Label label = new Label(text4);
				label.style.fontSize = 12f;
				label.style.unityTextAlign = TextAnchor.MiddleLeft;
				label.style.unityFontStyleAndWeight = new StyleEnum<FontStyle>(FontStyle.Bold);
				label.style.color = GroupNameColor;
				label.style.marginTop = 3f;
				label.style.marginBottom = 1f;
				label.style.paddingLeft = 6f;
				label.style.borderLeftWidth = 3f;
				label.style.borderLeftColor = GroupNameColor;
				Label item = label;
				text = text4;
				list.Add(item);
			}
			if (qualityItem2.Description != "")
			{
				Label label2 = new Label(text3);
				label2.text = qualityItem2.Description;
				label2.style.fontSize = 11f;
				label2.style.color = new Color(0.55f, 0.45f, 0.15f);
				label2.style.backgroundColor = DescBgColor;
				label2.style.borderBottomLeftRadius = 4f;
				label2.style.borderBottomRightRadius = 4f;
				label2.style.borderTopLeftRadius = 4f;
				label2.style.borderTopRightRadius = 4f;
				label2.style.borderBottomWidth = 1f;
				label2.style.borderRightWidth = 1f;
				label2.style.borderLeftWidth = 1f;
				label2.style.borderTopWidth = 1f;
				label2.style.borderBottomColor = DescBorderColor;
				label2.style.borderRightColor = DescBorderColor;
				label2.style.borderLeftColor = DescBorderColor;
				label2.style.borderTopColor = DescBorderColor;
				label2.style.paddingLeft = 6f;
				label2.style.paddingTop = 1f;
				label2.style.paddingBottom = 1f;
				label2.style.marginLeft = 6f;
				label2.style.marginRight = 18f;
				Label item2 = label2;
				list.Add(item2);
			}
			switch (qualityItem2.ItemType)
			{
			case QualityItemType.Toggle:
			{
				QualityItemBool qualityItemBool = (QualityItemBool)qualityItem2;
				Toggle toggle = new Toggle();
				toggle.name = qualityItem2.Name;
				toggle.text = text3;
				toggle.value = qualityItemBool.Value;
				toggle.style.fontSize = 13f;
				toggle.style.marginTop = 1f;
				toggle.style.marginBottom = 1f;
				Toggle toggle2 = toggle;
				SetQualityControlledLabel(toggle2, isQualityControlled);
				VisualElement visualElement2 = toggle2.Q<VisualElement>(null, Toggle.ussClassName + "__input");
				if (visualElement2 != null)
				{
					_toggleInputElements.Add(new ToggleStyleInfo
					{
						Element = visualElement2,
						UncheckedBg = ItemToggleUncheckedBg,
						CheckedBg = ItemToggleCheckedBg,
						UncheckedBorder = ItemToggleUncheckedBorder,
						CheckedBorder = ItemToggleCheckedBorder
					});
				}
				toggle2.RegisterValueChangedCallback((ChangeEvent<bool> evt) =>
				{
					QualityItemBool qualityItemBool2 = (QualityItemBool)agent.QualityItems.get_Item(id);
					qualityItemBool2.Value = evt.newValue;
					qualityItemBool2.TriggerValueChanged();
					agent.Refresh();
					UpdatePresetButton(agentWrapper);
				});
				list.Add(toggle2);
				break;
			}
			case QualityItemType.IntSlider:
			{
				QualityItemInt intSliderItem = (QualityItemInt)qualityItem2;
				SliderInt sliderInt = new SliderInt();
				sliderInt.name = qualityItem2.Name;
				sliderInt.label = text3;
				sliderInt.value = intSliderItem.Value;
				sliderInt.lowValue = intSliderItem.MinValue;
				sliderInt.highValue = intSliderItem.MaxValue;
				sliderInt.style.fontSize = 13f;
				sliderInt.style.marginTop = 1f;
				sliderInt.style.marginBottom = 1f;
				SliderInt slider3 = sliderInt;
				SetQualityControlledLabel(slider3, isQualityControlled);
				IntegerField inputField2 = new IntegerField
				{
					name = "value",
					value = intSliderItem.Value
				};
				StyleInputField(inputField2);
				slider3.Add(inputField2);
				VisualElement visualElement3 = slider3.Q<VisualElement>(null, BaseSlider<int>.ussClassName + "__tracker");
				if (visualElement3 != null)
				{
					_sliderTrackerElements.Add((visualElement3, SliderTrackerBaseColor));
				}
				slider3.RegisterValueChangedCallback((ChangeEvent<int> evt) =>
				{
					QualityItemInt qualityItemInt = (QualityItemInt)agent.QualityItems.get_Item(id);
					qualityItemInt.Value = evt.newValue;
					qualityItemInt.TriggerValueChanged();
					inputField2.SetValueWithoutNotify(qualityItemInt.Value);
					agent.Refresh();
					UpdatePresetButton(agentWrapper);
				});
				inputField2.RegisterValueChangedCallback((ChangeEvent<int> evt) =>
				{
					int num = Mathf.Clamp(evt.newValue, intSliderItem.MinValue, intSliderItem.MaxValue);
					QualityItemInt qualityItemInt = (QualityItemInt)agent.QualityItems.get_Item(id);
					if (num != qualityItemInt.Value)
					{
						qualityItemInt.Value = num;
						qualityItemInt.TriggerValueChanged();
						slider3.SetValueWithoutNotify(num);
						agent.Refresh();
						UpdatePresetButton(agentWrapper);
					}
					else if (evt.newValue != num)
					{
						inputField2.SetValueWithoutNotify(num);
					}
				});
				list.Add(slider3);
				break;
			}
			case QualityItemType.FloatSlider:
			{
				QualityItemFloat floatSliderItem = (QualityItemFloat)qualityItem2;
				Slider slider = new Slider();
				slider.name = qualityItem2.Name;
				slider.label = text3;
				slider.value = floatSliderItem.Value;
				slider.lowValue = floatSliderItem.MinValue;
				slider.highValue = floatSliderItem.MaxValue;
				slider.style.fontSize = 13f;
				slider.style.marginTop = 1f;
				slider.style.marginBottom = 1f;
				Slider slider2 = slider;
				SetQualityControlledLabel(slider2, isQualityControlled);
				FloatField inputField = new FloatField
				{
					name = "value",
					value = floatSliderItem.Value
				};
				StyleInputField(inputField);
				slider2.Add(inputField);
				VisualElement visualElement = slider2.Q<VisualElement>(null, BaseSlider<float>.ussClassName + "__tracker");
				if (visualElement != null)
				{
					_sliderTrackerElements.Add((visualElement, SliderTrackerBaseColor));
				}
				slider2.RegisterValueChangedCallback((ChangeEvent<float> evt) =>
				{
					float num = Mathf.Round(evt.newValue * 100f) * 0.01f;
					QualityItemFloat qualityItemFloat = (QualityItemFloat)agent.QualityItems.get_Item(id);
					qualityItemFloat.Value = num;
					qualityItemFloat.TriggerValueChanged();
					inputField.SetValueWithoutNotify(num);
					agent.Refresh();
					UpdatePresetButton(agentWrapper);
				});
				inputField.RegisterValueChangedCallback((ChangeEvent<float> evt) =>
				{
					float num = Mathf.Clamp(evt.newValue, floatSliderItem.MinValue, floatSliderItem.MaxValue);
					num = Mathf.Round(num * 100f) * 0.01f;
					QualityItemFloat qualityItemFloat = (QualityItemFloat)agent.QualityItems.get_Item(id);
					if (Mathf.Abs(num - qualityItemFloat.Value) > Mathf.Epsilon)
					{
						qualityItemFloat.Value = num;
						qualityItemFloat.TriggerValueChanged();
						slider2.SetValueWithoutNotify(num);
						agent.Refresh();
						UpdatePresetButton(agentWrapper);
					}
					else if (Mathf.Abs(evt.newValue - num) > Mathf.Epsilon)
					{
						inputField.SetValueWithoutNotify(num);
					}
				});
				list.Add(slider2);
				break;
			}
			case QualityItemType.EnumString:
			{
				IQualityItemEnum qualityItemEnum = (IQualityItemEnum)qualityItem2;
				DropdownField dropdownField = new DropdownField();
				dropdownField.name = qualityItem2.Name;
				dropdownField.label = text3;
				dropdownField.style.fontSize = 13f;
				dropdownField.style.marginTop = 1f;
				dropdownField.style.marginBottom = 1f;
				DropdownField dropdownField2 = dropdownField;
				SetQualityControlledLabel(dropdownField2, isQualityControlled);
				dropdownField2.choices.Clear();
				dropdownField2.choices.AddRange(qualityItemEnum.GetEnumStrings());
				dropdownField2.index = qualityItemEnum.GetIndex();
				dropdownField2.RegisterValueChangedCallback((ChangeEvent<string> _) =>
				{
					IQualityItemEnum qualityItemEnum2 = (IQualityItemEnum)agent.QualityItems.get_Item(id);
					qualityItemEnum2.SetIndex(dropdownField2.index);
					qualityItemEnum2.TriggerValueChanged();
					agent.Refresh();
					UpdatePresetButton(agentWrapper);
				});
				list.Add(dropdownField2);
				break;
			}
			}
		}
		return list;
	}

	private static bool IsQualityControlled(QualityAgent agent, string id)
	{
		foreach (var (eAzurQuality2, dictionary2) in agent.QualityPresets)
		{
			if (eAzurQuality2 != EAzurQuality.Default && eAzurQuality2 != EAzurQuality.Disabled && dictionary2 != null && dictionary2.ContainsKey(id))
			{
				return true;
			}
		}
		return false;
	}

	private static void SetQualityControlledLabel(VisualElement field, bool isQualityControlled)
	{
		if (isQualityControlled)
		{
			Label label = field.Q<Label>();
			if (label != null)
			{
				label.style.unityFontStyleAndWeight = FontStyle.Bold;
			}
		}
	}

	private bool ForceUpdateAgentItemsUitk(QualityAgentForDrawing agentWrapper)
	{
		bool result = false;
		foreach (var (_, qualityItem2) in agentWrapper.Agent.QualityItems)
		{
			string text2 = qualityItem2.Name;
			switch (qualityItem2.ItemType)
			{
			case QualityItemType.Toggle:
			{
				QualityItemBool qualityItemBool = (QualityItemBool)qualityItem2;
				Toggle toggle = agentWrapper.FoldoutVe.Q<Toggle>(text2);
				if (toggle != null && toggle.value != qualityItemBool.Value)
				{
					result = true;
					toggle.SetValueWithoutNotify(qualityItemBool.Value);
				}
				break;
			}
			case QualityItemType.IntSlider:
			{
				QualityItemInt qualityItemInt = (QualityItemInt)qualityItem2;
				SliderInt sliderInt = agentWrapper.FoldoutVe.Q<SliderInt>(text2);
				if (sliderInt != null && sliderInt.value != qualityItemInt.Value)
				{
					result = true;
					sliderInt.SetValueWithoutNotify(qualityItemInt.Value);
					sliderInt.Q<IntegerField>("value")?.SetValueWithoutNotify(qualityItemInt.Value);
				}
				break;
			}
			case QualityItemType.FloatSlider:
			{
				QualityItemFloat qualityItemFloat = (QualityItemFloat)qualityItem2;
				Slider slider = agentWrapper.FoldoutVe.Q<Slider>(text2);
				if (slider != null && !Mathf.Approximately(slider.value, qualityItemFloat.Value))
				{
					result = true;
					slider.SetValueWithoutNotify(qualityItemFloat.Value);
					slider.Q<FloatField>("value")?.SetValueWithoutNotify(qualityItemFloat.Value);
				}
				break;
			}
			case QualityItemType.EnumString:
			{
				IQualityItemEnum qualityItemEnum = (IQualityItemEnum)qualityItem2;
				DropdownField dropdownField = agentWrapper.FoldoutVe.Q<DropdownField>(text2);
				if (dropdownField == null)
				{
					break;
				}
				int index = qualityItemEnum.GetIndex();
				if (dropdownField.index != index)
				{
					result = true;
					string[] enumStrings = qualityItemEnum.GetEnumStrings();
					if (dropdownField.choices.Count != enumStrings.Length)
					{
						dropdownField.choices = enumStrings.ToList();
					}
					dropdownField.SetValueWithoutNotify(dropdownField.choices.get_Item(index));
				}
				break;
			}
			}
		}
		return result;
	}

	private void UpdatePresetButton(QualityAgentForDrawing agentWrapper)
	{
		QualityAgent agent = agentWrapper.Agent;
		if (!agent.HasQualityLevel)
		{
			return;
		}
		EAzurQuality eAzurQuality = DetectMatchingPreset(agent);
		foreach (EAzurQuality key in agent.QualityPresets.Keys)
		{
			Button button = agentWrapper.FoldoutVe.Q<Button>(key.ToString());
			if (button != null)
			{
				bool flag = key != EAzurQuality.Default && key == eAzurQuality;
				button.style.backgroundColor = (flag ? new Color(0.937f, 0.859f, 0.533f) : DefaultButtonColor);
				button.style.color = (flag ? new Color(0.25f, 0.25f, 0.35f) : new Color(0.25f, 0.25f, 0.35f));
			}
		}
	}

	public static EAzurQuality DetectMatchingPreset(QualityAgent agent)
	{
		if (agent.Quality == EAzurQuality.Disabled)
		{
			return EAzurQuality.Disabled;
		}
		if (agent.Quality != EAzurQuality.Default && agent.QualityPresets.TryGetValue(agent.Quality, out var value) && value != null && IsPresetMatch(agent, value))
		{
			return agent.Quality;
		}
		foreach (var (eAzurQuality2, presetItems) in agent.QualityPresets)
		{
			if (eAzurQuality2 != EAzurQuality.Default && eAzurQuality2 != EAzurQuality.Disabled && IsPresetMatch(agent, presetItems))
			{
				return eAzurQuality2;
			}
		}
		return EAzurQuality.Default;
	}

	public static bool IsPresetMatch(QualityAgent agent, Dictionary<string, QualityItem> presetItems)
	{
		foreach (KeyValuePair<string, QualityItem> presetItem in presetItems)
		{
			presetItem.Deconstruct(out var key, out var value);
			string key2 = key;
			QualityItem qualityItem = value;
			if (!agent.QualityItems.TryGetValue(key2, out var value2))
			{
				return false;
			}
			value = qualityItem;
			if (!(value is QualityItemBool))
			{
				if (!(value is QualityItemInt))
				{
					if (value is QualityItemFloat && value2 is QualityItemFloat qualityItemFloat)
					{
						if (!Mathf.Approximately(qualityItemFloat.Value, ((QualityItemFloat)qualityItem).Value))
						{
							return false;
						}
						continue;
					}
				}
				else if (value2 is QualityItemInt qualityItemInt)
				{
					if (qualityItemInt.Value != ((QualityItemInt)qualityItem).Value)
					{
						return false;
					}
					continue;
				}
			}
			else if (value2 is QualityItemBool qualityItemBool)
			{
				if (qualityItemBool.Value != ((QualityItemBool)qualityItem).Value)
				{
					return false;
				}
				continue;
			}
			if (value is IQualityItemEnum qualityItemEnum && value2 is IQualityItemEnum qualityItemEnum2)
			{
				if (qualityItemEnum2.GetIndex() != qualityItemEnum.GetIndex())
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	private void UpdateGradeDropdown(bool syncSelection = true)
	{
		if (_gradeDropdown != null && syncSelection)
		{
			int index = Mathf.Clamp(DeviceGradingManager.deviceGradeLevel, 0, _gradeDropdown.choices.Count - 1);
			_gradeDropdown.SetValueWithoutNotify(_gradeDropdown.choices.get_Item(index));
		}
	}
}
