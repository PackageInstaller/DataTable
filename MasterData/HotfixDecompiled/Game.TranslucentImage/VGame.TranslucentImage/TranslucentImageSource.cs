namespace VGame.TranslucentImage
{
	[ExecuteAlways]
	[AddComponentMenu("Image Effects/Translucent Image Source")]
	[RequireComponent(typeof(Camera))]
	public class TranslucentImageSource : MonoBehaviour
	{
		[SerializeField]
		private BlurConfig blurConfig;

		[Range(0f, 3f)]
		[Tooltip("Reduce the size of the screen before processing. Increase will improve performance but create more artifact")]
		[SerializeField]
		private int downsample;

		[Tooltip("Choose which part of the screen to blur. Smaller region is faster")]
		[SerializeField]
		private Rect blurRegion = new Rect(0f, 0f, 1f, 1f);

		[Tooltip("是否只更新一次")]
		[SerializeField]
		private bool onlyUpdateOnce;

		[SerializeField]
		[Tooltip("How many time to blur per second. Reduce to increase performance and save battery for slow moving background")]
		private float maxUpdateRate = float.PositiveInfinity;

		[Range(0f, 1f)]
		[SerializeField]
		[Tooltip("Expand the blurred area to avoid gap around moving UIs when using a low Max Update Rate.\nUse higher value for lower Max Update Rate or faster UI movement. Use 0 for infinite Update Rate or static UIs.\nFor the best culling effectiveness, set this at runtime while UIs are moving, and reset to 0 while they're static.\nUnit: fraction of the screen's shorter side")]
		private float cullPadding;

		[SerializeField]
		[Tooltip("Preview the effect fullscreen. Not recommended for runtime use")]
		private bool preview;

		[SerializeField]
		[Tooltip("Fill the background where the frame buffer alpha is 0. Useful for VR Underlay and Passthrough, where these areas would otherwise be black")]
		private BackgroundFill backgroundFill = new BackgroundFill();

		[SerializeField]
		[Tooltip("Always blur the entire blur region to reduce cpu usage")]
		private bool skipCulling;

		private int lastDownsample;

		private Rect lastBlurRegion = new Rect(0f, 0f, 1f, 1f);

		private Rect lastCamPixelRect = new Rect(0f, 0f, 1f, 1f);

		private Vector2Int lastCamPixelSize = Vector2Int.zero;

		private float lastUpdate;

		private IBlurAlgorithm blurAlgorithm;

		private Camera camera;

		private Material previewMaterial;

		private RenderTexture blurredScreen;

		private CommandBuffer cmd;

		private bool isForOverlayCanvas;

		private bool needRegisterCanvasPreRenderCallback;

		public Dictionary<int, TranslucentImage> imageDict = new Dictionary<int, TranslucentImage>();

		private bool hasInitialized;

		private readonly List<IActiveRegionProvider> activeRegionProviders = new List<IActiveRegionProvider>();

		private VPMatrixCache vpMatrixCache;

		private NativeList<ActiveRegion> activeRegions;

		private NativeArray<Rect> activeRegionJobResult;

		private JobHandle findBoundsJobHandle;

		private static readonly Rect FULLSCREEN_REGION = new Rect(0f, 0f, 1f, 1f);

		private static ProfilerMarker profilerMarkerCull = new ProfilerMarker("TranslucentImageSource.Culling");

		private TextureDimension lastEyeTexDim;

		private bool isWasUpdate;

		private bool should;

		public BlurConfig BlurConfig
		{
			get
			{
				return blurConfig;
			}
			set
			{
				blurConfig = value;
				InitializeBlurAlgorithm();
			}
		}

		public int Downsample
		{
			get
			{
				return downsample;
			}
			set
			{
				downsample = Mathf.Max(0, value);
			}
		}

		public Rect BlurRegion
		{
			get
			{
				return blurRegion;
			}
			set
			{
				Vector2 vector = new Vector2(1f / (float)Cam.pixelWidth, 1f / (float)Cam.pixelHeight);
				blurRegion = value;
				blurRegion.xMin = Mathf.Clamp(blurRegion.x, 0f, 1f - vector.x);
				blurRegion.yMin = Mathf.Clamp(blurRegion.y, 0f, 1f - vector.y);
				blurRegion.width = Mathf.Clamp(blurRegion.width, vector.x, 1f - blurRegion.x);
				blurRegion.height = Mathf.Clamp(blurRegion.height, vector.y, 1f - blurRegion.y);
				OnBlurRegionChanged();
			}
		}

		public Rect ActiveRegion { get; private set; }

		public float MaxUpdateRate
		{
			get
			{
				return maxUpdateRate;
			}
			set
			{
				maxUpdateRate = Mathf.Max(0f, value);
			}
		}

		public bool OnlyUpdateOnce
		{
			get
			{
				return onlyUpdateOnce;
			}
			set
			{
				onlyUpdateOnce = value;
			}
		}

		public float CullPadding
		{
			get
			{
				return cullPadding;
			}
			set
			{
				cullPadding = Mathf.Max(0f, value);
			}
		}

		public BackgroundFill BackgroundFill
		{
			get
			{
				return backgroundFill;
			}
			set
			{
				backgroundFill = value;
			}
		}

		public bool Preview
		{
			get
			{
				return preview;
			}
			set
			{
				preview = value;
			}
		}

		public bool SkipCulling
		{
			get
			{
				return skipCulling;
			}
			set
			{
				skipCulling = value;
			}
		}

		public RenderTexture BlurredScreen
		{
			get
			{
				return blurredScreen;
			}
			set
			{
				blurredScreen = value;
			}
		}

		public Rect CamRectOverride { get; set; } = Rect.zero;

		public Rect BlurRegionNormalizedScreenSpace
		{
			get
			{
				return ViewportToScreen01Space(BlurRegion);
			}
			set
			{
				BlurRegion = Screen01ToViewportSpace(value);
			}
		}

		internal Camera Cam
		{
			get
			{
				if (!camera)
				{
					return camera = GetComponent<Camera>();
				}
				return camera;
			}
		}

		private float MinUpdateCycle
		{
			get
			{
				if (!(MaxUpdateRate > 0f))
				{
					return float.PositiveInfinity;
				}
				return 1f / MaxUpdateRate;
			}
		}

		private bool ShouldCull => !SkipCulling;

		public event Action onRenderOneFrameDone;

		public event Action blurredScreenChanged;

		public event Action blurRegionChanged;

		public void OnRenderOneFrameDone()
		{
			onRenderOneFrameDone?.Invoke();
		}

		public void OnBlurRegionChanged()
		{
			blurRegionChanged?.Invoke();
		}

		public void RegisterActiveRegionProvider(IActiveRegionProvider provider)
		{
			activeRegionProviders.Add(provider);
		}

		public void UnRegisterActiveRegionProvider(IActiveRegionProvider provider)
		{
			activeRegionProviders.Remove(provider);
		}

		private void OnEnable()
		{
			if (Application.isPlaying)
			{
				Init();
			}
			vpMatrixCache = new VPMatrixCache();
			activeRegions = new NativeList<ActiveRegion>(4, Allocator.Persistent);
			activeRegionJobResult = new NativeArray<Rect>(1, Allocator.Persistent);
			needRegisterCanvasPreRenderCallback = true;
			isWasUpdate = false;
		}

		private void OnDisable()
		{
			needRegisterCanvasPreRenderCallback = false;
			isWasUpdate = false;
			Canvas.willRenderCanvases -= OnWillRenderCanvases;
			CompleteCull();
			vpMatrixCache.Dispose();
			activeRegions.Dispose();
			activeRegionJobResult.Dispose();
		}

		protected virtual void Start()
		{
			Init();
		}

		private void Update()
		{
			if (needRegisterCanvasPreRenderCallback)
			{
				Canvas.willRenderCanvases += OnWillRenderCanvases;
				needRegisterCanvasPreRenderCallback = false;
			}
		}

		private void OnDestroy()
		{
			if ((bool)BlurredScreen)
			{
				BlurredScreen.Release();
			}
		}

		public bool CheckNeedExecuteRender()
		{
			return imageDict.Count > 0;
		}

		public void AddImage(TranslucentImage image)
		{
			if (!imageDict.ContainsKey(image.GetInstanceID()))
			{
				imageDict.Add(image.GetInstanceID(), image);
			}
			if (!hasInitialized && imageDict.Count > 0)
			{
				Init();
			}
		}

		public void RemoveImage(TranslucentImage image)
		{
			if (imageDict.ContainsKey(image.GetInstanceID()))
			{
				imageDict.Remove(image.GetInstanceID());
			}
			_ = imageDict.Count;
			_ = 0;
		}

		private void Init()
		{
			if (CheckNeedExecuteRender())
			{
				if (previewMaterial == null)
				{
					previewMaterial = new Material(Shader.Find("Hidden/FillCrop"));
				}
				InitializeBlurAlgorithm();
				ReallocateBlurTexIfNeeded(Cam.pixelRect);
				lastDownsample = Downsample;
			}
		}

		private void InitializeBlurAlgorithm()
		{
			if (blurAlgorithm == null)
			{
				if (blurConfig is ScalableBlurConfig)
				{
					blurAlgorithm = new ScalableBlur();
				}
				else
				{
					blurAlgorithm = new ScalableBlur();
				}
			}
		}

		private void OnWillRenderCanvases()
		{
			StartCull();
		}

		private void StartCull()
		{
			if (!CheckNeedExecuteRender())
			{
				return;
			}
			findBoundsJobHandle.Complete();
			vpMatrixCache.Clear();
			activeRegions.Clear();
			bool flag = false;
			for (int i = 0; i < activeRegionProviders.Count; i++)
			{
				if (activeRegionProviders[i].HaveActiveRegion())
				{
					flag = true;
					if (!ShouldCull)
					{
						break;
					}
					activeRegionProviders[i].GetActiveRegion(vpMatrixCache, out var activeRegion);
					activeRegions.Add(in activeRegion);
				}
			}
			if (flag)
			{
				if (ShouldCull)
				{
					findBoundsJobHandle = IJobExtensions.Schedule(new ActiveRegionMergeJob
					{
						vpMatrices = vpMatrixCache.VpMatrices,
						activeRegions = activeRegions,
						screenSize = new Vector2(Screen.width, Screen.height),
						viewport = GetActiveCameraRect(),
						merged = activeRegionJobResult
					});
				}
				else
				{
					ActiveRegion = FULLSCREEN_REGION;
				}
			}
			else
			{
				ActiveRegion = Rect.zero;
			}
		}

		public bool CompleteCull()
		{
			if (!ShouldCull)
			{
				return true;
			}
			findBoundsJobHandle.Complete();
			ActiveRegion = activeRegionJobResult[0];
			if (MaxUpdateRate < float.PositiveInfinity)
			{
				Vector2 padding = new Vector2(CullPadding, CullPadding);
				float num = (float)Screen.width / (float)Screen.height;
				if (num > 1f)
				{
					padding.x /= num;
				}
				else
				{
					padding.y *= num;
				}
				ActiveRegion = RectUtils.Expand(ActiveRegion, padding);
			}
			if (ActiveRegion.width > 0f)
			{
				return ActiveRegion.height > 0f;
			}
			return false;
		}

		private void CreateNewBlurredScreen(Vector2Int camPixelSize)
		{
			if ((bool)BlurredScreen)
			{
				BlurredScreen.Release();
			}
			BlurredScreen = new RenderTexture(Mathf.RoundToInt((float)camPixelSize.x * BlurRegion.width) >> Downsample, Mathf.RoundToInt((float)camPixelSize.y * BlurRegion.height) >> Downsample, 0);
			BlurredScreen.antiAliasing = 1;
			BlurredScreen.useMipMap = false;
			BlurredScreen.name = gameObject.name + " Translucent Image Source";
			BlurredScreen.filterMode = FilterMode.Bilinear;
			BlurredScreen.Create();
			blurredScreenChanged?.Invoke();
		}

		public void ReallocateBlurTexIfNeeded(Rect camPixelRect)
		{
			if (camPixelRect != lastCamPixelRect)
			{
				blurRegionChanged?.Invoke();
				lastCamPixelRect = camPixelRect;
			}
			Vector2Int vector2Int = Vector2Int.RoundToInt(camPixelRect.size);
			vector2Int.x = (int)((float)Screen.width * RenderingUtils.GetRenderScale());
			vector2Int.y = (int)((float)Screen.height * RenderingUtils.GetRenderScale());
			if (BlurredScreen == null || !BlurredScreen.IsCreated() || Downsample != lastDownsample || !RectUtils.ApproximateEqual01(BlurRegion, lastBlurRegion) || vector2Int != lastCamPixelSize)
			{
				CreateNewBlurredScreen(vector2Int);
				lastDownsample = Downsample;
				lastBlurRegion = BlurRegion;
				lastCamPixelSize = vector2Int;
			}
			lastUpdate = GetTrueCurrentTime();
		}

		public bool ShouldUpdateBlur()
		{
			if (!enabled)
			{
				return false;
			}
			if (Preview)
			{
				return true;
			}
			if (OnlyUpdateOnce)
			{
				if (!isWasUpdate)
				{
					isWasUpdate = true;
					should = true;
				}
				else
				{
					should = false;
				}
			}
			else
			{
				float trueCurrentTime = GetTrueCurrentTime();
				should = trueCurrentTime - lastUpdate >= MinUpdateCycle;
			}
			return should;
		}

		private static float GetTrueCurrentTime()
		{
			return Time.unscaledTime;
		}

		private Rect GetActiveCameraRect()
		{
			Rect result = ((CamRectOverride.width == 0f) ? Cam.rect : CamRectOverride);
			result.min = Vector2.Max(Vector2.zero, result.min);
			result.max = Vector2.Min(Vector2.one, result.max);
			return result;
		}

		private Rect ViewportToScreen01Space(Rect rect)
		{
			Rect activeCameraRect = GetActiveCameraRect();
			return new Rect(activeCameraRect.position + rect.position * activeCameraRect.size, rect.size * activeCameraRect.size);
		}

		private Rect Screen01ToViewportSpace(Rect rect)
		{
			Rect activeCameraRect = GetActiveCameraRect();
			return new Rect((rect.position - activeCameraRect.position) / activeCameraRect.size, rect.size / activeCameraRect.size);
		}
	}
}
