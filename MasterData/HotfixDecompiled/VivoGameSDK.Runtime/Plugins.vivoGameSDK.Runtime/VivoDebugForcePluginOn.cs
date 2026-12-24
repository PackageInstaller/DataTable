namespace Plugins.vivoGameSDK.Runtime
{
	public class VivoDebugForcePluginOn : MonoBehaviour
	{
		[Tooltip("强制开启 VG_PLUGIN_ON，使 PostProcessPass 更新 Depth、Motion Vector 和 TAA Jitter")]
		public bool forceEnable = true;

		[Tooltip("自动调用一次 ManualInit，等同于手动开启 Launcher，并启用 SeparateUIFeature")]
		public bool autoInitSDK = true;

		[Tooltip("显示提交给 vivo 的 Color、UI、Depth、Motion Vector 和 Jitter 信息")]
		[Header("纹理预览")]
		public bool showPreview = true;

		[Tooltip("预览缩略图宽度")]
		public int previewWidth = 240;

		private static bool _reflectionResolved;

		private static PropertyInfo _separateUIRTProperty;

		private static PropertyInfo _backgroundRTProperty;

		private static FrameProcessorDataProvider _dataProvider;

		private Canvas _canvas;

		private RawImage _colorImage;

		private RawImage _uiImage;

		private Text _infoText;

		private bool _sdkInitialized;

		private RenderTexture _colorPreviewRT;

		private RenderTexture _uiPreviewRT;

		private void OnEnable()
		{
			if (forceEnable)
			{
				Shader.EnableKeyword("VG_PLUGIN_ON");
				Shader.SetGlobalInt("_VG_PLUGIN_ON", 1);
				UnityEngine.Debug.Log("VivoDebug: VG_PLUGIN_ON forced ON");
			}
			_dataProvider = new FrameProcessorDataProvider();
			if (showPreview)
			{
				CreatePreviewUI();
			}
		}

		private void Start()
		{
			if (autoInitSDK && !_sdkInitialized)
			{
				_sdkInitialized = true;
				VivoGameSdkLauncher.ManualInit();
				UnityEngine.Debug.Log("VivoDebug: Launcher initialized and SeparateUIFeature enabled via ManualInit()");
			}
		}

		private void OnDisable()
		{
			Shader.DisableKeyword("VG_PLUGIN_ON");
			Shader.SetGlobalInt("_VG_PLUGIN_ON", 0);
			UnityEngine.Debug.Log("VivoDebug: VG_PLUGIN_ON forced OFF");
			DestroyPreviewUI();
		}

		private void Update()
		{
			if (forceEnable && !Shader.IsKeywordEnabled("VG_PLUGIN_ON"))
			{
				Shader.EnableKeyword("VG_PLUGIN_ON");
				Shader.SetGlobalInt("_VG_PLUGIN_ON", 1);
			}
			else if (!forceEnable && Shader.IsKeywordEnabled("VG_PLUGIN_ON"))
			{
				Shader.DisableKeyword("VG_PLUGIN_ON");
				Shader.SetGlobalInt("_VG_PLUGIN_ON", 0);
			}
			if (showPreview)
			{
				UpdatePreview();
			}
		}

		private static void ResolveReflection()
		{
			if (!_reflectionResolved)
			{
				_reflectionResolved = true;
				Type type = Type.GetType("VGame.Rendering.SeparateUIFeature, Game.RenderCore.Runtime");
				if (type != null)
				{
					_separateUIRTProperty = type.GetProperty("SeparateUIRT", BindingFlags.Static | BindingFlags.Public);
					_backgroundRTProperty = type.GetProperty("BackgroundRT", BindingFlags.Static | BindingFlags.Public);
				}
			}
		}

		private static RenderTexture GetRT(PropertyInfo prop)
		{
			if (prop == null)
			{
				return null;
			}
			return prop.GetValue(null) as RenderTexture;
		}

		private void CreatePreviewUI()
		{
			GameObject gameObject = new GameObject("VivoDebug_PreviewCanvas");
			gameObject.transform.SetParent(transform);
			_canvas = gameObject.AddComponent<Canvas>();
			_canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			_canvas.sortingOrder = 9999;
			gameObject.AddComponent<CanvasScaler>();
			int num = previewWidth * 9 / 16;
			int num2 = 5;
			int num3 = -10;
			_colorImage = CreateRawImage(gameObject.transform, "Color", previewWidth, num, 10, num3);
			num3 -= num + num2 + 15;
			_uiImage = CreateRawImage(gameObject.transform, "UI", previewWidth, num, 10, num3);
			num3 -= num + num2 + 15;
			GameObject gameObject2 = new GameObject("InfoText");
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			_infoText = gameObject2.AddComponent<Text>();
			_infoText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			_infoText.fontSize = 12;
			_infoText.color = Color.white;
			_infoText.alignment = TextAnchor.UpperLeft;
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 1f);
			component.anchorMax = new Vector2(0f, 1f);
			component.pivot = new Vector2(0f, 1f);
			component.anchoredPosition = new Vector2(10f, num3);
			component.sizeDelta = new Vector2(400f, 120f);
		}

		private RawImage CreateRawImage(Transform parent, string label, int w, int h, int posX, int posY)
		{
			GameObject gameObject = new GameObject("Preview_" + label);
			gameObject.transform.SetParent(parent, worldPositionStays: false);
			RawImage result = gameObject.AddComponent<RawImage>();
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 1f);
			component.anchorMax = new Vector2(0f, 1f);
			component.pivot = new Vector2(0f, 1f);
			component.anchoredPosition = new Vector2(posX, posY);
			component.sizeDelta = new Vector2(w, h);
			GameObject gameObject2 = new GameObject("Label");
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			Text text = gameObject2.AddComponent<Text>();
			text.text = label;
			text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			text.fontSize = 12;
			text.color = Color.yellow;
			text.alignment = TextAnchor.LowerLeft;
			RectTransform component2 = gameObject2.GetComponent<RectTransform>();
			component2.anchorMin = Vector2.zero;
			component2.anchorMax = new Vector2(1f, 0f);
			component2.pivot = new Vector2(0f, 0f);
			component2.anchoredPosition = Vector2.zero;
			component2.sizeDelta = new Vector2(0f, 16f);
			return result;
		}

		private static RenderTexture EnsureSRGBPreviewRT(ref RenderTexture previewRT, RenderTexture source)
		{
			if (source == null || !source.IsCreated())
			{
				if (previewRT != null)
				{
					previewRT.Release();
					UnityEngine.Object.Destroy(previewRT);
					previewRT = null;
				}
				return null;
			}
			if (previewRT == null || previewRT.width != source.width || previewRT.height != source.height)
			{
				if (previewRT != null)
				{
					previewRT.Release();
					UnityEngine.Object.Destroy(previewRT);
				}
				RenderTextureDescriptor descriptor = source.descriptor;
				descriptor.sRGB = true;
				previewRT = new RenderTexture(descriptor);
				previewRT.name = source.name + "_sRGBPreview";
				previewRT.Create();
			}
			Graphics.CopyTexture(source, previewRT);
			return previewRT;
		}

		private void UpdatePreview()
		{
			ResolveReflection();
			RenderTexture rT = GetRT(_backgroundRTProperty);
			RenderTexture rT2 = GetRT(_separateUIRTProperty);
			if (_colorImage != null)
			{
				_colorImage.texture = EnsureSRGBPreviewRT(ref _colorPreviewRT, rT);
			}
			if (_uiImage != null)
			{
				_uiImage.texture = EnsureSRGBPreviewRT(ref _uiPreviewRT, rT2);
			}
			if (_infoText != null)
			{
				long num = _dataProvider?.ColorTextureHandle ?? 0;
				long num2 = _dataProvider?.UITextureHandle ?? 0;
				RTHandle depth = VGMvdData.Depth;
				RTHandle mv = VGMvdData.Mv;
				_infoText.text = "Color: " + ((num != 0L) ? $"OK (0x{num:X})" : "MISSING") + "\nUI: " + ((num2 != 0L) ? $"OK (0x{num2:X})" : "MISSING") + "\nDepth: " + ((depth?.rt != null) ? "OK" : "MISSING") + "\nMV: " + ((mv?.rt != null) ? "OK" : "MISSING") + "\n" + $"TAA Jitter: L={VGMvdData.MetaLongJitter:F4} S={VGMvdData.MetaShortJitter:F4}";
			}
		}

		private void DestroyPreviewUI()
		{
			if (_canvas != null)
			{
				UnityEngine.Object.Destroy(_canvas.gameObject);
			}
			_canvas = null;
			_colorImage = null;
			_uiImage = null;
			_infoText = null;
			if (_colorPreviewRT != null)
			{
				_colorPreviewRT.Release();
				UnityEngine.Object.Destroy(_colorPreviewRT);
				_colorPreviewRT = null;
			}
			if (_uiPreviewRT != null)
			{
				_uiPreviewRT.Release();
				UnityEngine.Object.Destroy(_uiPreviewRT);
				_uiPreviewRT = null;
			}
		}
	}
}
