namespace Slate.SubObjectClips
{
	[Category("SubObject")]
	[Description("场景子物体全合一 K 帧 Clip：一条 Clip 内同时控制 Material 上多个 Color/Float/Vector 属性的曲线 K 帧 + Keyword/RenderQueue/RenderState/Layer 等开关。\n运行时仅启用 Color/Float/Vector 等数值参数走 MaterialPropertyBlock 零分配路径；启用 Keyword/RenderQueue/Flag/Int 等不可 MPB 项或编辑器预览自动回退到 Material 实例（不污染共用材质资产），Cutscene 结束自动还原。")]
	[Attachable(new System.Type[] { typeof(SubObjectPathTrack) })]
	public class AnimateSubObjectBundle : ActionClip, IDynamicAnimatableRangeProvider
	{
		[SerializeField]
		[HideInInspector]
		private float _length;

		[UnityEngine.Header("通用")]
		public int materialIndex;

		[UnityEngine.Header("Color 1 (K 帧曲线)")]
		public bool color1Enabled;

		public string color1Property = "";

		[AnimatableParameter]
		public Color color1Value = Color.white;

		[UnityEngine.Header("Color 2 (K 帧曲线)")]
		public bool color2Enabled;

		public string color2Property = "";

		[AnimatableParameter]
		public Color color2Value = Color.white;

		[UnityEngine.Header("Color 3 (K 帧曲线)")]
		public bool color3Enabled;

		public string color3Property = "";

		[AnimatableParameter]
		public Color color3Value = Color.white;

		[UnityEngine.Header("Color 4 (K 帧曲线)")]
		public bool color4Enabled;

		public string color4Property = "";

		[AnimatableParameter]
		public Color color4Value = Color.white;

		[UnityEngine.Header("Float 1 (K 帧曲线)")]
		public bool float1Enabled;

		public string float1Property = "";

		[AnimatableParameter]
		public float float1Value;

		[UnityEngine.Header("Float 2 (K 帧曲线)")]
		public bool float2Enabled;

		public string float2Property = "";

		[AnimatableParameter]
		public float float2Value;

		[UnityEngine.Header("Float 3 (K 帧曲线)")]
		public bool float3Enabled;

		public string float3Property = "";

		[AnimatableParameter]
		public float float3Value;

		[UnityEngine.Header("Float 4 (K 帧曲线)")]
		public bool float4Enabled;

		public string float4Property = "";

		[AnimatableParameter]
		public float float4Value;

		[UnityEngine.Header("Float 5 (K 帧曲线)")]
		public bool float5Enabled;

		public string float5Property = "";

		[AnimatableParameter]
		public float float5Value;

		[UnityEngine.Header("Float 6 (K 帧曲线)")]
		public bool float6Enabled;

		public string float6Property = "";

		[AnimatableParameter]
		public float float6Value;

		[UnityEngine.Header("Float 7 (K 帧曲线)")]
		public bool float7Enabled;

		public string float7Property = "";

		[AnimatableParameter]
		public float float7Value;

		[UnityEngine.Header("Float 8 (K 帧曲线)")]
		public bool float8Enabled;

		public string float8Property = "";

		[AnimatableParameter]
		public float float8Value;

		[UnityEngine.Header("Vector4 1 (K 帧曲线)")]
		public bool vec1Enabled;

		public string vec1Property = "";

		[AnimatableParameter]
		public Vector4 vec1Value = Vector4.zero;

		[UnityEngine.Header("Vector4 2 (K 帧曲线)")]
		public bool vec2Enabled;

		public string vec2Property = "";

		[AnimatableParameter]
		public Vector4 vec2Value = Vector4.zero;

		[UnityEngine.Header("Keyword 1 (开关)")]
		public bool kw1Enabled;

		public string kw1Keyword = "";

		public bool kw1ValueOn = (byte)(1) != 0;

		[UnityEngine.Header("Keyword 2 (开关)")]
		public bool kw2Enabled;

		public string kw2Keyword = "";

		public bool kw2ValueOn = (byte)(1) != 0;

		[UnityEngine.Header("Keyword 3 (开关)")]
		public bool kw3Enabled;

		public string kw3Keyword = "";

		public bool kw3ValueOn = (byte)(1) != 0;

		[UnityEngine.Header("Keyword 4 (开关)")]
		public bool kw4Enabled;

		public string kw4Keyword = "";

		public bool kw4ValueOn = (byte)(1) != 0;

		[UnityEngine.Header("Material Int 1")]
		public bool int1Enabled;

		public string int1Property = "";

		public int int1Value;

		[UnityEngine.Header("Material Int 2")]
		public bool int2Enabled;

		public string int2Property = "";

		public int int2Value;

		[UnityEngine.Header("Material Int 3")]
		public bool int3Enabled;

		public string int3Property = "";

		public int int3Value;

		[UnityEngine.Header("Material Int 4")]
		public bool int4Enabled;

		public string int4Property = "";

		public int int4Value;

		[UnityEngine.Header("Material RenderQueue / Flags")]
		public bool renderQueueEnabled;

		public int renderQueueValue = 2000;

		public bool enableInstancingEnabled;

		public bool enableInstancingValue = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool doubleSidedGIEnabled;

		public bool doubleSidedGIValue;

		[UnityEngine.Header("Renderer 阴影 / 烘焙")]
		public bool shadowCastingModeEnabled;

		public ShadowCastingMode shadowCastingMode = (ShadowCastingMode)ExprUtility.Xor((-2097817526), (-2097817525));

		public bool staticShadowCasterEnabled;

		public bool staticShadowCasterValue = (byte)(1) != 0;

		public bool receiveShadowsEnabled;

		public bool receiveShadowsValue = (byte)(1) != 0;

		public bool stitchSeamsEnabled;

		public bool stitchSeamsValue = (byte)(1) != 0;

		[UnityEngine.Header("Layer 切换")]
		public bool layerEnabled;

		[Layer]
		public int targetLayer;

		public bool layerRecursive = (byte)(1) != 0;

		[NonSerialized]
		private Renderer _instancedRenderer;

		[NonSerialized]
		private Material _origSharedMaterial;

		[NonSerialized]
		private Material _instanceMaterial;

		[NonSerialized]
		private bool _useMpb;

		[NonSerialized]
		private MaterialPropertyBlock _mpb;

		[NonSerialized]
		private MaterialPropertyBlock _origMpb;

		[NonSerialized]
		private Renderer _mpbRenderer;

