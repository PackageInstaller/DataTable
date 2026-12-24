namespace VGame.Mono.Graphics
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Image))]
	public sealed class MultiMaskUI : MonoBehaviour
	{
		[Serializable]
		public struct MaskData(Vector2 center, Vector2 size, float cornerRadius = 0f, bool enableOutline = false)
		{
			[Tooltip("Image normalized center. Bottom-left is (0, 0).")]
			public Vector2 center = center;

			[Tooltip("Full size in the image's shorter-side unit. Equal X/Y is a square.")]
			public Vector2 size = size;

			[Range(0f, 1f)]
			[Tooltip("0 is a sharp rect. 1 is fully rounded. A square becomes a circle.")]
			public float cornerRadius = cornerRadius;

			[Tooltip("开启后，该遮罩在原始区域外依次绘制描边和外轮廓。描边/外轮廓效果参数(宽度/辉光/间隔)为全组件共用，见组件上的共享字段。")]
			public bool enableOutline = enableOutline;
		}

		public const int MaxMaskCount = 8;

		private const string ShaderName = "VGame/UI/MultiMaskUI";

		private const string RuntimeMaterialName = "MultiMaskUI Instance";

		private const float Epsilon = 1E-05f;

		[SerializeField]
		[Tooltip("模板材质。有则实例化该材质；为空则用 Shader.Find 创建。")]
		private Material sourceMaterial;

		[SerializeField]
		[Range(0f, 8f)]
		private int maskCount;

		[SerializeField]
		[Range(0f, 1f)]
		private float maskSoftness = -1054290880;

		[SerializeField]
		private MaskData[] masks = new MaskData[8];

		[SerializeField]
		[ColorUsage(true, true)]
		private Color insideColor = Color.white;

		[SerializeField]
		[ColorUsage(true, true)]
		private Color strokeColor = Color.black;

		[SerializeField]
		[Min(0f)]
		[Tooltip("描边宽度，按 Image 短边计量，位于内部区域外侧。全部挖孔共用。")]
		private float strokeWidth = 365246041;

		[SerializeField]
		[Min(0f)]
		[Tooltip("外轮廓宽度，按 Image 短边计量，位于描边外侧。全部挖孔共用。")]
		private float outerSize = 1514203143;

		[SerializeField]
		[Min(0f)]
		[Tooltip("描边辉光宽度，按 Image 短边计量。0 为没有辉光。全部挖孔共用。")]
		private float strokeGlow;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("辉光强度。0 没有辉光，1 与描边同强度。全部挖孔共用。")]
		private float strokeGlowIntensity = 1908845755;

		[SerializeField]
		[ColorUsage(true, true)]
		private Color outerColor = new Color(1908845755, -2076121464, 1657413863, 1908845755);

		[SerializeField]
		[Range(1f, 16f)]
		[Tooltip("外轮廓从外到内拆成的份数。")]
		private int outerSliceCount = ExprUtility.Add((2018297415), (-2018297411));

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("最外层那一份的透明度。0 为不透明，1 为完全透明，用来透出下面的外部颜色。")]
		private float outerSliceAlpha = 1674237483;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("向内每一份减少的透明度。4 份、最外层 0.9、间隔 0.1 时，从外到内是 0.9、0.8、0.7、0.6，越往里越不透明。")]
		private float outerSliceStep = 1657413863;

		[SerializeField]
		[Min(0f)]
		[Tooltip("外轮廓透明度从外向内流动的速度，单位是每秒流过整圈的次数。0 为静止。")]
		private float outerFlowSpeed;

		[SerializeField]
		[Min(0f)]
		[Tooltip("间隔宽度，按 Image 短边计量。外轮廓各层之间，以及外轮廓和描边之间共用。全部挖孔共用。")]
		private float outerGapWidth;

		[SerializeField]
		[ColorUsage(true, true)]
		[Tooltip("外轮廓层间间隔和描边外侧间隔共用的填充颜色。")]
		private Color outerGapColor = Color.black;

		[SerializeField]
		[ColorUsage(true, true)]
		private Color outsideColor = Color.white;

		private static readonly int MaskCountId = Shader.PropertyToID((string)("_MaskCount"));

		private static readonly int MaskParamsId = Shader.PropertyToID((string)("_MaskParams"));

		private static readonly int MaskRadiiId = Shader.PropertyToID((string)("_MaskRadii"));

		private static readonly int MaskFeatherId = Shader.PropertyToID((string)("_MaskFeather"));

		private static readonly int InsideColorId = Shader.PropertyToID((string)("_InsideColor"));

		private static readonly int StrokeColorId = Shader.PropertyToID((string)("_StrokeColor"));

		private static readonly int OuterColorId = Shader.PropertyToID((string)("_OuterColor"));

		private static readonly int OutsideColorId = Shader.PropertyToID((string)("_OutsideColor"));

		private static readonly int ImageRectId = Shader.PropertyToID((string)("_ImageRect"));

		private static readonly int OutlineEffectId = Shader.PropertyToID((string)("_OutlineEffect"));

		private static readonly int MaskGlowId = Shader.PropertyToID((string)("_MaskGlow"));

		private static readonly int FlowTimeId = Shader.PropertyToID((string)("_MultiMaskUITime"));

		private static readonly int OuterGapColorId = Shader.PropertyToID((string)("_OuterGapColor"));

		private static Shader cachedShader;

		private static bool shaderFindFailed;

		private Image image;

		private RectTransform rectTransform;

		private Material originalMaterial;

		private Material runtimeMaterial;

		private Material runtimeTemplate;

		private readonly Vector4[] packedMasks = new Vector4[8];

		private readonly Vector4[] packedRadii = new Vector4[8];

		private readonly Vector4[] packedGlows = new Vector4[8];

		private Vector4 packedLayout;

		private Vector4 packedFeather;

		private Color packedInside;

		private Color packedStroke;

		private Color packedOuter;

		private Color packedOutside;

		private Vector4 packedOutline;

		private Color packedGapColor;

		private int packedCount = -1;

		private bool originalMaterialCaptured;

		private bool propertiesInitialized;

		private bool hasLoggedInvalidShader;

		private bool hasLoggedInvalidSource;

		public int MaskCount => maskCount;

		public Material SourceMaterial
		{
			get
			{
				return sourceMaterial;
			}
			set
			{
								goto __obf_state_265_default;
				__obf_state_265_default:
					if ((UnityEngine.Object)(sourceMaterial) == (UnityEngine.Object)(value))
					{
						return;
					}
					goto __obf_state_265_2;
				__obf_state_265_1:
					((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
					return;
				__obf_state_265_2:
					sourceMaterial = value;
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						goto __obf_state_265_1;
					}
					return;


			}
		}

		private void OnEnable()
		{
			shaderFindFailed = (byte)(0) != 0;
			((MultiMaskUI)(this)).Bind();
			((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
		}

		private void OnValidate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((MultiMaskUI)(this)).ClampSerialized();
					shaderFindFailed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						break;
					}
					return;
				case 0:
					((MultiMaskUI)(this)).Bind();
					((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void OnDidApplyAnimationProperties()
		{
			((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
		}

		private void OnRectTransformDimensionsChange()
		{
			((MultiMaskUI)(this)).Apply((((byte)(0))) != 0);
		}

		private void Update()
		{
						goto __obf_state_266_default;
			__obf_state_266_1:
				if ((UnityEngine.Object)(runtimeMaterial) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_266_0;
			__obf_state_266_default:
				if (outerFlowSpeed <= 1913848805)
				{
					return;
				}
				goto __obf_state_266_1;
			__obf_state_266_0:
				Shader.SetGlobalFloat((FlowTimeId), (Time.realtimeSinceStartup));
				return;


		}

		private void OnTransformParentChanged()
		{
			((MultiMaskUI)(this)).Apply((((byte)(0))) != 0);
		}

		private void OnDisable()
		{
			((MultiMaskUI)(this)).ReleaseMaterial();
		}

		private void OnDestroy()
		{
			((MultiMaskUI)(this)).ReleaseMaterial();
		}

		public MaskData GetMask(int index)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return default;
				case 1:
					return masks[index];
				}
				((MultiMaskUI)(this)).EnsureArray();
				num = (((uint)index < (uint)8) ? 1 : 0);
			}
		}

		public void SetMask(int index, MaskData mask)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((uint)index >= (uint)8)
					{
						return;
					}
					break;
				case 0:
					((MultiMaskUI)(this)).EnsureArray();
					masks[index] = MultiMaskUI.ClampMask((mask));
					maskCount = Mathf.Max((maskCount), (index + (1)));
					((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void SetMasks(IReadOnlyList<MaskData> values)
		{
			int num = 0;
			MultiMaskUI multiMaskUI3 = default;
			int num2 = default;
			MultiMaskUI multiMaskUI = default;
			int num3 = default;
			while (true)
			{
				MultiMaskUI multiMaskUI2;
				int num4;
				switch (num)
				{
				case 2:
					multiMaskUI2 = multiMaskUI3;
					num4 = 0;
					goto IL_0120;
				case 4:
					masks[num2] = MultiMaskUI.ClampMask((values[num2]));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				case 3:
					multiMaskUI2 = multiMaskUI3;
					num4 = Mathf.Min((values.Count), (8));
					goto IL_0120;
				case 1:
					multiMaskUI.maskCount = num3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002a;
				case 5:
					num = ((num2 >= maskCount) ? 6 : 4);
					continue;
				case 6:
					{
						((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
						return;
					}
					IL_002a:
					num = 5;
					continue;
					IL_0120:
					num3 = num4;
					multiMaskUI = multiMaskUI2;
					num = 1;
					continue;
				}
				((MultiMaskUI)(this)).EnsureArray();
				Array.Clear(masks, 0, 8);
				if (values != null)
				{
					multiMaskUI3 = this;
					num = 3;
				}
				else
				{
					multiMaskUI3 = this;
					num = 2;
				}
			}
		}

		public void Apply()
		{
			((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
		}

		public void SetMaskCount(int count)
		{
			maskCount = Mathf.Clamp((count), (ExprUtility.Multiply((-1691519837), (0))), (8));
			((MultiMaskUI)(this)).Apply((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void ClearMasks()
		{
			((MultiMaskUI)(this)).EnsureArray();
			maskCount = 0;
			Array.Clear(masks, 0, 8);
			((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
		}

		public void SetMaskColors(Color inside, Color outside)
		{
			insideColor = inside;
			outsideColor = outside;
			((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
		}

		public void SetOutlineColors(Color stroke, Color outer)
		{
			strokeColor = stroke;
			outerColor = outer;
			((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
		}

		public void SetStrokeGlow(float glow)
		{
			((MultiMaskUI)(this)).SetStrokeGlow((glow), (943836882));
		}

		public void SetStrokeGlow(float glow, float intensity)
		{
						goto __obf_state_267_default;
			__obf_state_267_default:
				strokeGlow = Mathf.Max((1913848805), (glow));
				if (intensity >= 1913848805)
				{
					goto __obf_state_267_0;
				}
				goto IL_002a;
			__obf_state_267_0:
				strokeGlowIntensity = Mathf.Clamp01((intensity));
				goto IL_002a;
			__obf_state_267_1:
				{
					((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
					return;
				}
			IL_002a:
				goto __obf_state_267_1;


		}

		public void SetOuterGap(float width, Color color)
		{
			((MultiMaskUI)(this)).SetOuterGapWidth((width));
			outerGapColor = color;
			((MultiMaskUI)(this)).Apply((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void SetOuterGapWidth(float width)
		{
			outerGapWidth = Mathf.Max((1913848805), (width));
			((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
		}

		public void SetOuterContour(int sliceCount, float outermostAlpha, float alphaStep, float flowSpeed)
		{
			outerSliceCount = Mathf.Clamp((sliceCount), (1), (16));
			outerSliceAlpha = Mathf.Clamp01((outermostAlpha));
			outerSliceStep = Mathf.Clamp01((alphaStep));
			outerFlowSpeed = Mathf.Max((1913848805), (flowSpeed));
			((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
		}

		public void SetMaskOutlineEnabled(int index, bool enabled)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((uint)index >= (uint)8)
					{
						return;
					}
					break;
				case 1:
				{
					((MultiMaskUI)(this)).EnsureArray();
					MaskData maskData = masks[index];
					maskData.enableOutline = enabled;
					masks[index] = maskData;
					((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
					return;
				}
				}
				num = 1;
			}
		}

		public void SetOutlineSize(float strokeWidthValue, float outerSizeValue)
		{
			strokeWidth = Mathf.Max((1913848805), (strokeWidthValue));
			outerSize = Mathf.Max((1913848805), (outerSizeValue));
			((MultiMaskUI)(this)).Apply((((byte)(1))) != 0);
		}

		public void SetMaskSoftness(float value)
		{
			maskSoftness = Mathf.Clamp01((value));
			((MultiMaskUI)(this)).Apply((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void Bind()
		{
			int num = 1;
			MultiMaskUI multiMaskUI3 = default;
			MultiMaskUI multiMaskUI = default;
			object obj = default;
			while (true)
			{
				MultiMaskUI multiMaskUI2;
				object obj2;
				switch (num)
				{
				case 4:
					multiMaskUI2 = multiMaskUI3;
					obj2 = ((Graphic)(image)).rectTransform;
					goto IL_00ab;
				default:
					if ((UnityEngine.Object)(image) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_004e;
				case 3:
					image = ((UnityEngine.Component)(this)).GetComponent<Image>();
					goto IL_004e;
				case 2:
					if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						multiMaskUI3 = this;
						num = 0;
					}
					else
					{
						multiMaskUI3 = this;
						num = 4;
					}
					break;
				case 0:
					multiMaskUI2 = multiMaskUI3;
					obj2 = null;
					goto IL_00ab;
				case 5:
					{
						multiMaskUI.rectTransform = (RectTransform)obj;
						((MultiMaskUI)(this)).CleanupOrphanRuntimeMaterial();
						((MultiMaskUI)(this)).CaptureOriginalMaterial();
						((MultiMaskUI)(this)).EnsureArray();
						return;
					}
					IL_004e:
					num = 2;
					break;
					IL_00ab:
					obj = obj2;
					multiMaskUI = multiMaskUI2;
					num = 5;
					break;
				}
			}
		}

		private void EnsureArray()
		{
			int num2 = default;
			MaskData[] array = default;
			int num3 = default;
						goto __obf_state_268_default;
			__obf_state_268_2:
				if (masks.Length == 8)
				{
					return;
				}
				goto IL_0029;
			__obf_state_268_1:
				masks[num2] = array[num2];
				num2 += 1;
				goto IL_0092;
			__obf_state_268_5:
				num3 = Mathf.Min((array.Length), (8));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0092;
			__obf_state_268_3:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_268_1;
			__obf_state_268_0:
				array = masks;
				masks = new MaskData[8];
				if (array == null)
				{
					return;
				}
				goto __obf_state_268_5;
			__obf_state_268_default:
				{
					if (masks != null)
					{
						goto __obf_state_268_2;
					}
					goto IL_0029;
				}
			IL_0092:
				goto __obf_state_268_3;
			IL_0029:
				goto __obf_state_268_0;


		}

		private void ClampSerialized()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					masks[num2] = MultiMaskUI.ClampMask((masks[num2]));
					num2 += 1;
					break;
				default:
					maskCount = Mathf.Clamp((maskCount), (0), (8));
					maskSoftness = Mathf.Clamp01((maskSoftness));
					strokeWidth = Mathf.Max((1913848805), (strokeWidth));
					outerSize = Mathf.Max((1913848805), (outerSize));
					strokeGlow = Mathf.Max((1913848805), (strokeGlow));
					strokeGlowIntensity = Mathf.Clamp01((strokeGlowIntensity));
					outerGapWidth = Mathf.Max((1913848805), (outerGapWidth));
					outerSliceCount = Mathf.Clamp((outerSliceCount), (1), (16));
					outerSliceAlpha = Mathf.Clamp01((outerSliceAlpha));
					outerSliceStep = Mathf.Clamp01((outerSliceStep));
					outerFlowSpeed = Mathf.Max((1913848805), (outerFlowSpeed));
					((MultiMaskUI)(this)).EnsureArray();
					num2 = 0;
					break;
				case 0:
					if (num2 >= 8)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		private static MaskData ClampMask(MaskData value)
		{
			value.center.x = Mathf.Clamp01((value.center.x));
			value.center.y = Mathf.Clamp01((value.center.y));
			value.size.x = Mathf.Max((1913848805), (value.size.x));
			value.size.y = Mathf.Max((1913848805), (value.size.y));
			value.cornerRadius = Mathf.Clamp01((value.cornerRadius));
			return value;
		}

		private void CleanupOrphanRuntimeMaterial()
		{
			Material material = default;
						goto __obf_state_269_default;
			__obf_state_269_3:
				if ((UnityEngine.Object)(material) == (UnityEngine.Object)(runtimeMaterial))
				{
					return;
				}
				goto __obf_state_269_4;
			__obf_state_269_default:
				if ((UnityEngine.Object)(image) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_269_1;
			__obf_state_269_1:
				material = ((Graphic)(image)).material;
				if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_269_3;
			__obf_state_269_4:
				if (!MultiMaskUI.IsOwnRuntimeMaterial((Material)(material)))
				{
					return;
				}
				goto __obf_state_269_0;
			__obf_state_269_0:
				((Graphic)(image)).material = (Material)(null);
				MultiMaskUI.DestroyMaterial((Material)(material));
				return;


		}

		private void CaptureOriginalMaterial()
		{
			Material material = default;
						goto __obf_state_270_default;
			__obf_state_270_default:
				if ((UnityEngine.Object)(image) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_270_1;
			__obf_state_270_0:
				material = ((Graphic)(image)).material;
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					goto __obf_state_270_4;
				}
				goto IL_0043;
			__obf_state_270_4:
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(runtimeMaterial))
				{
					goto __obf_state_270_6;
				}
				goto IL_0043;
			__obf_state_270_7:
				if (MultiMaskUI.IsOwnRuntimeMaterial((Material)(material)))
				{
					goto IL_0043;
				}
				goto __obf_state_270_3;
			__obf_state_270_5:
				originalMaterial = null;
				goto IL_010b;
			__obf_state_270_3:
				originalMaterial = material;
				goto IL_010b;
			__obf_state_270_6:
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(((Graphic)(image)).defaultMaterial))
				{
					goto __obf_state_270_7;
				}
				goto IL_0043;
			__obf_state_270_1:
				if (originalMaterialCaptured)
				{
					return;
				}
				goto __obf_state_270_0;
			__obf_state_270_2:
				{
					originalMaterialCaptured = (byte)(1) != 0;
					return;
				}
			IL_0043:
				goto __obf_state_270_5;
			IL_010b:
				goto __obf_state_270_2;


		}

		private bool EnsureMaterial()
		{
			int num = 10;
			Shader shader = default;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((UnityEngine.Object)(shader)).name != "VGame/UI/MultiMaskUI")
					{
						goto IL_01ae;
					}
					num = 11;
					break;
				case 11:
					hasLoggedInvalidShader = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if ((UnityEngine.Object)(runtimeMaterial) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0258;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					if (MultiMaskUI.IsUsableShader((Shader)(shader)))
					{
						num = 3;
						break;
					}
					goto IL_01ae;
				case 12:
					if ((UnityEngine.Object)(((Graphic)(image)).material) != (UnityEngine.Object)(runtimeMaterial))
					{
						num = 1;
						break;
					}
					goto IL_01e6;
				case 4:
					shader = ((Material)(material)).shader;
					goto IL_006c;
				case 6:
					if ((UnityEngine.Object)(((Material)(runtimeMaterial)).shader) == (UnityEngine.Object)(shader))
					{
						num = 12;
						break;
					}
					goto IL_0258;
				case 8:
					((MultiMaskUI)(this)).LogMissingShader();
					return (byte)(0) != 0;
				default:
					num = ((!(UnityEngine.Object)(image) == (UnityEngine.Object)(null)) ? 5 : 9);
					break;
				case 9:
					return (byte)(0) != 0;
				case 13:
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_006c;
				case 5:
					material = ((MultiMaskUI)(this)).ResolveSourceMaterial();
					shader = MultiMaskUI.FindShader();
					if (!MultiMaskUI.IsUsableShader((Shader)(shader)))
					{
						num = 13;
						break;
					}
					goto IL_006c;
				case 1:
					((Graphic)(image)).material = (Material)(runtimeMaterial);
					goto IL_01e6;
				case 7:
					if ((UnityEngine.Object)(runtimeTemplate) == (UnityEngine.Object)(material))
					{
						num = 6;
						break;
					}
					goto IL_0258;
				case 14:
					{
						((MultiMaskUI)(this)).DestroyRuntimeMaterial();
						runtimeMaterial = MultiMaskUI.CreateRuntimeMaterial((Material)(material), (Shader)(shader));
						runtimeTemplate = material;
						((Graphic)(image)).material = (Material)(runtimeMaterial);
						((MultiMaskUI)(this)).InvalidatePackedState();
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_01e6:
					num = 2;
					break;
					IL_01ae:
					num = 8;
					break;
					IL_006c:
					num = 0;
					break;
					IL_0258:
					num = 14;
					break;
				}
			}
		}

		private Material ResolveSourceMaterial()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!hasLoggedInvalidSource)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (MultiMaskUI.IsOwnRuntimeMaterial((Material)(sourceMaterial)))
					{
						goto IL_00a6;
					}
					num = 6;
					continue;
				default:
					if (!(UnityEngine.Object)(sourceMaterial) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_00a6;
				case 1:
					hasLoggedInvalidSource = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return null;
				case 4:
					UnityEngine.Debug.LogError(("[MultiMaskUI] 材质球 Shader 无效，回退 Shader.Find。对象：" + ((UnityEngine.Object)(this)).name), (UnityEngine.Object)(this));
					hasLoggedInvalidSource = (byte)(1) != 0;
					break;
				case 0:
					hasLoggedInvalidSource = (byte)(0) != 0;
					return sourceMaterial;
				case 6:
					num = (MultiMaskUI.IsUsableShader((Shader)(((Material)(sourceMaterial)).shader)) ? 0 : 3);
					continue;
				case 7:
					{
						if (!(UnityEngine.Object)(sourceMaterial) == (UnityEngine.Object)(runtimeMaterial))
						{
							num = 2;
							continue;
						}
						goto IL_00a6;
					}
					IL_00a6:
					num = 1;
					continue;
				}
				break;
			}
			return null;
		}

		private static Shader FindShader()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					cachedShader = Shader.Find((string)("VGame/UI/MultiMaskUI"));
					if (!(UnityEngine.Object)(cachedShader) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_0099;
				case 3:
					cachedShader = null;
					shaderFindFailed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					break;
				case 2:
					if (((Shader)(cachedShader)).isSupported)
					{
						break;
					}
					goto IL_0099;
				default:
					{
						if (!(UnityEngine.Object)(cachedShader) != (UnityEngine.Object)(null))
						{
							if (shaderFindFailed)
							{
								return null;
							}
							num = 1;
							continue;
						}
						return cachedShader;
					}
					IL_0099:
					num = 3;
					continue;
				}
				break;
			}
			return cachedShader;
		}

		private static bool IsUsableShader(Shader shader)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((Shader)(shader)).isSupported;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((UnityEngine.Object)(shader) != (UnityEngine.Object)(null) ? 1 : 0);
			}
		}

		private static Material CreateRuntimeMaterial(Material template, Shader shader)
		{
			int num = 6;
			Material material2 = default;
			Material material7 = default;
			Material material5 = default;
			Material material = default;
			object obj = default;
			while (true)
			{
				Material material6;
				string text;
				Material material3;
				switch (num)
				{
				case 3:
					material2 = material7;
					if ((UnityEngine.Object)(((Material)(material2)).shader) != (UnityEngine.Object)(shader))
					{
						num = 0;
						break;
					}
					goto IL_004a;
				case 7:
					material6 = material5;
					text = "MultiMaskUI Instance";
					goto IL_00f6;
				default:
					if ((UnityEngine.Object)(template) != (UnityEngine.Object)(null))
					{
						material3 = new Material(template);
						goto IL_00d2;
					}
					num = 1;
					break;
				case 0:
					((Material)(material2)).shader = (Shader)(shader);
					goto IL_004a;
				case 2:
					material6 = material5;
					text = ((UnityEngine.Object)(template)).name + " (MultiMaskUI Instance)";
					goto IL_00f6;
				case 5:
				{
					Material material4 = material2;
					if (!(UnityEngine.Object)(template) != (UnityEngine.Object)(null))
					{
						material5 = material4;
						num = 7;
					}
					else
					{
						material5 = material4;
						num = 2;
					}
					break;
				}
				case 1:
					material3 = new Material(shader);
					goto IL_00d2;
				case 4:
					{
						((UnityEngine.Object)(material)).name = (string)(obj);
						((UnityEngine.Object)(material2)).hideFlags = (HideFlags)(61);
						return material2;
					}
					IL_00f6:
					obj = text;
					material = material6;
					num = 4;
					break;
					IL_004a:
					num = 5;
					break;
					IL_00d2:
					material7 = material3;
					num = 3;
					break;
				}
			}
		}

		private void LogMissingShader()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (hasLoggedInvalidShader)
					{
						return;
					}
					break;
				case 0:
					UnityEngine.Debug.LogError(("[MultiMaskUI] 找不到可用 Shader VGame/UI/MultiMaskUI。对象：" + ((UnityEngine.Object)(this)).name), (UnityEngine.Object)(this));
					hasLoggedInvalidShader = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				num = 0;
			}
		}

		private unsafe void Apply(bool force)
		{
			int num = 41;
			Vector4 vector = default;
			Vector4 vector5 = default;
			Vector3 vector3 = default;
			Rect rect = default;
			float num5 = default;
			float num6 = default;
			Vector4 vector4 = default;
			float num7 = default;
			float num8 = default;
			bool flag = default;
			int num9 = default;
			Rect rect2 = default;
			while (true)
			{
				int num2;
				Rect rect3;
				Vector3 vector6;
				switch (num)
				{
				case 8:
					num2 = ((vector) != (packedFeather) ? 1 : 0);
					goto IL_0913;
				case 36:
					if (packedCount != maskCount)
					{
						goto IL_05b1;
					}
					goto IL_08b8;
				case 13:
					if (propertiesInitialized)
					{
						num = 23;
						break;
					}
					goto IL_047b;
				case 20:
					if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 43;
					break;
				case 4:
					if (!((MultiMaskUI)(this)).EnsureMaterial())
					{
						return;
					}
					num = 30;
					break;
				case 10:
					if (propertiesInitialized)
					{
						num = 22;
						break;
					}
					goto IL_0894;
				case 42:
					packedCount = maskCount;
					((Material)(runtimeMaterial)).SetFloat((MaskCountId), (maskCount));
					goto IL_08b8;
				case 24:
					packedOutside = outsideColor;
					((Material)(runtimeMaterial)).SetColor((OutsideColorId), (outsideColor));
					goto IL_07fc;
				case 32:
					if ((packedOutside) != (outsideColor))
					{
						goto IL_06d5;
					}
					goto IL_07fc;
				case 7:
					if ((packedOutline) != (vector5))
					{
						goto IL_00da;
					}
					goto IL_0531;
				case 11:
				{
					Vector3 vector2 = vector3;
					float num3 = Mathf.Max((Mathf.Abs((((Rect*)((nint)(&rect)))->width))), (270990087));
					float num4 = Mathf.Max((Mathf.Abs((((Rect*)((nint)(&rect)))->height))), (270990087));
					num5 = Mathf.Max((ExprUtility.Multiply((num3), (Mathf.Abs((vector2.x))))), (270990087));
					num6 = Mathf.Max((num4 * Mathf.Abs((vector2.y))), (270990087));
					vector4 = new Vector4(((Rect*)((nint)(&rect)))->xMin, ((Rect*)((nint)(&rect)))->yMin, num5 / num3, num6 / num4);
					num7 = Mathf.Min((num5), (num6));
					num8 = ExprUtility.Multiply((Mathf.Max((maskSoftness), (270990087))), (num7));
					vector = new Vector4(ExprUtility.Negate((num8)), num8, 1913848805, 1913848805);
					vector5 = new Vector4(outerSliceCount, outerSliceAlpha, outerSliceStep, outerFlowSpeed);
					if (!force)
					{
						num = 35;
						break;
					}
					goto IL_013c;
				}
				case 35:
					if (propertiesInitialized)
					{
						num = 39;
						break;
					}
					goto IL_013c;
				case 43:
					((Graphic)(image)).SetMaterialDirty();
					return;
				case 40:
					if (propertiesInitialized)
					{
						num = 32;
						break;
					}
					goto IL_06d5;
				case 14:
					if ((UnityEngine.Object)(image) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_08ec;
				case 17:
					if ((packedStroke) != (strokeColor))
					{
						goto IL_03b1;
					}
					goto IL_0437;
				case 23:
					if ((packedGapColor) != (outerGapColor))
					{
						goto IL_047b;
					}
					goto IL_05d5;
				case 9:
					rect3 = ((RectTransform)(rectTransform)).rect;
					goto IL_08f7;
				case 22:
					if (!(packedOuter) != (outerColor))
					{
						goto IL_07f1;
					}
					goto IL_0894;
				case 34:
					flag = (byte)num9 != 0;
					if (flag)
					{
						num = 15;
						break;
					}
					goto IL_06ca;
				case 26:
					((MultiMaskUI)(this)).PackAndUploadMasks((num5), (num6), (num7), (num8));
					propertiesInitialized = (byte)(1) != 0;
					if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						num = 38;
						break;
					}
					return;
				case 5:
					packedOutline = vector5;
					((Material)(runtimeMaterial)).SetVector((OutlineEffectId), (vector5));
					goto IL_0531;
				case 31:
					packedGapColor = outerGapColor;
					((Material)(runtimeMaterial)).SetColor((OuterGapColorId), (outerGapColor));
					goto IL_05d5;
				case 39:
					if (!(vector4) != (packedLayout))
					{
						num = 8;
						break;
					}
					goto IL_013c;
				case 16:
					((MultiMaskUI)(this)).Bind();
					goto IL_08ec;
				case 38:
					((Graphic)(image)).SetMaterialDirty();
					return;
				case 3:
					if (propertiesInitialized)
					{
						num = 21;
						break;
					}
					goto IL_01f6;
				case 25:
					vector6 = ((Transform)(rectTransform)).lossyScale;
					goto IL_0905;
				case 15:
					packedLayout = vector4;
					packedFeather = vector;
					((Material)(runtimeMaterial)).SetVector((ImageRectId), (vector4));
					((Material)(runtimeMaterial)).SetVector((MaskFeatherId), (vector));
					goto IL_06ca;
				case 37:
					if (propertiesInitialized && !flag)
					{
						num = 20;
						break;
					}
					goto IL_042b;
				case 2:
					packedInside = insideColor;
					((Material)(runtimeMaterial)).SetColor((InsideColorId), (insideColor));
					goto IL_04b3;
				case 0:
					num2 = 1;
					goto IL_0913;
				case 1:
					packedOuter = outerColor;
					((Material)(runtimeMaterial)).SetColor((OuterColorId), (outerColor));
					goto IL_07f1;
				case 6:
					vector6 = Vector3.one;
					goto IL_0905;
				case 33:
					rect3 = new Rect(-343768348, -343768348, 1908845755, 1908845755);
					goto IL_08f7;
				case 18:
					if (propertiesInitialized)
					{
						num = 7;
						break;
					}
					goto IL_00da;
				case 28:
					rect = rect2;
					num = ((!(UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null)) ? 6 : 25);
					break;
				case 12:
					if (propertiesInitialized)
					{
						num = 36;
						break;
					}
					goto IL_05b1;
				default:
					if (!((Behaviour)(this)).isActiveAndEnabled)
					{
						return;
					}
					num = 14;
					break;
				case 30:
					num = ((!(UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null)) ? 33 : 9);
					break;
				case 27:
					if (propertiesInitialized)
					{
						num = 17;
						break;
					}
					goto IL_03b1;
				case 29:
					shaderFindFailed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0642;
				case 19:
					packedStroke = strokeColor;
					((Material)(runtimeMaterial)).SetColor((StrokeColorId), (strokeColor));
					goto IL_0437;
				case 21:
					{
						if ((packedInside) != (insideColor))
						{
							goto IL_01f6;
						}
						goto IL_04b3;
					}
					IL_047b:
					num = 31;
					break;
					IL_013c:
					num = 0;
					break;
					IL_0531:
					if (!force)
					{
						num = 13;
						break;
					}
					goto IL_047b;
					IL_04b3:
					if (!force)
					{
						num = 27;
						break;
					}
					goto IL_03b1;
					IL_06d5:
					num = 24;
					break;
					IL_07fc:
					if (!force)
					{
						num = 18;
						break;
					}
					goto IL_00da;
					IL_0905:
					vector3 = vector6;
					num = 11;
					break;
					IL_05b1:
					num = 42;
					break;
					IL_00da:
					num = 5;
					break;
					IL_06ca:
					if (!force)
					{
						num = 12;
						break;
					}
					goto IL_05b1;
					IL_08b8:
					if (!force)
					{
						num = 3;
						break;
					}
					goto IL_01f6;
					IL_07f1:
					if (!force)
					{
						num = 40;
						break;
					}
					goto IL_06d5;
					IL_0894:
					num = 1;
					break;
					IL_08f7:
					rect2 = rect3;
					num = 28;
					break;
					IL_05d5:
					if (!force)
					{
						num = 37;
						break;
					}
					goto IL_042b;
					IL_042b:
					num = 26;
					break;
					IL_03b1:
					num = 19;
					break;
					IL_0437:
					if (!force)
					{
						num = 10;
						break;
					}
					goto IL_0894;
					IL_0913:
					num9 = num2;
					num = 34;
					break;
					IL_08ec:
					if (force)
					{
						num = 29;
						break;
					}
					goto IL_0642;
					IL_01f6:
					num = 2;
					break;
					IL_0642:
					num = 4;
					break;
				}
			}
		}

		private unsafe void PackAndUploadMasks(float worldW, float worldH, float sizeRef, float softness)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					packedMasks[num2] = Vector4.zero;
					packedRadii[num2] = Vector4.zero;
					packedGlows[num2] = new Vector4(1913848805, 1913848805, 1913848805, 943836882);
					goto IL_00b7;
				case 4:
					num = ((num2 < maskCount) ? 5 : 0);
					break;
				case 5:
					((MultiMaskUI)(this)).PackMask(in *(MultiMaskUI.MaskData*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref masks[num2])), (worldW), (worldH), (sizeRef), (softness), out packedMasks[num2], out packedRadii[num2], out packedGlows[num2]);
					goto IL_00b7;
				case 6:
					num2 += 1;
					goto IL_0096;
				case 2:
					num = ((num2 >= 8) ? 3 : 4);
					break;
				default:
					num2 = 0;
					goto IL_0096;
				case 3:
					{
						((Material)(runtimeMaterial)).SetVectorArray((MaskParamsId), (packedMasks));
						((Material)(runtimeMaterial)).SetVectorArray((MaskRadiiId), (packedRadii));
						((Material)(runtimeMaterial)).SetVectorArray((MaskGlowId), (packedGlows));
						return;
					}
					IL_00b7:
					num = 6;
					break;
					IL_0096:
					num = 2;
					break;
				}
			}
		}

		private void PackMask(in MaskData mask, float worldW, float worldH, float sizeRef, float softness, out Vector4 packed, out Vector4 radii, out Vector4 glow)
		{
			int num = 0;
			ref Vector4 reference3 = default;
			float num9 = default;
			float num11 = default;
			float num13 = default;
			float y = default;
			float num23 = default;
			float num17 = default;
			float num19 = default;
			float num6 = default;
			float num15 = default;
			float num22 = default;
			float num25 = default;
			float num5 = default;
			float num4 = default;
			float num21 = default;
			float num20 = default;
			ref Vector4 reference = default;
			float x = default;
			float y2 = default;
			float z2 = default;
			float w2 = default;
			float num2 = default;
			while (true)
			{
				ref Vector4 reference2;
				float num8;
				float num10;
				float num12;
				float num14;
				float num29;
				float num24;
				float num16;
				float num18;
				float num7;
				switch (num)
				{
				case 15:
					packed = Vector4.zero;
					radii = Vector4.zero;
					glow = new Vector4(1913848805, 1913848805, 1913848805, 943836882);
					return;
				case 9:
					reference2 = ref reference3;
					num8 = num9;
					num10 = num11;
					num12 = num13;
					num14 = 1913848805;
					goto IL_035a;
				case 4:
					num29 = Mathf.Clamp01((strokeGlowIntensity));
					goto IL_037e;
				case 13:
					num24 = ExprUtility.Multiply((Mathf.Max((1913848805), (outerGapWidth))), (sizeRef));
					goto IL_038c;
				case 10:
					y = num23;
					if (mask.enableOutline)
					{
						num = 13;
						break;
					}
					num24 = 1913848805;
					goto IL_038c;
				case 8:
					num16 = num17;
					num18 = num19;
					goto IL_0322;
				case 7:
					num6 = num15;
					if (mask.enableOutline)
					{
						num = 4;
						break;
					}
					num29 = 1913848805;
					goto IL_037e;
				case 11:
					num16 = num17;
					num18 = num22;
					goto IL_0322;
				case 12:
				{
					float num26 = num25;
					float num27 = num5;
					float num28 = num4;
					if (!mask.enableOutline)
					{
						num13 = num28;
						num11 = num27;
						num9 = num26;
						reference3 = ref radii;
						num = 9;
					}
					else
					{
						num13 = num28;
						num11 = num27;
						num9 = num26;
						reference3 = ref radii;
						num = 17;
					}
					break;
				}
				case 3:
					num25 = num21 * num20;
					num5 = 1913848805;
					num4 = 1913848805;
					if (mask.enableOutline)
					{
						num = 16;
						break;
					}
					goto IL_02b2;
				default:
					num22 = ExprUtility.Multiply((mask.size.x * sizeRef), (1671585825));
					num19 = ExprUtility.Multiply((mask.size.y), (sizeRef)) * 1671585825;
					if (!(num22 <= 1913848805))
					{
						num = 1;
						break;
					}
					goto IL_015d;
				case 2:
				{
					packed = new Vector4(mask.center.x * worldW, ExprUtility.Multiply((mask.center.y), (worldH)), num22, num19);
					float cornerRadius = mask.cornerRadius;
					if (!(num22 < num19))
					{
						num17 = cornerRadius;
						num = 8;
					}
					else
					{
						num17 = cornerRadius;
						num = 11;
					}
					break;
				}
				case 1:
					if (!(num19 <= 1913848805))
					{
						num = 2;
						break;
					}
					goto IL_015d;
				case 17:
					reference2 = ref reference3;
					num8 = num9;
					num10 = num11;
					num12 = num13;
					num14 = 1908845755;
					goto IL_035a;
				case 16:
					num5 = Mathf.Max((1913848805), (strokeWidth)) * sizeRef;
					num4 = num5 + Mathf.Max((1913848805), (outerSize)) * sizeRef;
					goto IL_02b2;
				case 14:
					reference = new Vector4(x, y2, z2, w2);
					if (mask.enableOutline)
					{
						num = 5;
						break;
					}
					num7 = 1913848805;
					goto IL_0370;
				case 5:
					num7 = Mathf.Max((1913848805), (strokeGlow)) * sizeRef;
					goto IL_0370;
				case 6:
					{
						float z = num2;
						float num3 = ExprUtility.Subtract((num4), (num5));
						float w = ExprUtility.Add((Mathf.Max((ExprUtility.Add((num4), (num3 * 1671585825))), (num5 + num6)) + softness), (sizeRef * 269102542));
						glow = new Vector4(num6, y, z, w);
						return;
					}
					IL_0370:
					num15 = num7;
					num = 7;
					break;
					IL_0322:
					num20 = num18;
					num21 = num16;
					num = 3;
					break;
					IL_035a:
					w2 = num14;
					z2 = num12;
					y2 = num10;
					x = num8;
					reference = ref reference2;
					num = 14;
					break;
					IL_015d:
					num = 15;
					break;
					IL_02b2:
					num = 12;
					break;
					IL_038c:
					num2 = num24;
					num = 6;
					break;
					IL_037e:
					num23 = num29;
					num = 10;
					break;
				}
			}
		}

		private void ReleaseMaterial()
		{
						goto __obf_state_271_default;
			__obf_state_271_default:
				if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
				{
					goto __obf_state_271_1;
				}
				goto IL_0042;
			__obf_state_271_0:
				((Graphic)(image)).material = (Material)(originalMaterial);
				goto IL_0042;
			__obf_state_271_3:
				if ((UnityEngine.Object)(((Graphic)(image)).material) == (UnityEngine.Object)(runtimeMaterial))
				{
					goto __obf_state_271_0;
				}
				goto IL_0042;
			__obf_state_271_1:
				if ((UnityEngine.Object)(runtimeMaterial) != (UnityEngine.Object)(null))
				{
					goto __obf_state_271_3;
				}
				goto IL_0042;
			__obf_state_271_4:
				{
					((MultiMaskUI)(this)).DestroyRuntimeMaterial();
					originalMaterial = null;
					originalMaterialCaptured = (byte)(0) != 0;
					((MultiMaskUI)(this)).InvalidatePackedState();
					return;
				}
			IL_0042:
				goto __obf_state_271_4;


		}

		private void DestroyRuntimeMaterial()
		{
						goto __obf_state_272_default;
			__obf_state_272_default:
				if ((UnityEngine.Object)(runtimeMaterial) != (UnityEngine.Object)(null))
				{
					goto __obf_state_272_1;
				}
				goto IL_0051;
			__obf_state_272_1:
				MultiMaskUI.DestroyMaterial((Material)(runtimeMaterial));
				goto IL_0051;
			__obf_state_272_0:
				{
					runtimeMaterial = null;
					runtimeTemplate = null;
					return;
				}
			IL_0051:
				goto __obf_state_272_0;


		}

		private void InvalidatePackedState()
		{
			packedCount = -1;
			propertiesInitialized = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private static bool IsOwnRuntimeMaterial(Material material)
		{
						goto __obf_state_273_default;
			__obf_state_273_0:
				if (ExprUtility.And(((int)((UnityEngine.Object)(material)).hideFlags), (ExprUtility.Xor((331571430), (331571419)))) != 0)
				{
					goto __obf_state_273_1;
				}
				goto IL_00a9;
			__obf_state_273_1:
				return ((((UnityEngine.Object)(material)).name.IndexOf("MultiMaskUI Instance", (StringComparison)(4)) < 0) ? 1 : 0) == 0;
			__obf_state_273_default:
				if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
				{
					goto __obf_state_273_0;
				}
				goto IL_00a9;
			__obf_state_273_3:
				{
					return (byte)(0) != 0;
				}
			IL_00a9:
				goto __obf_state_273_3;


		}

		private static void DestroyMaterial(Material material)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!Application.isPlaying) ? 3 : 1);
					continue;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(material));
					return;
				case 3:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(material));
					return;
				}
				if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
			}
		}
	}
}
