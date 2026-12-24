[ExecuteInEditMode]
public class ScanLineController : MonoBehaviour
{
	public bool enable;

	[ColorUsage(true, true)]
	public Color tint = Color.blue;

	public float scanLineControl = -2031466497;

	public float scanLineLength = -1170281751;

	public float scannedBrightness = -1530698754;

	public ScanLineFeature.ScanLineType scanLineType;

	public Texture2D scanLineShapeTex;

	public Texture2D sphereMask;

	public Vector2 scanLineShapePanner;

	public float sphereTilling = -599366940;

	public float sphereMaskLength = -705878598;

	public float maskTillingX = 1908845755;

	public float maskTillingY = 1908845755;

	[Space(10f)]
	[Header("台阶")]
	public Material sphereScreenMaterial;

	[ColorUsage(true, true)]
	public Color stairsTint = Color.white;

	private bool _cacheEnable;

	[ColorUsage(true, true)]
	private Color _cacheTint;

	private Color _cacheStairsTint;

	private float _cacheScanLineControl;

	private float _cacheScanLineLength;

	private float _cacheScannedBrightness;

	private float _cacheSphereTilling;

	private float _cacheSphereMaskLength;

	private float _cacheMaskTillingX;

	private float _cacheMaskTillingY;

	private ScanLineFeature.ScanLineType _cacheScanLineType;

	private Texture2D _cacheScanLineShapeTex;

	private Texture2D _cacheSphereMask;

	private Vector2 _cacheScanLineShapePanner;

	[HideInInspector]
	public ScanLineFeature scanLineFeature;

	private void OnEnable()
	{
		int num = 3;
		FieldInfo field = default;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
		ScriptableRendererData[] array = default;
		ScriptableRendererFeature current = default;
		while (true)
		{
			switch (num)
			{
			case 4:
				field = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", (BindingFlags)36);
				if (field != null)
				{
					num = 1;
					continue;
				}
				break;
			default:
				universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
				if ((UnityEngine.Object)(universalRenderPipelineAsset) != (UnityEngine.Object)(null))
				{
					num = 4;
					continue;
				}
				break;
			case 0:
				if (array.Length != 0)
				{
					num = 2;
					continue;
				}
				break;
			case 1:
				array = field.GetValue(universalRenderPipelineAsset) as ScriptableRendererData[];
				if (array != null)
				{
					num = 0;
					continue;
				}
				break;
			case 2:
			{
				List<ScriptableRendererFeature>.Enumerator enumerator = ((ScriptableRendererData)(array[ExprUtility.Multiply((-1691519837), (0))])).rendererFeatures.GetEnumerator();
				try
				{
					while (true)
					{
						IL_011b:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_00ec;
								}
								num = 2;
								continue;
							case 0:
								scanLineFeature = current as ScanLineFeature;
								goto end_IL_00ec;
							}
							current = enumerator.Current;
							if (current is ScanLineFeature)
							{
								num = 0;
								continue;
							}
							goto IL_011b;
							continue;
							end_IL_00ec:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				break;
			}
			}
			break;
		}
		switch (0)
		{
		}
		((ScanLineController)(this)).InitParameters();
	}

	private void OnDisable()
	{
		scanLineFeature._Setting.enable = (byte)(0) != 0;
	}

	private void OnDestroy()
	{
		scanLineFeature._Setting.enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
	}

	[ContextMenu("初始化参数")]
	public void InitParameters()
	{
		enable = scanLineFeature._Setting.enable;
		tint = scanLineFeature._Setting.tint;
		scanLineControl = scanLineFeature._Setting.scanLineControl;
		scanLineLength = scanLineFeature._Setting.scanLineLength;
		scannedBrightness = scanLineFeature._Setting.scannedBrightness;
		scanLineShapePanner = scanLineFeature._Setting.scanLineShapePanner;
		sphereTilling = scanLineFeature._Setting.sphereTilling;
		sphereMaskLength = scanLineFeature._Setting.sphereMaskLength;
		maskTillingX = scanLineFeature._Setting.maskTillingX;
		maskTillingY = scanLineFeature._Setting.maskTillingY;
		scanLineFeature._Setting.scanLineType = scanLineType;
		scanLineFeature._Setting.sphereMask = sphereMask;
		scanLineFeature._Setting.scanLineShapeTex = scanLineShapeTex;
	}