		[NonSerialized]
		private Material _mpbSourceMaterial;

		private ShadowCastingMode origShadowCastingMode;

		private bool origShadowCastingModeCached;

		private bool origStaticShadowCaster;

		private bool origStaticShadowCasterCached;

		private bool origReceiveShadows;

		private bool origReceiveShadowsCached;

		private bool origStitchSeams;

		private bool origStitchSeamsCached;

		private Transform[] origLayerTransforms;

		private int[] origLayerValues;

		private bool origLayerCached;

		private bool temporary;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override bool isValid => (UnityEngine.Object)(SubObjectClipUtil.GetTargetGameObject((Slate.IDirectable)(this))) != (UnityEngine.Object)(null);

		public override string info => ZString.Format((string)("Bundle ({0})"), (((AnimateSubObjectBundle)(this)).CountEnabled()));

		private bool AnyEnabled()
		{
						goto __obf_state_410_default;
			__obf_state_410_24:
				if (!vec1Enabled)
				{
					goto __obf_state_410_19;
				}
				goto IL_0287;
			__obf_state_410_8:
				if (!float2Enabled)
				{
					goto __obf_state_410_12;
				}
				goto IL_0287;
			__obf_state_410_30:
				if (!renderQueueEnabled)
				{
					goto __obf_state_410_2;
				}
				goto IL_0287;
			__obf_state_410_default:
				if (!color1Enabled)
				{
					goto __obf_state_410_17;
				}
				goto IL_0287;
			__obf_state_410_7:
				if (!kw3Enabled)
				{
					goto __obf_state_410_1;
				}
				goto IL_0287;
			__obf_state_410_29:
				if (!float5Enabled)
				{
					goto __obf_state_410_27;
				}
				goto IL_0287;
			__obf_state_410_12:
				if (!float3Enabled)
				{
					goto __obf_state_410_5;
				}
				goto IL_0287;
			__obf_state_410_4:
				if (!float7Enabled)
				{
					goto __obf_state_410_10;
				}
				goto IL_0287;
			__obf_state_410_27:
				if (!float6Enabled)
				{
					goto __obf_state_410_4;
				}
				goto IL_0287;
			__obf_state_410_15:
				if (!kw1Enabled)
				{
					goto __obf_state_410_23;
				}
				goto IL_0287;
			__obf_state_410_10:
				if (!float8Enabled)
				{
					goto __obf_state_410_24;
				}
				goto IL_0287;
			__obf_state_410_17:
				if (!color2Enabled)
				{
					goto __obf_state_410_26;
				}
				goto IL_0287;
			__obf_state_410_19:
				if (!vec2Enabled)
				{
					goto __obf_state_410_15;
				}
				goto IL_0287;
			__obf_state_410_18:
				if (!receiveShadowsEnabled)
				{
					goto __obf_state_410_14;
				}
				goto IL_0287;
			__obf_state_410_5:
				if (!float4Enabled)
				{
					goto __obf_state_410_29;
				}
				goto IL_0287;
			__obf_state_410_13:
				if (!staticShadowCasterEnabled)
				{
					goto __obf_state_410_18;
				}
				goto IL_0287;
			__obf_state_410_9:
				if (!shadowCastingModeEnabled)
				{
					goto __obf_state_410_13;
				}
				goto IL_0287;
			__obf_state_410_22:
				return layerEnabled;
			__obf_state_410_20:
				if (!doubleSidedGIEnabled)
				{
					goto __obf_state_410_9;
				}
				goto IL_0287;
			__obf_state_410_28:
				if (!int2Enabled)
				{
					goto __obf_state_410_21;
				}
				goto IL_0287;
			__obf_state_410_1:
				if (!kw4Enabled)
				{
					goto __obf_state_410_6;
				}
				goto IL_0287;
			__obf_state_410_23:
				if (!kw2Enabled)
				{
					goto __obf_state_410_7;
				}
				goto IL_0287;
			__obf_state_410_16:
				if (!float1Enabled)
				{
					goto __obf_state_410_8;
				}
				goto IL_0287;
			__obf_state_410_6:
				if (!int1Enabled)
				{
					goto __obf_state_410_28;
				}
				goto IL_0287;
			__obf_state_410_21:
				if (!int3Enabled)
				{
					goto __obf_state_410_3;
				}
				goto IL_0287;
			__obf_state_410_14:
				if (!stitchSeamsEnabled)
				{
					goto __obf_state_410_22;
				}
				goto IL_0287;
			__obf_state_410_0:
				if (!color4Enabled)
				{
					goto __obf_state_410_16;
				}
				goto IL_0287;
			__obf_state_410_26:
				if (!color3Enabled)
				{
					goto __obf_state_410_0;
				}
				goto IL_0287;
			__obf_state_410_2:
				if (!enableInstancingEnabled)
				{
					goto __obf_state_410_20;
				}
				goto IL_0287;
			__obf_state_410_3:
				if (!int4Enabled)
				{
					goto __obf_state_410_30;
				}
				goto IL_0287;
			__obf_state_410_11:
				{
					return (byte)(1) != 0;
				}
			IL_0287:
				goto __obf_state_410_11;


		}

