[ExecuteAlways]
public class ScannerController : MonoBehaviour
{
	public bool enable;

	public Vector3 centerPos = Vector3.zero;

	[ColorUsage(true, true)]
	public Color lineColor = Color.blue;

	public float width = -2146324607;

	public float bias = -649406715;

	public Texture2D maskTex;

	public Vector2 maskTilling;

	[ColorUsage(true, true)]
	private Color lineColorCache = Color.blue;

	private float widthCache = -2146324607;

	private float biasCache = -649406715;

	private Texture2D maskTexCache;

	private Vector2 maskTillingCache;

	private Vector3 centerPosCache = Vector3.zero;

	private bool _cacheEnable;

	[HideInInspector]
	public Scanner scanner;

	private void OnEnable()
	{
		int num = 1;
		FieldInfo field = default;
		ScriptableRendererData[] array = default;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
		ScriptableRendererFeature current = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				field = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", (BindingFlags)36);
				if (field != null)
				{
					num = 2;
					continue;
				}
				break;
			case 3:
				if (array.Length != 0)
				{
					num = 4;
					continue;
				}
				break;
			default:
				universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
				if ((UnityEngine.Object)(universalRenderPipelineAsset) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				break;
			case 2:
				array = field.GetValue(universalRenderPipelineAsset) as ScriptableRendererData[];
				if (array != null)
				{
					num = 3;
					continue;
				}
				break;
			case 4:
			{
				List<ScriptableRendererFeature>.Enumerator enumerator = ((ScriptableRendererData)(array[0])).rendererFeatures.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0124:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								scanner = current as Scanner;
								goto end_IL_00ec;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_00ec;
							}
							current = enumerator.Current;
							if (current is Scanner)
							{
								num = 1;
								continue;
							}
							goto IL_0124;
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
		((ScannerController)(this)).InitParameters();
	}

	private void OnDisable()
	{
		scanner.enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
	}

	private void OnDestroy()
	{
		scanner.enable = (byte)(0) != 0;
	}

	[ContextMenu("初始化参数")]
	public void InitParameters()
	{
		scanner.maskTex = maskTex;
		scanner.maskTilling = maskTilling;
		scanner.bias = bias;
		scanner.width = width;
		scanner.centerPos = centerPos;
		scanner.lineColor = lineColor;
		scanner.enable = enable;
	}

	private unsafe void Update()
	{
				goto __obf_state_39_default;
		__obf_state_39_5:
			if (RenderUtility.IsDirty((bias), ref biasCache))
			{
				goto __obf_state_39_12;
			}
			goto IL_00e0;
		__obf_state_39_12:
			scanner.bias = bias;
			goto IL_00e0;
		__obf_state_39_6:
			if (RenderUtility.IsDirty((maskTilling), ref maskTillingCache))
			{
				goto __obf_state_39_11;
			}
			goto IL_00eb;
		__obf_state_39_2:
			scanner.enable = enable;
			goto IL_01c8;
		__obf_state_39_14:
			if (RenderUtility.IsDirty((width), ref widthCache))
			{
				goto __obf_state_39_4;
			}
			goto IL_017f;
		__obf_state_39_7:
			scanner.lineColor = lineColor;
			goto IL_012a;
		__obf_state_39_4:
			scanner.width = width;
			goto IL_017f;
		__obf_state_39_11:
			scanner.maskTilling = maskTilling;
			goto IL_00eb;
		__obf_state_39_8:
			if (!(UnityEngine.Object)(scanner.maskTex) == (UnityEngine.Object)(null))
			{
				goto __obf_state_39_9;
			}
			goto IL_0153;
		__obf_state_39_10:
			scanner.maskTex = maskTex;
			goto IL_00a2;
		__obf_state_39_0:
			if (RenderUtility.IsDirty((centerPos), ref centerPosCache))
			{
				goto __obf_state_39_1;
			}
			return;
		__obf_state_39_default:
			if (RenderUtility.IsDirty(((enable ? ((byte)1) : ((byte)0))) != 0, ref _cacheEnable))
			{
				goto __obf_state_39_2;
			}
			goto IL_01c8;
		__obf_state_39_13:
			if (RenderUtility.IsDirty((lineColor), ref lineColorCache))
			{
				goto __obf_state_39_7;
			}
			goto IL_012a;
		__obf_state_39_9:
			if (!(UnityEngine.Object)(scanner.maskTex) != (UnityEngine.Object)(maskTex))
			{
				goto IL_00a2;
			}
			goto IL_0153;
		__obf_state_39_1:
			{
				scanner.centerPos = centerPos;
				return;
			}
		IL_00e0:
			goto __obf_state_39_8;
		IL_00eb:
			goto __obf_state_39_0;
		IL_00a2:
			goto __obf_state_39_6;
		IL_0153:
			goto __obf_state_39_10;
		IL_012a:
			goto __obf_state_39_14;
		IL_017f:
			goto __obf_state_39_5;
		IL_01c8:
			goto __obf_state_39_13;


	}
}