	private unsafe void Update()
	{
				goto __obf_state_35_default;
		__obf_state_35_4:
			if (RenderUtility.IsDirty((scannedBrightness), ref _cacheScannedBrightness))
			{
				goto __obf_state_35_12;
			}
			goto IL_0396;
		__obf_state_35_7:
			scanLineFeature._Setting.scanLineType = scanLineType;
			goto IL_035a;
		__obf_state_35_25:
			scanLineFeature._Setting.sphereMask = sphereMask;
			goto IL_056c;
		__obf_state_35_30:
			scanLineFeature._Setting.tint = tint;
			goto IL_0195;
		__obf_state_35_5:
			if ((UnityEngine.Object)(scanLineFeature._Setting.sphereMask) != (UnityEngine.Object)(sphereMask))
			{
				goto IL_00e9;
			}
			goto IL_056c;
		__obf_state_35_13:
			scanLineFeature._Setting.enable = enable;
			goto IL_0296;
		__obf_state_35_29:
			if (RenderUtility.IsDirty((sphereMaskLength), ref _cacheSphereMaskLength))
			{
				goto __obf_state_35_15;
			}
			goto IL_008d;
		__obf_state_35_11:
			if (RenderUtility.IsDirty((sphereTilling), ref _cacheSphereTilling))
			{
				goto __obf_state_35_6;
			}
			goto IL_03d4;
		__obf_state_35_19:
			scanLineFeature._Setting.scanLineLength = scanLineLength;
			goto IL_00a3;
		__obf_state_35_16:
			if (RenderUtility.IsDirty((maskTillingX), ref _cacheMaskTillingX))
			{
				goto __obf_state_35_2;
			}
			goto IL_0302;
		__obf_state_35_default:
			if (RenderUtility.IsDirty(((enable ? ((byte)1) : ((byte)0))) != 0, ref _cacheEnable))
			{
				goto __obf_state_35_13;
			}
			goto IL_0296;
		__obf_state_35_1:
			if (RenderUtility.IsDirty((maskTillingY), ref _cacheMaskTillingY))
			{
				goto __obf_state_35_22;
			}
			goto IL_022e;
		__obf_state_35_22:
			scanLineFeature._Setting.maskTillingY = maskTillingY;
			goto IL_022e;
		__obf_state_35_26:
			if (!(UnityEngine.Object)(scanLineFeature._Setting.scanLineShapeTex) == (UnityEngine.Object)(null))
			{
				goto __obf_state_35_0;
			}
			goto IL_04db;
		__obf_state_35_23:
			scanLineFeature._Setting.scanLineControl = scanLineControl;
			goto IL_03c9;
		__obf_state_35_0:
			if (!(UnityEngine.Object)(scanLineFeature._Setting.scanLineShapeTex) != (UnityEngine.Object)(scanLineShapeTex))
			{
				goto IL_02d1;
			}
			goto IL_04db;
		__obf_state_35_15:
			scanLineFeature._Setting.sphereMaskLength = sphereMaskLength;
			goto IL_008d;
		__obf_state_35_21:
			if ((UnityEngine.Object)(sphereScreenMaterial) != (UnityEngine.Object)(null))
			{
				goto __obf_state_35_28;
			}
			return;
		__obf_state_35_3:
			if (RenderUtility.IsDirty((scanLineShapePanner), ref _cacheScanLineShapePanner))
			{
				goto __obf_state_35_18;
			}
			goto IL_034f;
		__obf_state_35_8:
			if (RenderUtility.IsDirty((scanLineLength), ref _cacheScanLineLength))
			{
				goto __obf_state_35_19;
			}
			goto IL_00a3;
		__obf_state_35_18:
			scanLineFeature._Setting.scanLineShapePanner = scanLineShapePanner;
			goto IL_034f;
		__obf_state_35_27:
			if (scanLineFeature._Setting.scanLineType != scanLineType)
			{
				goto __obf_state_35_7;
			}
			goto IL_035a;
		__obf_state_35_20:
			scanLineFeature._Setting.scanLineShapeTex = scanLineShapeTex;
			goto IL_02d1;
		__obf_state_35_17:
			if (RenderUtility.IsDirty((stairsTint), ref _cacheStairsTint))
			{
				goto __obf_state_35_21;
			}
			return;
		__obf_state_35_28:
			((Material)(sphereScreenMaterial)).SetColor((string)("_StairsOutlineColor"), (stairsTint));
			return;
		__obf_state_35_2:
			scanLineFeature._Setting.maskTillingX = maskTillingX;
			goto IL_0302;
		__obf_state_35_24:
			if (RenderUtility.IsDirty((scanLineControl), ref _cacheScanLineControl))
			{
				goto __obf_state_35_23;
			}
			goto IL_03c9;
		__obf_state_35_6:
			scanLineFeature._Setting.sphereTilling = sphereTilling;
			goto IL_03d4;
		__obf_state_35_12:
			scanLineFeature._Setting.scannedBrightness = scannedBrightness;
			goto IL_0396;
		__obf_state_35_9:
			if (RenderUtility.IsDirty((tint), ref _cacheTint))
			{
				goto __obf_state_35_30;
			}
			goto IL_0195;
		__obf_state_35_14:
			{
				if (!(UnityEngine.Object)(scanLineFeature._Setting.sphereMask) == (UnityEngine.Object)(null))
				{
					goto __obf_state_35_5;
				}
				goto IL_00e9;
			}
		IL_0396:
			goto __obf_state_35_27;
		IL_008d:
			goto __obf_state_35_16;
		IL_0296:
			goto __obf_state_35_9;
		IL_00e9:
			goto __obf_state_35_25;
		IL_034f:
			goto __obf_state_35_11;
		IL_0195:
			goto __obf_state_35_24;
		IL_02d1:
			goto __obf_state_35_14;
		IL_03c9:
			goto __obf_state_35_8;
		IL_04db:
			goto __obf_state_35_20;
		IL_056c:
			goto __obf_state_35_3;
		IL_022e:
			goto __obf_state_35_17;
		IL_035a:
			goto __obf_state_35_26;
		IL_0302:
			goto __obf_state_35_1;
		IL_00a3:
			goto __obf_state_35_4;
		IL_03d4:
			goto __obf_state_35_29;


	}
}