		private int CountEnabled()
		{
			int num = 52;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01fa;
				case 40:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0692;
				case 22:
					if (int2Enabled)
					{
						num = 49;
						continue;
					}
					goto IL_07e8;
				case 30:
					if (int1Enabled)
					{
						num = 54;
						continue;
					}
					goto IL_024f;
				case 5:
					if (int4Enabled)
					{
						num = 35;
						continue;
					}
					goto IL_0161;
				case 8:
					if (kw1Enabled)
					{
						num = 24;
						continue;
					}
					goto IL_085a;
				case 55:
					if (float2Enabled)
					{
						num = 19;
						continue;
					}
					goto IL_016c;
				case 48:
					if (enableInstancingEnabled)
					{
						num = 57;
						continue;
					}
					goto IL_05fb;
				case 1:
					if (int3Enabled)
					{
						num = 33;
						continue;
					}
					goto IL_07bc;
				default:
					num2 = 0;
					if (color1Enabled)
					{
						num = 2;
						continue;
					}
					goto IL_01df;
				case 15:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0837;
				case 11:
					if (float5Enabled)
					{
						num = 32;
						continue;
					}
					goto IL_070e;
				case 13:
					if (vec1Enabled)
					{
						num = 31;
						continue;
					}
					goto IL_0359;
				case 26:
					if (float4Enabled)
					{
						num = 37;
						continue;
					}
					goto IL_01fa;
				case 41:
					num2 += 1;
					goto IL_0757;
				case 39:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0842;
				case 2:
					num2 += 1;
					goto IL_01df;
				case 4:
					num2 += 1;
					goto IL_019f;
				case 44:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_05b6;
				case 49:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_07e8;
				case 53:
					if (color2Enabled)
					{
						num = 39;
						continue;
					}
					goto IL_0842;
				case 14:
					if (staticShadowCasterEnabled)
					{
						num = 45;
						continue;
					}
					goto IL_010c;
				case 32:
					num2 += 1;
					goto IL_070e;
				case 18:
					if (vec2Enabled)
					{
						num = 25;
						continue;
					}
					goto IL_03e9;
				case 35:
					num2 += 1;
					goto IL_0161;
				case 20:
					if (float1Enabled)
					{
						num = 44;
						continue;
					}
					goto IL_05b6;
				case 25:
					num2 += 1;
					goto IL_03e9;
				case 17:
					num2 += 1;
					break;
				case 6:
					if (color3Enabled)
					{
						num = 3;
						continue;
					}
					goto IL_06b8;
				case 21:
					if (color4Enabled)
					{
						num = 42;
						continue;
					}
					goto IL_0576;
				case 54:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_024f;
				case 7:
					num2 += 1;
					goto IL_0101;
				case 3:
					num2 += 1;
					goto IL_06b8;
				case 10:
					if (stitchSeamsEnabled)
					{
						num = 9;
						continue;
					}
					goto IL_081c;
				case 58:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_042a;
				case 59:
					if (kw3Enabled)
					{
						num = 41;
						continue;
					}
					goto IL_0757;
				case 29:
					if (kw2Enabled)
					{
						num = 40;
						continue;
					}
					goto IL_0692;
				case 42:
					num2 += 1;
					goto IL_0576;
				case 50:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_077f;
				case 9:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_081c;
				case 43:
					num2 += 1;
					goto IL_0210;
				case 47:
					if (receiveShadowsEnabled)
					{
						num = 58;
						continue;
					}
					goto IL_042a;
				case 51:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_06ad;
				case 19:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_016c;
				case 23:
					if (kw4Enabled)
					{
						num = 51;
						continue;
					}
					goto IL_06ad;
				case 28:
					if (shadowCastingModeEnabled)
					{
						num = 4;
						continue;
					}
					goto IL_019f;
				case 56:
					if (float8Enabled)
					{
						num = 15;
						continue;
					}
					goto IL_0837;
				case 34:
					num2 += 1;
					goto IL_0205;
				case 31:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0359;
				case 57:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_05fb;
				case 24:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_085a;
				case 33:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_07bc;
				case 16:
					if (float7Enabled)
					{
						num = 12;
						continue;
					}
					goto IL_0435;
				case 46:
					if (doubleSidedGIEnabled)
					{
						num = 7;
						continue;
					}
					goto IL_0101;
				case 45:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_010c;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0435;
				case 38:
					if (float3Enabled)
					{
						num = 50;
						continue;
					}
					goto IL_077f;
				case 0:
					if (renderQueueEnabled)
					{
						num = 43;
						continue;
					}
					goto IL_0210;
				case 36:
					if (layerEnabled)
					{
						num = 17;
						continue;
					}
					break;
				case 27:
					{
						if (float6Enabled)
						{
							num = 34;
							continue;
						}
						goto IL_0205;
					}
					IL_0837:
					num = 13;
					continue;
					IL_024f:
					num = 22;
					continue;
					IL_01df:
					num = 53;
					continue;
					IL_0435:
					num = 56;
					continue;
					IL_0205:
					num = 16;
					continue;
					IL_07bc:
					num = 5;
					continue;
					IL_06ad:
					num = 30;
					continue;
					IL_01fa:
					num = 11;
					continue;
					IL_0210:
					num = 48;
					continue;
					IL_077f:
					num = 26;
					continue;
					IL_05fb:
					num = 46;
					continue;
					IL_042a:
					num = 10;
					continue;
					IL_07e8:
					num = 1;
					continue;
					IL_081c:
					num = 36;
					continue;
					IL_0101:
					num = 28;
					continue;
					IL_016c:
					num = 38;
					continue;
					IL_0576:
					num = 20;
					continue;
					IL_06b8:
					num = 21;
					continue;
					IL_085a:
					num = 29;
					continue;
					IL_03e9:
					num = 8;
					continue;
					IL_010c:
					num = 47;
					continue;
					IL_0692:
					num = 59;
					continue;
					IL_05b6:
					num = 55;
					continue;
					IL_019f:
					num = 14;
					continue;
					IL_0842:
					num = 6;
					continue;
					IL_0757:
					num = 23;
					continue;
					IL_0161:
					num = 0;
					continue;
					IL_0359:
					num = 18;
					continue;
					IL_070e:
					num = 27;
					continue;
				}
				break;
			}
			return num2;
		}

		private bool AnyMaterialEnabled()
		{
						goto __obf_state_411_default;
			__obf_state_411_default:
				if (!color1Enabled)
				{
					goto __obf_state_411_24;
				}
				goto IL_00dd;
			__obf_state_411_14:
				if (!int2Enabled)
				{
					goto __obf_state_411_1;
				}
				goto IL_00dd;
			__obf_state_411_7:
				if (!vec2Enabled)
				{
					goto __obf_state_411_3;
				}
				goto IL_00dd;
			__obf_state_411_21:
				if (!renderQueueEnabled)
				{
					goto __obf_state_411_11;
				}
				goto IL_00dd;
			__obf_state_411_23:
				if (!vec1Enabled)
				{
					goto __obf_state_411_7;
				}
				goto IL_00dd;
			__obf_state_411_16:
				if (!float4Enabled)
				{
					goto __obf_state_411_10;
				}
				goto IL_00dd;
			__obf_state_411_13:
				if (!float6Enabled)
				{
					goto __obf_state_411_8;
				}
				goto IL_00dd;
			__obf_state_411_10:
				if (!float5Enabled)
				{
					goto __obf_state_411_13;
				}
				goto IL_00dd;
			__obf_state_411_2:
				if (!color4Enabled)
				{
					goto __obf_state_411_22;
				}
				goto IL_00dd;
			__obf_state_411_5:
				if (!float2Enabled)
				{
					goto __obf_state_411_25;
				}
				goto IL_00dd;
			__obf_state_411_15:
				if (!kw4Enabled)
				{
					goto __obf_state_411_0;
				}
				goto IL_00dd;
			__obf_state_411_11:
				if (!enableInstancingEnabled)
				{
					goto __obf_state_411_12;
				}
				goto IL_00dd;
			__obf_state_411_25:
				if (!float3Enabled)
				{
					goto __obf_state_411_16;
				}
				goto IL_00dd;
			__obf_state_411_8:
				if (!float7Enabled)
				{
					goto __obf_state_411_17;
				}
				goto IL_00dd;
			__obf_state_411_6:
				if (!int4Enabled)
				{
					goto __obf_state_411_21;
				}
				goto IL_00dd;
			__obf_state_411_0:
				if (!int1Enabled)
				{
					goto __obf_state_411_14;
				}
				goto IL_00dd;
			__obf_state_411_22:
				if (!float1Enabled)
				{
					goto __obf_state_411_5;
				}
				goto IL_00dd;
			__obf_state_411_24:
				if (!color2Enabled)
				{
					goto __obf_state_411_20;
				}
				goto IL_00dd;
			__obf_state_411_17:
				if (!float8Enabled)
				{
					goto __obf_state_411_23;
				}
				goto IL_00dd;
			__obf_state_411_4:
				if (!kw2Enabled)
				{
					goto __obf_state_411_18;
				}
				goto IL_00dd;
			__obf_state_411_1:
				if (!int3Enabled)
				{
					goto __obf_state_411_6;
				}
				goto IL_00dd;
			__obf_state_411_20:
				if (!color3Enabled)
				{
					goto __obf_state_411_2;
				}
				goto IL_00dd;
			__obf_state_411_12:
				return doubleSidedGIEnabled;
			__obf_state_411_3:
				if (!kw1Enabled)
				{
					goto __obf_state_411_4;
				}
				goto IL_00dd;
			__obf_state_411_18:
				if (!kw3Enabled)
				{
					goto __obf_state_411_15;
				}
				goto IL_00dd;
			__obf_state_411_9:
				{
					return (byte)(1) != 0;
				}
			IL_00dd:
				goto __obf_state_411_9;


		}

		private bool NeedsMaterialInstance()
		{
						goto __obf_state_412_default;
			__obf_state_412_6:
				if (!kw4Enabled)
				{
					goto __obf_state_412_2;
				}
				goto IL_007a;
			__obf_state_412_default:
				if (!kw1Enabled)
				{
					goto __obf_state_412_5;
				}
				goto IL_007a;
			__obf_state_412_5:
				if (!kw2Enabled)
				{
					goto __obf_state_412_11;
				}
				goto IL_007a;
			__obf_state_412_11:
				if (!kw3Enabled)
				{
					goto __obf_state_412_6;
				}
				goto IL_007a;
			__obf_state_412_3:
				if (!renderQueueEnabled)
				{
					goto __obf_state_412_10;
				}
				goto IL_007a;
			__obf_state_412_10:
				if (!enableInstancingEnabled)
				{
					goto __obf_state_412_8;
				}
				goto IL_007a;
			__obf_state_412_9:
				if (!int3Enabled)
				{
					goto __obf_state_412_1;
				}
				goto IL_007a;
			__obf_state_412_1:
				if (!int4Enabled)
				{
					goto __obf_state_412_3;
				}
				goto IL_007a;
			__obf_state_412_0:
				if (!int2Enabled)
				{
					goto __obf_state_412_9;
				}
				goto IL_007a;
			__obf_state_412_2:
				if (!int1Enabled)
				{
					goto __obf_state_412_0;
				}
				goto IL_007a;
			__obf_state_412_8:
				return doubleSidedGIEnabled;
			__obf_state_412_4:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_007a:
				goto __obf_state_412_4;


		}

		public bool TryGetAnimatableRange(AnimatedParameter parameter, out float min, out float max)
		{
			min = 1913848805;
			max = 1913848805;
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override void OnEnter()
		{
			temporary = ((Slate.ActionClip)(this)).length > 1913848805;
			((AnimateSubObjectBundle)(this)).EnsureMaterialBinding();
			((AnimateSubObjectBundle)(this)).CacheNonMaterial();
			((AnimateSubObjectBundle)(this)).ApplyAll();
		}

		protected override void OnReverseEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((AnimateSubObjectBundle)(this)).EnsureMaterialBinding();
					((AnimateSubObjectBundle)(this)).CacheNonMaterial();
					((AnimateSubObjectBundle)(this)).ApplyAll();
					return;
				}
				if (temporary)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnUpdate(float time)
		{
			((AnimateSubObjectBundle)(this)).ApplyAnimatedSlots();
		}

		protected override void OnExit()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (temporary)
					{
						break;
					}
					return;
				case 0:
					((AnimateSubObjectBundle)(this)).RestoreAll();
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverse()
		{
			((AnimateSubObjectBundle)(this)).RestoreAll();
		}

		protected override void OnRootDisabled()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!temporary) ? 2 : 1);
					break;
				case 1:
					((AnimateSubObjectBundle)(this)).RestoreAll();
					return;
				case 2:
					((AnimateSubObjectBundle)(this)).ReleaseMaterialBinding();
					return;
				}
			}
		}

		private void EnsureMaterialBinding()
		{
			Renderer renderer = default;
			Material material2 = default;
			Material[] array = default;
						goto __obf_state_413_default;
			__obf_state_413_1:
				if (!((AnimateSubObjectBundle)(this)).NeedsMaterialInstance())
				{
					goto __obf_state_413_11;
				}
				goto IL_013e;
			__obf_state_413_11:
				_mpbRenderer = renderer;
				_mpbSourceMaterial = material2;
				_origMpb = new MaterialPropertyBlock();
				((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(_origMpb), (materialIndex));
				_mpb = new MaterialPropertyBlock();
				((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(_mpb), (materialIndex));
				_useMpb = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;
			__obf_state_413_9:
				if (!((AnimateSubObjectBundle)(this)).AnyMaterialEnabled())
				{
					return;
				}
				goto __obf_state_413_10;
			__obf_state_413_10:
				renderer = SubObjectClipUtil.GetTargetRenderer((Slate.IDirectable)(this));
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_413_5;
				}
				return;
			__obf_state_413_8:
				if (_useMpb)
				{
					return;
				}
				goto __obf_state_413_9;
			__obf_state_413_4:
				material2 = array[materialIndex];
				if ((UnityEngine.Object)(material2) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_413_7;
			__obf_state_413_3:
				if (materialIndex >= array.Length)
				{
					return;
				}
				goto __obf_state_413_4;
			__obf_state_413_2:
				if (materialIndex >= 0)
				{
					goto __obf_state_413_3;
				}
				return;
			__obf_state_413_5:
				array = ((Renderer)(renderer)).sharedMaterials;
				if (array != null)
				{
					goto __obf_state_413_2;
				}
				return;
			__obf_state_413_7:
				if (Application.isPlaying)
				{
					goto __obf_state_413_1;
				}
				goto IL_013e;
			__obf_state_413_default:
				if (!(UnityEngine.Object)(_instanceMaterial) != (UnityEngine.Object)(null))
				{
					goto __obf_state_413_8;
				}
				return;
			__obf_state_413_0:
				{
					Material material = new Material(material2);
					((UnityEngine.Object)(material)).name = (string)(ZString.Format((string)("{0} (Cutscene Bundle Instance)"), (string)(((UnityEngine.Object)(material2)).name)));
					array[materialIndex] = material;
					((Renderer)(renderer)).sharedMaterials = (array);
					_instancedRenderer = renderer;
					_origSharedMaterial = material2;
					_instanceMaterial = material;
					return;
				}
			IL_013e:
				goto __obf_state_413_0;


		}

		private void ReleaseMaterialBinding()
		{
			int num = 16;
			Material[] array = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (materialIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_0055;
				case 11:
					if ((UnityEngine.Object)(array[materialIndex]) == (UnityEngine.Object)(_instanceMaterial))
					{
						num = 6;
						break;
					}
					goto IL_0055;
				case 12:
					if ((UnityEngine.Object)(_instanceMaterial) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0249;
				case 10:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_instanceMaterial));
					goto IL_0249;
				case 0:
					((Renderer)(_mpbRenderer)).SetPropertyBlock((MaterialPropertyBlock)(_origMpb), (materialIndex));
					goto IL_0182;
				case 2:
					_useMpb = (byte)(0) != 0;
					_mpb = null;
					_origMpb = null;
					_mpbRenderer = null;
					_mpbSourceMaterial = null;
					return;
				case 4:
					if (!(UnityEngine.Object)(_instancedRenderer) == (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_005d;
				case 13:
					if ((UnityEngine.Object)(_mpbRenderer) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0182;
				default:
					num = (_useMpb ? 13 : 4);
					break;
				case 5:
					array = ((Renderer)(_instancedRenderer)).sharedMaterials;
					if (array != null)
					{
						num = 7;
						break;
					}
					goto IL_0055;
				case 6:
					array[materialIndex] = _origSharedMaterial;
					((Renderer)(_instancedRenderer)).sharedMaterials = (array);
					goto IL_0055;
				case 14:
					if (!(UnityEngine.Object)(_origSharedMaterial) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_005d;
				case 8:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(_instanceMaterial));
					goto IL_0249;
				case 15:
					num = (Application.isPlaying ? 10 : 8);
					break;
				case 1:
					if (materialIndex < array.Length)
					{
						num = 11;
						break;
					}
					goto IL_0055;
				case 9:
					_instanceMaterial = null;
					return;
				case 3:
					{
						_instanceMaterial = null;
						_origSharedMaterial = null;
						_instancedRenderer = null;
						return;
					}
					IL_0182:
					num = 2;
					break;
					IL_0249:
					num = 3;
					break;
					IL_0055:
					num = 12;
					break;
					IL_005d:
					num = 9;
					break;
				}
			}
		}

		private void CacheNonMaterial()
		{
			int num = 5;
			GameObject gameObject = default;
			int num2 = default;
			Transform[] array = default;
			Renderer renderer = default;
			Transform[] array2 = default;
			while (true)
			{
				Transform[] array3;
				switch (num)
				{
				case 6:
					_ = stitchSeamsEnabled;
					goto IL_00cb;
				case 1:
					origLayerCached = (byte)(1) != 0;
					return;
				case 11:
					if (staticShadowCasterEnabled)
					{
						num = 12;
						break;
					}
					goto IL_01f4;
				case 0:
					array3 = new Transform[1];
					array3[ExprUtility.Multiply((-1691519837), (0))] = ((GameObject)(gameObject)).transform;
					goto IL_034a;
				case 2:
					num = ((num2 < array.Length) ? 3 : 1);
					break;
				case 9:
					gameObject = SubObjectClipUtil.GetTargetGameObject((Slate.IDirectable)(this));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					return;
				case 16:
					if (receiveShadowsEnabled)
					{
						num = 8;
						break;
					}
					goto IL_01c4;
				case 3:
					origLayerValues[num2] = ((GameObject)(((UnityEngine.Component)(array[num2])).gameObject)).layer;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01ac;
				case 8:
					origReceiveShadows = ((Renderer)(renderer)).receiveShadows;
					origReceiveShadowsCached = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_01c4;
				case 15:
					if (layerEnabled)
					{
						num = 9;
						break;
					}
					return;
				case 10:
					origShadowCastingMode = ((Renderer)(renderer)).shadowCastingMode;
					origShadowCastingModeCached = (byte)(1) != 0;
					goto IL_0200;
				default:
				{
					int num3 = 0;
					bool flag = (byte)num3 != 0;
					origStaticShadowCasterCached = (byte)num3 != 0;
					origShadowCastingModeCached = flag;
					int num4 = 0;
					flag = (byte)num4 != 0;
					origStitchSeamsCached = (byte)num4 != 0;
					origReceiveShadowsCached = flag;
					origLayerCached = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					renderer = SubObjectClipUtil.GetTargetRenderer((Slate.IDirectable)(this));
					if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_00cb;
				}
				case 7:
					array3 = ((GameObject)(gameObject)).GetComponentsInChildren<Transform>((((byte)(1))) != 0);
					goto IL_034a;
				case 13:
					num = (layerRecursive ? 7 : 0);
					break;
				case 14:
					if (shadowCastingModeEnabled)
					{
						num = 10;
						break;
					}
					goto IL_0200;
				case 4:
					array = (origLayerTransforms = array2);
					origLayerValues = new int[array.Length];
					num2 = 0;
					goto IL_01ac;
				case 12:
					{
						origStaticShadowCaster = ((Renderer)(renderer)).staticShadowCaster;
						origStaticShadowCasterCached = (byte)(1) != 0;
						goto IL_01f4;
					}
					IL_034a:
					array2 = array3;
					num = 4;
					break;
					IL_0200:
					num = 11;
					break;
					IL_01ac:
					num = 2;
					break;
					IL_00cb:
					num = 15;
					break;
					IL_01c4:
					num = 6;
					break;
					IL_01f4:
					num = 16;
					break;
				}
			}
		}

		private void ApplyAll()
		{
			((AnimateSubObjectBundle)(this)).ApplyAnimatedSlots();
			((AnimateSubObjectBundle)(this)).ApplyNonAnimatedMaterial();
			((AnimateSubObjectBundle)(this)).ApplyRendererFields();
			((AnimateSubObjectBundle)(this)).ApplyLayer();
		}

		private void ApplyAnimatedSlots()
		{
			Material instanceMaterial = default;
						goto __obf_state_414_default;
			__obf_state_414_default:
				if (_useMpb)
				{
					goto __obf_state_414_5;
				}
				goto IL_0040;
			__obf_state_414_4:
				{
					Material mpbSourceMaterial = _mpbSourceMaterial;
					AnimateSubObjectBundle.ApplyColorMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((color1Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(color1Property), (color1Value));
					AnimateSubObjectBundle.ApplyColorMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((color2Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(color2Property), (color2Value));
					AnimateSubObjectBundle.ApplyColorMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((color3Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(color3Property), (color3Value));
					AnimateSubObjectBundle.ApplyColorMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((color4Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(color4Property), (color4Value));
					AnimateSubObjectBundle.ApplyFloatMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((float1Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float1Property), (float1Value));
					AnimateSubObjectBundle.ApplyFloatMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((float2Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float2Property), (float2Value));
					AnimateSubObjectBundle.ApplyFloatMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((float3Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float3Property), (float3Value));
					AnimateSubObjectBundle.ApplyFloatMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((float4Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float4Property), (float4Value));
					AnimateSubObjectBundle.ApplyFloatMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((float5Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float5Property), (float5Value));
					AnimateSubObjectBundle.ApplyFloatMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((float6Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float6Property), (float6Value));
					AnimateSubObjectBundle.ApplyFloatMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((float7Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float7Property), (float7Value));
					AnimateSubObjectBundle.ApplyFloatMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((float8Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float8Property), (float8Value));
					AnimateSubObjectBundle.ApplyVectorMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((vec1Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(vec1Property), (vec1Value));
					AnimateSubObjectBundle.ApplyVectorMpb((MaterialPropertyBlock)(_mpb), (Material)(mpbSourceMaterial), ((vec2Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(vec2Property), (vec2Value));
					((Renderer)(_mpbRenderer)).SetPropertyBlock((MaterialPropertyBlock)(_mpb), (materialIndex));
					return;
				}
			__obf_state_414_5:
				if ((UnityEngine.Object)(_mpbRenderer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_414_2;
				}
				goto IL_0040;
			__obf_state_414_2:
				if (_mpb != null)
				{
					goto __obf_state_414_4;
				}
				goto IL_0040;
			__obf_state_414_1:
				instanceMaterial = _instanceMaterial;
				if (!(UnityEngine.Object)(instanceMaterial) == (UnityEngine.Object)(null))
				{
					goto __obf_state_414_0;
				}
				return;
			__obf_state_414_0:
				{
					AnimateSubObjectBundle.ApplyColor((Material)(instanceMaterial), ((color1Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(color1Property), (color1Value));
					AnimateSubObjectBundle.ApplyColor((Material)(instanceMaterial), ((color2Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(color2Property), (color2Value));
					AnimateSubObjectBundle.ApplyColor((Material)(instanceMaterial), ((color3Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(color3Property), (color3Value));
					AnimateSubObjectBundle.ApplyColor((Material)(instanceMaterial), ((color4Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(color4Property), (color4Value));
					AnimateSubObjectBundle.ApplyFloat((Material)(instanceMaterial), ((float1Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float1Property), (float1Value));
					AnimateSubObjectBundle.ApplyFloat((Material)(instanceMaterial), ((float2Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float2Property), (float2Value));
					AnimateSubObjectBundle.ApplyFloat((Material)(instanceMaterial), ((float3Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float3Property), (float3Value));
					AnimateSubObjectBundle.ApplyFloat((Material)(instanceMaterial), ((float4Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float4Property), (float4Value));
					AnimateSubObjectBundle.ApplyFloat((Material)(instanceMaterial), ((float5Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float5Property), (float5Value));
					AnimateSubObjectBundle.ApplyFloat((Material)(instanceMaterial), ((float6Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float6Property), (float6Value));
					AnimateSubObjectBundle.ApplyFloat((Material)(instanceMaterial), ((float7Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float7Property), (float7Value));
					AnimateSubObjectBundle.ApplyFloat((Material)(instanceMaterial), ((float8Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(float8Property), (float8Value));
					AnimateSubObjectBundle.ApplyVector((Material)(instanceMaterial), ((vec1Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(vec1Property), (vec1Value));
					AnimateSubObjectBundle.ApplyVector((Material)(instanceMaterial), ((vec2Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(vec2Property), (vec2Value));
					return;
				}
			IL_0040:
				goto __obf_state_414_1;


		}

		private void ApplyNonAnimatedMaterial()
		{
			Material instanceMaterial = default;
						goto __obf_state_415_default;
			__obf_state_415_5:
				if (doubleSidedGIEnabled)
				{
					goto __obf_state_415_0;
				}
				return;
			__obf_state_415_1:
				AnimateSubObjectBundle.ApplyKeyword((Material)(instanceMaterial), ((kw1Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(kw1Keyword), ((kw1ValueOn ? ((byte)1) : ((byte)0))) != 0);
				AnimateSubObjectBundle.ApplyKeyword((Material)(instanceMaterial), ((kw2Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(kw2Keyword), ((kw2ValueOn ? ((byte)1) : ((byte)0))) != 0);
				AnimateSubObjectBundle.ApplyKeyword((Material)(instanceMaterial), ((kw3Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(kw3Keyword), ((kw3ValueOn ? ((byte)1) : ((byte)0))) != 0);
				AnimateSubObjectBundle.ApplyKeyword((Material)(instanceMaterial), ((kw4Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(kw4Keyword), ((kw4ValueOn ? ((byte)1) : ((byte)0))) != 0);
				AnimateSubObjectBundle.ApplyInt((Material)(instanceMaterial), ((int1Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(int1Property), (int1Value));
				AnimateSubObjectBundle.ApplyInt((Material)(instanceMaterial), ((int2Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(int2Property), (int2Value));
				AnimateSubObjectBundle.ApplyInt((Material)(instanceMaterial), ((int3Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(int3Property), (int3Value));
				AnimateSubObjectBundle.ApplyInt((Material)(instanceMaterial), ((int4Enabled ? ((byte)1) : ((byte)0))) != 0, (string)(int4Property), (int4Value));
				if (renderQueueEnabled)
				{
					goto __obf_state_415_3;
				}
				goto IL_0160;
			__obf_state_415_3:
				((Material)(instanceMaterial)).renderQueue = (renderQueueValue);
				goto IL_0160;
			__obf_state_415_0:
				((Material)(instanceMaterial)).doubleSidedGI = ((doubleSidedGIValue ? ((byte)1) : ((byte)0))) != 0;
				return;
			__obf_state_415_default:
				instanceMaterial = _instanceMaterial;
				if ((UnityEngine.Object)(instanceMaterial) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_415_1;
			__obf_state_415_6:
				if (enableInstancingEnabled)
				{
					goto __obf_state_415_2;
				}
				goto IL_012f;
			__obf_state_415_2:
				{
					((Material)(instanceMaterial)).enableInstancing = ((enableInstancingValue ? ((byte)1) : ((byte)0))) != 0;
					goto IL_012f;
				}
			IL_012f:
				goto __obf_state_415_5;
			IL_0160:
				goto __obf_state_415_6;


		}

		private void ApplyRendererFields()
		{
			int num = 7;
			Renderer renderer = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (shadowCastingModeEnabled)
					{
						num = 4;
						continue;
					}
					goto IL_006d;
				case 6:
					if (receiveShadowsEnabled)
					{
						num = 1;
						continue;
					}
					goto IL_0031;
				case 4:
					((Renderer)(renderer)).shadowCastingMode = (ShadowCastingMode)((int)shadowCastingMode);
					goto IL_006d;
				case 0:
					((Renderer)(renderer)).staticShadowCaster = ((staticShadowCasterValue ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00c7;
				case 5:
					if (staticShadowCasterEnabled)
					{
						num = 0;
						continue;
					}
					goto IL_00c7;
				case 1:
					((Renderer)(renderer)).receiveShadows = ((receiveShadowsValue ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0031;
				case 3:
					{
						_ = stitchSeamsEnabled;
						return;
					}
					IL_0031:
					num = 3;
					continue;
					IL_00c7:
					num = 6;
					continue;
					IL_006d:
					num = 5;
					continue;
				}
				renderer = SubObjectClipUtil.GetTargetRenderer((Slate.IDirectable)(this));
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void ApplyLayer()
		{
			int num = 5;
			int num2 = default;
			Transform[] array = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += 1;
					goto IL_00df;
				case 0:
					array = ((GameObject)(gameObject)).GetComponentsInChildren<Transform>((((byte)(1))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00df;
				case 2:
					gameObject = SubObjectClipUtil.GetTargetGameObject((Slate.IDirectable)(this));
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 6:
					if (num2 < array.Length)
					{
						num = 4;
						break;
					}
					return;
				case 8:
					((GameObject)(((UnityEngine.Component)(array[num2])).gameObject)).layer = (targetLayer);
					goto IL_011f;
				case 3:
					num = (layerRecursive ? 0 : 7);
					break;
				case 4:
					if ((UnityEngine.Object)(array[num2]) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_011f;
				default:
					if (layerEnabled)
					{
						num = 2;
						break;
					}
					return;
				case 7:
					{
						((GameObject)(gameObject)).layer = (targetLayer);
						return;
					}
					IL_00df:
					num = 6;
					break;
					IL_011f:
					num = 1;
					break;
				}
			}
		}

		private static void ApplyColor(Material mat, bool enabled, string propertyName, Color value)
		{
			if (!enabled)
			{
				return;
			}
						goto __obf_state_416_default;
			__obf_state_416_2:
				if (!((Material)(mat)).HasProperty((string)(propertyName)))
				{
					return;
				}
				goto __obf_state_416_3;
			__obf_state_416_default:
				if ((UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_416_0;
			__obf_state_416_0:
				if (!string.IsNullOrEmpty(propertyName))
				{
					goto __obf_state_416_2;
				}
				return;
			__obf_state_416_3:
				((Material)(mat)).SetColor((string)(propertyName), (value));
				return;


		}

		private static void ApplyFloat(Material mat, bool enabled, string propertyName, float value)
		{
			if (!enabled)
			{
				return;
			}
						goto __obf_state_417_default;
			__obf_state_417_1:
				if (!((Material)(mat)).HasProperty((string)(propertyName)))
				{
					return;
				}
				goto __obf_state_417_0;
			__obf_state_417_default:
				if ((UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_417_3;
			__obf_state_417_3:
				if (string.IsNullOrEmpty(propertyName))
				{
					return;
				}
				goto __obf_state_417_1;
			__obf_state_417_0:
				((Material)(mat)).SetFloat((string)(propertyName), (value));
				return;


		}

		private static void ApplyVector(Material mat, bool enabled, string propertyName, Vector4 value)
		{
			if (!enabled)
			{
				return;
			}
						goto __obf_state_418_default;
			__obf_state_418_default:
				if ((UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_418_1;
			__obf_state_418_3:
				if (!((Material)(mat)).HasProperty((string)(propertyName)))
				{
					return;
				}
				goto __obf_state_418_0;
			__obf_state_418_1:
				if (!string.IsNullOrEmpty(propertyName))
				{
					goto __obf_state_418_3;
				}
				return;
			__obf_state_418_0:
				((Material)(mat)).SetVector((string)(propertyName), (value));
				return;


		}

		private static void ApplyInt(Material mat, bool enabled, string propertyName, int value)
		{
			if (!enabled)
			{
				return;
			}
						goto __obf_state_419_default;
			__obf_state_419_default:
				if (!(UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
				{
					goto __obf_state_419_3;
				}
				return;
			__obf_state_419_3:
				if (!string.IsNullOrEmpty(propertyName))
				{
					goto __obf_state_419_0;
				}
				return;
			__obf_state_419_0:
				if (((Material)(mat)).HasProperty((string)(propertyName)))
				{
					goto __obf_state_419_2;
				}
				return;
			__obf_state_419_2:
				((Material)(mat)).SetInt((string)(propertyName), (value));
				return;


		}

		private static void ApplyKeyword(Material mat, bool enabled, string keyword, bool on)
		{
			if (!enabled)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (string.IsNullOrEmpty(keyword))
					{
						return;
					}
					num = (on ? 0 : 2);
					break;
				case 0:
					((Material)(mat)).EnableKeyword((string)(keyword));
					return;
				default:
					if (!(UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					((Material)(mat)).DisableKeyword((string)(keyword));
					return;
				}
			}
		}

		private static void ApplyColorMpb(MaterialPropertyBlock mpb, Material src, bool enabled, string propertyName, Color value)
		{
			if (!enabled)
			{
				return;
			}
						goto __obf_state_420_default;
			__obf_state_420_3:
				if ((UnityEngine.Object)(src) != (UnityEngine.Object)(null))
				{
					goto __obf_state_420_0;
				}
				goto IL_0028;
			__obf_state_420_default:
				if (string.IsNullOrEmpty(propertyName))
				{
					return;
				}
				goto __obf_state_420_3;
			__obf_state_420_0:
				if (!((Material)(src)).HasProperty((string)(propertyName)))
				{
					return;
				}
				goto IL_0028;
			__obf_state_420_2:
				{
					((MaterialPropertyBlock)(mpb)).SetColor((string)(propertyName), (value));
					return;
				}
			IL_0028:
				goto __obf_state_420_2;


		}

		private static void ApplyFloatMpb(MaterialPropertyBlock mpb, Material src, bool enabled, string propertyName, float value)
		{
			if (!enabled)
			{
				return;
			}
						goto __obf_state_421_default;
			__obf_state_421_3:
				if ((UnityEngine.Object)(src) != (UnityEngine.Object)(null))
				{
					goto __obf_state_421_1;
				}
				goto IL_0032;
			__obf_state_421_default:
				if (!string.IsNullOrEmpty(propertyName))
				{
					goto __obf_state_421_3;
				}
				return;
			__obf_state_421_1:
				if (!((Material)(src)).HasProperty((string)(propertyName)))
				{
					return;
				}
				goto IL_0032;
			__obf_state_421_0:
				{
					((MaterialPropertyBlock)(mpb)).SetFloat((string)(propertyName), (value));
					return;
				}
			IL_0032:
				goto __obf_state_421_0;


		}

		private static void ApplyVectorMpb(MaterialPropertyBlock mpb, Material src, bool enabled, string propertyName, Vector4 value)
		{
			if (!enabled)
			{
				return;
			}
						goto __obf_state_422_default;
			__obf_state_422_default:
				if (string.IsNullOrEmpty(propertyName))
				{
					return;
				}
				goto __obf_state_422_1;
			__obf_state_422_0:
				if (!((Material)(src)).HasProperty((string)(propertyName)))
				{
					return;
				}
				goto IL_0049;
			__obf_state_422_1:
				if ((UnityEngine.Object)(src) != (UnityEngine.Object)(null))
				{
					goto __obf_state_422_0;
				}
				goto IL_0049;
			__obf_state_422_2:
				{
					((MaterialPropertyBlock)(mpb)).SetVector((string)(propertyName), (value));
					return;
				}
			IL_0049:
				goto __obf_state_422_2;


		}

		private void RestoreAll()
		{
			int num2 = default;
			Renderer renderer = default;
			Transform transform = default;
						goto __obf_state_423_default;
			__obf_state_423_6:
				if (origStaticShadowCasterCached)
				{
					goto __obf_state_423_11;
				}
				goto IL_0114;
			__obf_state_423_9:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00fe;
			__obf_state_423_5:
				if (origReceiveShadowsCached)
				{
					goto __obf_state_423_8;
				}
				goto IL_01b0;
			__obf_state_423_15:
				_ = origStitchSeamsCached;
				goto IL_01e7;
			__obf_state_423_3:
				if (num2 < origLayerTransforms.Length)
				{
					goto __obf_state_423_1;
				}
				goto IL_00c7;
			__obf_state_423_default:
				renderer = SubObjectClipUtil.GetTargetRenderer((Slate.IDirectable)(this));
				if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_423_0;
				}
				goto IL_01e7;
			__obf_state_423_13:
				((GameObject)(((UnityEngine.Component)(transform)).gameObject)).layer = (origLayerValues[num2]);
				goto IL_0179;
			__obf_state_423_7:
				((Renderer)(renderer)).shadowCastingMode = (ShadowCastingMode)((int)origShadowCastingMode);
				goto IL_0195;
			__obf_state_423_0:
				if (origShadowCastingModeCached)
				{
					goto __obf_state_423_7;
				}
				goto IL_0195;
			__obf_state_423_10:
				if (origLayerCached)
				{
					goto __obf_state_423_2;
				}
				goto IL_00c7;
			__obf_state_423_14:
				num2 = 0;
				goto IL_00fe;
			__obf_state_423_2:
				if (origLayerTransforms != null)
				{
					goto __obf_state_423_14;
				}
				goto IL_00c7;
			__obf_state_423_8:
				((Renderer)(renderer)).receiveShadows = ((origReceiveShadows ? ((byte)1) : ((byte)0))) != 0;
				goto IL_01b0;
			__obf_state_423_1:
				transform = origLayerTransforms[num2];
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_423_13;
				}
				goto IL_0179;
			__obf_state_423_11:
				((Renderer)(renderer)).staticShadowCaster = ((origStaticShadowCaster ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0114;
			__obf_state_423_4:
				{
					((AnimateSubObjectBundle)(this)).ReleaseMaterialBinding();
					return;
				}
			IL_0114:
				goto __obf_state_423_5;
			IL_01b0:
				goto __obf_state_423_15;
			IL_0195:
				goto __obf_state_423_6;
			IL_0179:
				goto __obf_state_423_9;
			IL_00fe:
				goto __obf_state_423_3;
			IL_00c7:
				goto __obf_state_423_4;
			IL_01e7:
				goto __obf_state_423_10;


		}

		private IEnumerable<ValueDropdownItem> GetColorOptions()
		{
			return ((AnimateSubObjectBundle)(this)).GetShaderPropertyOptions((System.Type)(typeof(Color)));
		}

		private IEnumerable<ValueDropdownItem> GetFloatOptions()
		{
			return ((AnimateSubObjectBundle)(this)).GetShaderPropertyOptions((System.Type)(typeof(float)));
		}

		private IEnumerable<ValueDropdownItem> GetVectorOptions()
		{
			return ((AnimateSubObjectBundle)(this)).GetShaderPropertyOptions((System.Type)(typeof(Vector4)));
		}

		private IEnumerable<ValueDropdownItem> GetShaderPropertyOptions(System.Type propertyType)
		{
			return Enumerable.Empty<ValueDropdownItem>();
		}
	}
}
