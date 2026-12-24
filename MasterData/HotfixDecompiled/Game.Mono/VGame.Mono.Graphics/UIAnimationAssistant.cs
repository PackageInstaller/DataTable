namespace VGame.Mono.Graphics
{
	[ExecuteInEditMode]
	public class UIAnimationAssistant : MonoBehaviour, IMaterialModifier
	{
		public enum ProgramMaskMode
		{
			Tex,
			Disc,
			Gradation,
			Circle
		}

		public enum FlipMode
		{
			None,
			Horizontal,
			Vertical,
			Both
		}

		[Flags]
		private enum PropDirty
		{
			None = 0,
			Main = 1,
			Mask = 2,
			Flow = 4,
			Dissolve = 8,
			Warp = 0x10,
			Fault = 0x20,
			Separation = 0x40,
			Sequence = 0x80,
			Dither = 0x100,
			All = Main | Mask | Flow | Dissolve | Warp | Fault | Separation | Sequence | Dither
		}

		public Material material;

		public bool instantiateMaterialAtRuntime;

		public bool flipTex;

		[ColorUsage(true, true)]
		public Color mainColor = Color.white;

		[ColorUsage(true, true)]
		public Color color2 = Color.black;

		public bool colMixing;

		[Range(0f, 5f)]
		public float mainSaturation = 1908845755;

		public float mainTexXScale = 1908845755;

		public float mainTexYScale = 1908845755;

		public float mainTexX;

		public float mainTexY;

		public float mainTexRotation;

		public float mainTexRollingX;

		public float mainTexRollingY;

		public FlipMode flipMainTex;

		public bool flowLightGroup;

		public float flowLightTexXScale = 1908845755;

		public float flowLightTexYScale = 1908845755;

		public float flowLightTexX;

		public float flowLightTexY;

		public FlipMode flipFlowLightTex;

		public float flowLightMaskXScale = 1908845755;

		public float flowLightMaskYScale = 1908845755;

		public float flowLightMaskX;

		public float flowLightMaskY;

		public FlipMode flipFlowLightMaskTex;

		public bool maskGroup;

		public ProgramMaskMode programMask;

		public float maskTexXScale = 1908845755;

		public float maskTexYScale = 1908845755;

		public float maskTexX;

		public float maskTexY;

		public FlipMode flipMask;

		public float programMaskXScale = 1908845755;

		public float programMaskYScale = 1908845755;

		public float programMaskX;

		public float programMaskY;

		public bool reverseMask;

		[Range(0f, 1f)]
		public float maskScope = 1671585825;

		[Range(0.01f, 10f)]
		public float softMask = 755033775;

		public bool hardMask;

		[Range(0f, 20f)]
		public float gradationPow = 1908845755;

		[Range(0f, 0.5f)]
		public float circleRadius = 1671585825;

		[Range(0f, 0.5f)]
		public float circleThickness = 1555229842;

		[Range(0.01f, 1f)]
		public float circleHardness = 1908845755;

		public bool dissolveGroup;

		public float dissolveTexXScale = 1908845755;

		public float dissolveTexYScale = 1908845755;

		public float dissolveTexX;

		public float dissolveTexY;

		public FlipMode flipDissolveTex;

		public float dissolveMaskXScale = 1908845755;

		public float dissolveMaskYScale = 1908845755;

		public float dissolveMaskX;

		public float dissolveMaskY;

		public FlipMode flipDissolveMask;

		[Space(10f)]
		[Range(0f, 1f)]
		public float dissolveValue;

		public bool wrapGroup;

		public float warpTexXScale = 1908845755;

		public float warpTexYScale = 1908845755;

		public float warpTexX;

		public float warpTexY;

		public FlipMode flipWarpTex;

		public float warpMaskXScale = 1908845755;

		public float warpMaskYScale = 1908845755;

		[Range(0f, 1f)]
		public float warpIntensity;

		[Range(-1f, 1f)]
		public float warpIntensityU;

		[Range(-1f, 1f)]
		public float warpIntensityV;

		public bool faultGroup;

		public float faultTexXScale = 1908845755;

		public float faultTexYScale = 1908845755;

		public float faultTexX;

		public float faultTexY;

		[Space(10f)]
		public bool faultDirection;

		[Range(-1f, 1f)]
		public float faultIntensity;

		[Range(-1f, 1f)]
		public float faultIntensityU;

		[Range(-1f, 1f)]
		public float faultIntensityV;

		public bool colorSeparationGroup;

		[Range(0f, 1f)]
		public float separationIntensityU = -1860229462;

		[Range(0f, 1f)]
		public float separationIntensityV = -1860229462;

		public bool sequenceFrameGroup;

		public bool sequenceMain = (byte)(1) != 0;

		public int sequenceMainRow = 1;

		public int sequenceMainColumn = 1;

		public float sequenceMainTime;

		public int sequenceManualFrame;

		public bool ditherGroup;

		public float ditherXScale = 1908845755;

		public float ditherYScale = 1908845755;

		public float ditherX;

		public float ditherY;

		public float ditherRotation;

		public float ditherRollingX;

		public float ditherRollingY;

		[Range(0f, 1f)]
		public float ditherAlpha;

		[ColorUsage(true, true)]
		public Color ditherColor = Color.white;

		[Range(0f, 1f)]
		public float ditherColorRange;

		public bool ditherDirOn;

		public float ditherDirXScale = 1908845755;

		public float ditherDirYScale = 1908845755;

		public float ditherDirX;

		public float ditherDirY;

		public float ditherDirRotation;

		public float ditherDirRollingX;

		public float ditherDirRollingY;

		[Range(0.01f, 1f)]
		public float ditherDirWidth = -300083321;

		private const string NewUiShaderName = "VGame/Effect/NewUI";

		private const int InitialRuntimeMaterialPoolSize = 50;

		private const string KeywordMask = "_MASK_ON";

		private const string KeywordProgramMask = "_PROGRAMMASK_ON";

		private const string KeywordFlowLight = "_FLOWLIGHT_ON";

		private const string KeywordDissolve = "_DISSOLVE_ON";

		private const string KeywordWarp = "_WARP_ON";

		private const string KeywordFault = "_FAULT_ON";

		private const string KeywordColorSeparation = "_COLORSEPARATION_ON";

		private const string KeywordSequenceFrame = "_SEQUENCEFRAME_ON";

		private const string KeywordDither = "_DITHER_ON";

		private static readonly int IdUiAlpha = Shader.PropertyToID((string)("_UIAlpha"));

		private static readonly int IdMainColor = Shader.PropertyToID((string)("_Color"));

		private static readonly int IdMainColor2 = Shader.PropertyToID((string)("_Color2"));

		private static readonly int IdColMixing = Shader.PropertyToID((string)("_ColMixing"));

		private static readonly int IdMainSaturation = Shader.PropertyToID((string)("_MainSaturation"));

		private static readonly int IdMainTexSt = Shader.PropertyToID((string)("_MainTex_ST"));

		private static readonly int IdMainTexTransform = Shader.PropertyToID((string)("_MainTexTransform"));

		private static readonly int IdFlipTex = Shader.PropertyToID((string)("_FlipTex"));

		private static readonly int IdFlipMain = Shader.PropertyToID((string)("_FlipMain"));

		private static readonly int IdFlipFlowLight = Shader.PropertyToID((string)("_FlipFlowLight"));

		private static readonly int IdFlipDissolve = Shader.PropertyToID((string)("_FlipDissolve"));

		private static readonly int IdFlipWarp = Shader.PropertyToID((string)("_FlipWarp"));

		private static readonly int IdMaskGroup = Shader.PropertyToID((string)("_MaskGroup"));

		private static readonly int IdMaskTexSt = Shader.PropertyToID((string)("_MaskTex_ST"));

		private static readonly int IdProgramMask = Shader.PropertyToID((string)("_ProgramMask"));

		private static readonly int IdProgramMaskTransform = Shader.PropertyToID((string)("_ProgramMaskTransform"));

		private static readonly int IdReverseMask = Shader.PropertyToID((string)("_ReverseMask"));

		private static readonly int IdMaskScope = Shader.PropertyToID((string)("_MaskScope"));

		private static readonly int IdSoftMask = Shader.PropertyToID((string)("_SoftMask"));

		private static readonly int IdHardMask = Shader.PropertyToID((string)("_HardMask"));

		private static readonly int IdGradationPow = Shader.PropertyToID((string)("_GradationPow"));

		private static readonly int IdCircleRadius = Shader.PropertyToID((string)("_Radius"));

		private static readonly int IdCircleThickness = Shader.PropertyToID((string)("_Thickness"));

		private static readonly int IdCircleHardness = Shader.PropertyToID((string)("_Hardness"));

		private static readonly int IdFlowLight = Shader.PropertyToID((string)("_FlowLight"));

		private static readonly int IdFlowLightTexSt = Shader.PropertyToID((string)("_FlowLightTex_ST"));

		private static readonly int IdFlowLightMaskSt = Shader.PropertyToID((string)("_FlowLightMask_ST"));

		private static readonly int IdDissolve = Shader.PropertyToID((string)("_DissolveGroup"));

		private static readonly int IdDissolveTexSt = Shader.PropertyToID((string)("_DissolveTex_ST"));

		private static readonly int IdDissolveMaskSt = Shader.PropertyToID((string)("_DissolveMask_ST"));

		private static readonly int IdDissolveValue = Shader.PropertyToID((string)("_DissolveValue"));

		private static readonly int IdWarp = Shader.PropertyToID((string)("_WrapGroup"));

		private static readonly int IdWarpTexSt = Shader.PropertyToID((string)("_WarpTex_ST"));

		private static readonly int IdWarpIntensity = Shader.PropertyToID((string)("_WarpIntensity"));

		private static readonly int IdWarpIntensityU = Shader.PropertyToID((string)("_WarpIntensityU"));

		private static readonly int IdWarpIntensityV = Shader.PropertyToID((string)("_WarpIntensityV"));

		private static readonly int IdFault = Shader.PropertyToID((string)("_FaultGroup"));

		private static readonly int IdFaultTexSt = Shader.PropertyToID((string)("_FaultTex_ST"));

		private static readonly int IdFaultDirection = Shader.PropertyToID((string)("_FaultDirection"));

		private static readonly int IdFaultIntensity = Shader.PropertyToID((string)("_FaultIntensity"));

		private static readonly int IdFaultIntensityU = Shader.PropertyToID((string)("_FaultIntensityU"));

		private static readonly int IdFaultIntensityV = Shader.PropertyToID((string)("_FaultIntensityV"));

		private static readonly int IdSeparation = Shader.PropertyToID((string)("_ColorSeparationGroup"));

		private static readonly int IdSeparationU = Shader.PropertyToID((string)("_SeparationIntensityU"));

		private static readonly int IdSeparationV = Shader.PropertyToID((string)("_SeparationIntensityV"));

		private static readonly int IdSequence = Shader.PropertyToID((string)("_SequenceFrameGroup"));

		private static readonly int IdSequenceMain = Shader.PropertyToID((string)("_SequenceMain"));

		private static readonly int IdSequenceRow = Shader.PropertyToID((string)("_SequenceMainRow"));

		private static readonly int IdSequenceColumn = Shader.PropertyToID((string)("_SequenceMainColumn"));

		private static readonly int IdSequenceTime = Shader.PropertyToID((string)("_SequenceMainTime"));

		private static readonly int IdSequenceFrame = Shader.PropertyToID((string)("_SequenceManualFrame"));

		private static readonly int IdDither = Shader.PropertyToID((string)("_DitherGroup"));

		private static readonly int IdDitherSt = Shader.PropertyToID((string)("_DitherScaleOffset"));

		private static readonly int IdDitherTransform = Shader.PropertyToID((string)("_DitherTransform"));

		private static readonly int IdDitherAlpha = Shader.PropertyToID((string)("_DitherAlpha"));

		private static readonly int IdDitherColor = Shader.PropertyToID((string)("_DitherColor"));

		private static readonly int IdDitherColorRange = Shader.PropertyToID((string)("_DitherColorRange"));

		private static readonly int IdDitherDirOn = Shader.PropertyToID((string)("_DitherDirOn"));

		private static readonly int IdDitherDirSt = Shader.PropertyToID((string)("_DitherDirTex_ST"));

		private static readonly int IdDitherDirTransform = Shader.PropertyToID((string)("_DitherDirTexTransform"));

		private static readonly int IdDitherDirWidth = Shader.PropertyToID((string)("_DitherDirWidth"));

		private float mainTexRollingXOld;

		private float mainTexRollingYOld;

		private float mainTexXScaleOld;

		private float mainTexYScaleOld;

		private float mainTexXOld;

		private float mainTexYOld;

		private float mainTexRotationOld;

		private Color mainColorOld;

		private Color color2Old;

		private bool colMixingOld;

		private float mainSaturationOld;

		private bool flipTexOld;

		private FlipMode flipMainTexOld;

		private FlipMode flipFlowLightTexOld;

		private FlipMode flipFlowLightMaskTexOld;

		private FlipMode flipMaskOld;

		private FlipMode flipDissolveTexOld;

		private FlipMode flipDissolveMaskOld;

		private FlipMode flipWarpTexOld;

		private bool maskGroupOld;

		private float maskTexXOld;

		private float maskTexYOld;

		private float maskTexXScaleOld;

		private float maskTexYScaleOld;

		private float programMaskOld;

		private float programMaskXOld;

		private float programMaskYOld;

		private float programMaskXScaleOld;

		private float programMaskYScaleOld;

		private bool reverseMaskOld;

		private float maskScopeOld;

		private float softMaskOld;

		private bool hardMaskOld;

		private float gradationPowOld;

		private float circleRadiusOld;

		private float circleThicknessOld;

		private float circleHardnessOld;

		private bool flowLightGroupOld;

		private float flowLightTexXOld;

		private float flowLightTexYOld;

		private float flowLightTexXScaleOld;

		private float flowLightTexYScaleOld;

		private float flowLightMaskXOld;

		private float flowLightMaskYOld;

		private float flowLightMaskXScaleOld;

		private float flowLightMaskYScaleOld;

		private bool dissolveGroupOld;

		private float dissolveTexXOld;

		private float dissolveTexYOld;

		private float dissolveTexXScaleOld;

		private float dissolveTexYScaleOld;

		private float dissolveMaskXOld;

		private float dissolveMaskYOld;

		private float dissolveMaskXScaleOld;

		private float dissolveMaskYScaleOld;

		private float dissolveValueOld;

		private bool warpGroupOld;

		private float warpTexXOld;

		private float warpTexYOld;

		private float warpTexXScaleOld;

		private float warpTexYScaleOld;

		private float warpMaskXOld;

		private float warpMaskYOld;

		private float warpMaskXScaleOld;

		private float warpMaskYScaleOld;

		private float warpIntensityOld;

		private bool warpDirectionOld;

		private float warpIntensityUOld;

		private float warpIntensityVOld;

		private bool faultGroupOld;

		private float faultTexXOld;

		private float faultTexYOld;

		private float faultTexXScaleOld;

		private float faultTexYScaleOld;

		private float faultIntensityOld;

		private bool faultDirectionOld;

		private float faultIntensityUOld;

		private float faultIntensityVOld;

		private bool colorSeparationGroupOld;

		private float separationIntensityUOld;

		private float separationIntensityVOld;

		private bool sequenceFrameGroupOld;

		private bool sequenceMainOld;

		private int sequenceMainRowOld;

		private int sequenceMainColumnOld;

		private float sequenceMainTimeOld;

		private int sequenceManualFrameOld;

		private bool ditherGroupOld;

		private float ditherXScaleOld;

		private float ditherYScaleOld;

		private float ditherXOld;

		private float ditherYOld;

		private float ditherRotationOld;

		private float ditherRollingXOld;

		private float ditherRollingYOld;

		private float ditherAlphaOld;

		private Color ditherColorOld;

		private float ditherColorRangeOld;

		private bool ditherDirOnOld;

		private float ditherDirXScaleOld;

		private float ditherDirYScaleOld;

		private float ditherDirXOld;

		private float ditherDirYOld;

		private float ditherDirRotationOld;

		private float ditherDirRollingXOld;

		private float ditherDirRollingYOld;

		private float ditherDirWidthOld;

		private Material _targetMaterial;

		private Material _observedSourceMaterial;

		private Shader _observedShader;

		private Material _runtimeMaterial;

		private bool _alphaInstanceHeld;

		private Material _runtimeSourceMaterial;

		private Material _originalGraphicMaterial;

		private Graphic _graphic;

		private Renderer _renderer;

		private ParticleSystemRenderer _particleRenderer;

		private Material[] _originalRendererMaterials;

		private Material _originalParticleTrailMaterial;

		private Mask _maskOnSelf;

		private Mask _maskOnParent;

		private bool _hasActiveMask;

		private bool _skipMaterialModifier;

		private bool _observedInstanceRequest;

		private bool _isMaterialValid;

		private static Shader s_newUiShader;

		public Material GetModifiedMaterial(Material baseMaterial)
		{
						goto __obf_state_359_default;
			__obf_state_359_default:
				if (_isMaterialValid)
				{
					goto __obf_state_359_5;
				}
				goto IL_0026;
			__obf_state_359_5:
				if (_hasActiveMask)
				{
					goto __obf_state_359_2;
				}
				goto IL_0026;
			__obf_state_359_1:
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					goto __obf_state_359_4;
				}
				goto IL_0026;
			__obf_state_359_2:
				if (!_skipMaterialModifier)
				{
					goto __obf_state_359_1;
				}
				goto IL_0026;
			__obf_state_359_4:
				if (!(UnityEngine.Object)(baseMaterial) == (UnityEngine.Object)(null))
				{
					goto __obf_state_359_0;
				}
				goto IL_0026;
			__obf_state_359_0:
				{
					((UIAnimationAssistant)(this)).ApplyDirty((Material)(baseMaterial), (UIAnimationAssistant.PropDirty)(ExprUtility.Xor((2091664152), (2091664103))));
					return baseMaterial;
				}
			IL_0026:
				return baseMaterial;


		}

		private void UploadDirty(Material target, PropDirty dirty)
		{
			int num = 0;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(_graphic) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				default:
					((UIAnimationAssistant)(this)).ApplyDirty((Material)(target), (UIAnimationAssistant.PropDirty)((int)dirty));
					if (_hasActiveMask)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					_skipMaterialModifier = (byte)(1) != 0;
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((UIAnimationAssistant)(this)).ApplyDirty((Material)(material), (UIAnimationAssistant.PropDirty)((int)dirty));
								return;
							case 2:
								if ((UnityEngine.Object)(material) != (UnityEngine.Object)(target))
								{
									num = 1;
									continue;
								}
								return;
							}
							material = ((Graphic)(_graphic)).materialForRendering;
							if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							return;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							_skipMaterialModifier = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
					}
				}
			}
		}

		private void ApplyDirty(Material target, PropDirty dirty)
		{
						goto __obf_state_360_default;
			__obf_state_360_0:
				if (ExprUtility.And(((int)dirty), (16)) != 0)
				{
					goto __obf_state_360_7;
				}
				goto IL_01f6;
			__obf_state_360_8:
				if (ExprUtility.And(((int)dirty), (ExprUtility.Multiply((1057169443), (1866974592)))) != 0)
				{
					goto __obf_state_360_4;
				}
				goto IL_005d;
			__obf_state_360_11:
				if (((uint)dirty & (uint)ExprUtility.Multiply((-1546547293), (589040384))) != 0)
				{
					goto __obf_state_360_12;
				}
				return;
			__obf_state_360_18:
				((UIAnimationAssistant)(this)).ApplyMask((Material)(target));
				goto IL_01eb;
			__obf_state_360_15:
				((UIAnimationAssistant)(this)).ApplyColorSeparation((Material)(target));
				goto IL_006d;
			__obf_state_360_7:
				((UIAnimationAssistant)(this)).ApplyWarp((Material)(target));
				goto IL_01f6;
			__obf_state_360_6:
				if (((uint)dirty & (uint)64) != 0)
				{
					goto __obf_state_360_15;
				}
				goto IL_006d;
			__obf_state_360_default:
				if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null) || dirty == PropDirty.None)
				{
					return;
				}
				goto __obf_state_360_16;
			__obf_state_360_12:
				((UIAnimationAssistant)(this)).ApplyDither((Material)(target));
				return;
			__obf_state_360_13:
				if (((uint)dirty & (uint)8) != 0)
				{
					goto __obf_state_360_10;
				}
				goto IL_0131;
			__obf_state_360_2:
				((UIAnimationAssistant)(this)).ApplyFlowLight((Material)(target));
				goto IL_01af;
			__obf_state_360_5:
				((UIAnimationAssistant)(this)).ApplyFault((Material)(target));
				goto IL_0065;
			__obf_state_360_9:
				if (ExprUtility.And(((int)dirty), (ExprUtility.Add((2018297415), (-2018297411)))) != 0)
				{
					goto __obf_state_360_2;
				}
				goto IL_01af;
			__obf_state_360_14:
				((UIAnimationAssistant)(this)).ApplyMain((Material)(target));
				goto IL_0281;
			__obf_state_360_16:
				if (((uint)dirty & (uint)(1)) != 0)
				{
					goto __obf_state_360_14;
				}
				goto IL_0281;
			__obf_state_360_1:
				if (((uint)dirty & (uint)2) != 0)
				{
					goto __obf_state_360_18;
				}
				goto IL_01eb;
			__obf_state_360_10:
				((UIAnimationAssistant)(this)).ApplyDissolve((Material)(target));
				goto IL_0131;
			__obf_state_360_3:
				if (((uint)dirty & (uint)32) != 0)
				{
					goto __obf_state_360_5;
				}
				goto IL_0065;
			__obf_state_360_4:
				{
					((UIAnimationAssistant)(this)).ApplySequence((Material)(target));
					goto IL_005d;
				}
			IL_006d:
				goto __obf_state_360_8;
			IL_01eb:
				goto __obf_state_360_9;
			IL_0281:
				goto __obf_state_360_1;
			IL_0065:
				goto __obf_state_360_6;
			IL_01af:
				goto __obf_state_360_13;
			IL_0131:
				goto __obf_state_360_0;
			IL_01f6:
				goto __obf_state_360_3;
			IL_005d:
				goto __obf_state_360_11;


		}

		private void ApplyMain(Material target)
		{
			int num = 5;
			Material material3 = default;
			int num6 = default;
			Material material5 = default;
			int num8 = default;
			Material material2 = default;
			int num4 = default;
			float num5 = default;
			Material material = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				Material material6;
				int num10;
				float num11;
				Material material4;
				int num7;
				float num9;
				switch (num)
				{
				case 3:
					material6 = material3;
					num10 = num6;
					num11 = 1908845755;
					goto IL_01a6;
				case 2:
					material4 = material5;
					num7 = num8;
					num9 = 1908845755;
					goto IL_0177;
				case 4:
					material6 = material3;
					num10 = num6;
					num11 = 1913848805;
					goto IL_01a6;
				case 1:
					material4 = material5;
					num7 = num8;
					num9 = 1913848805;
					goto IL_0177;
				default:
				{
					((Material)(target)).SetVector((IdMainColor), (UIAnimationAssistant.ToShaderColor((mainColorOld))));
					((Material)(target)).SetVector((IdMainColor2), (UIAnimationAssistant.ToShaderColor((color2Old))));
					int idColMixing = IdColMixing;
					if (!colMixingOld)
					{
						num8 = idColMixing;
						material5 = target;
						num = 1;
					}
					else
					{
						num8 = idColMixing;
						material5 = target;
						num = 2;
					}
					break;
				}
				case 6:
				{
					((Material)(material2)).SetFloat((num4), (num5));
					((Material)(target)).SetFloat((IdMainSaturation), (mainSaturationOld));
					((Material)(target)).SetVector((IdMainTexSt), (new Vector4(mainTexXScaleOld, mainTexYScaleOld, mainTexXOld, mainTexYOld)));
					Vector2 vector = UIAnimationAssistant.RotationAngleToVector((mainTexRotationOld));
					((Material)(target)).SetVector((IdMainTexTransform), (new Vector4(mainTexRollingXOld, mainTexRollingYOld, vector.x, vector.y)));
					int idFlipTex = IdFlipTex;
					if (!flipTexOld)
					{
						num6 = idFlipTex;
						material3 = target;
						num = 4;
					}
					else
					{
						num6 = idFlipTex;
						material3 = target;
						num = 3;
					}
					break;
				}
				case 0:
					{
						((Material)(material)).SetFloat((num2), (num3));
						((Material)(target)).SetVector((IdFlipMain), (UIAnimationAssistant.BuildFlipVector((UIAnimationAssistant.FlipMode)((int)flipMainTexOld), (UIAnimationAssistant.FlipMode)((int)flipMaskOld))));
						return;
					}
					IL_0177:
					num5 = num9;
					num4 = num7;
					material2 = material4;
					num = 6;
					break;
					IL_01a6:
					num3 = num11;
					num2 = num10;
					material = material6;
					num = 0;
					break;
				}
			}
		}

		private void ApplyMask(Material target)
		{
			int num = 3;
			Material material3 = default;
			int num6 = default;
			bool flag = default;
			Material material8 = default;
			int num12 = default;
			Material material4 = default;
			int num8 = default;
			float num9 = default;
			object obj = default;
			Material material5 = default;
			int num15 = default;
			Material material6 = default;
			object obj2 = default;
			int num10 = default;
			Material material = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				Material material2;
				int num5;
				float num7;
				Material material7;
				int num11;
				float num13;
				Material material9;
				object obj3;
				int num14;
				int num4;
				switch (num)
				{
				case 12:
					material2 = material3;
					num5 = num6;
					num7 = 1913848805;
					goto IL_02b4;
				case 0:
					((Material)(target)).SetVector((IdMaskTexSt), (new Vector4(maskTexXScaleOld, maskTexYScaleOld, maskTexXOld, maskTexYOld)));
					if (!flag)
					{
						return;
					}
					num = 1;
					break;
				case 8:
					material7 = material8;
					num11 = num12;
					num13 = 1908845755;
					goto IL_0256;
				case 11:
					((Material)(material4)).SetFloat((num8), (num9));
					((Material)(target)).SetFloat((IdProgramMask), (programMaskOld));
					UIAnimationAssistant.SetKeyword((Material)(target), (string)("_PROGRAMMASK_ON"), ((flag ? ((byte)1) : ((byte)0))) != 0);
					if (maskGroupOld)
					{
						obj = "_MASK_ON";
						material5 = target;
						num = 7;
					}
					else
					{
						obj = "_MASK_ON";
						material5 = target;
						num = 9;
					}
					break;
				case 13:
					material2 = material3;
					num5 = num6;
					num7 = 1908845755;
					goto IL_02b4;
				case 9:
					material9 = material5;
					obj3 = obj;
					num14 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0285;
				case 14:
					num4 = (((Mathf.Approximately((programMaskOld), (1913848805)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_022e;
				case 1:
				{
					((Material)(target)).SetVector((IdProgramMaskTransform), (new Vector4(programMaskXScaleOld, programMaskYScaleOld, programMaskXOld, programMaskYOld)));
					int idReverseMask = IdReverseMask;
					if (!reverseMaskOld)
					{
						num6 = idReverseMask;
						material3 = target;
						num = 12;
					}
					else
					{
						num6 = idReverseMask;
						material3 = target;
						num = 13;
					}
					break;
				}
				case 2:
				{
					flag = (byte)num15 != 0;
					int idMaskGroup = IdMaskGroup;
					if (!maskGroupOld)
					{
						num12 = idMaskGroup;
						material8 = target;
						num = 10;
					}
					else
					{
						num12 = idMaskGroup;
						material8 = target;
						num = 8;
					}
					break;
				}
				case 7:
					material9 = material5;
					obj3 = obj;
					num14 = (((flag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0285;
				case 10:
					material7 = material8;
					num11 = num12;
					num13 = 1913848805;
					goto IL_0256;
				case 6:
					UIAnimationAssistant.SetKeyword((Material)(material6), (string)(obj2), (((byte)num10)) != 0);
					if (!maskGroupOld)
					{
						return;
					}
					num = 0;
					break;
				default:
					num = ((!maskGroupOld) ? 4 : 14);
					break;
				case 4:
					num4 = 0;
					goto IL_022e;
				case 5:
					{
						((Material)(material)).SetFloat((num2), (num3));
						((UIAnimationAssistant)(this)).ApplyProgramMask((Material)(target));
						return;
					}
					IL_02b4:
					num3 = num7;
					num2 = num5;
					material = material2;
					num = 5;
					break;
					IL_0256:
					num9 = num13;
					num8 = num11;
					material4 = material7;
					num = 11;
					break;
					IL_022e:
					num15 = num4;
					num = 2;
					break;
					IL_0285:
					num10 = num14;
					obj2 = obj3;
					material6 = material9;
					num = 6;
					break;
				}
			}
		}

		private void ApplyProgramMask(Material target)
		{
			int num = 0;
			int num3 = default;
			Material material2 = default;
			Material material3 = default;
			int num5 = default;
			float num6 = default;
			while (true)
			{
				Material material;
				int num2;
				float num4;
				switch (num)
				{
				case 3:
				{
					int idHardMask = IdHardMask;
					if (!hardMaskOld)
					{
						num3 = idHardMask;
						material2 = target;
						num = 1;
					}
					else
					{
						num3 = idHardMask;
						material2 = target;
						num = 8;
					}
					break;
				}
				case 6:
					((Material)(material3)).SetFloat((num5), (num6));
					((Material)(target)).SetFloat((IdGradationPow), (gradationPowOld));
					return;
				case 5:
					num = (Mathf.Approximately((programMaskOld), (-1492999995)) ? 3 : 7);
					break;
				case 1:
					material = material2;
					num2 = num3;
					num4 = 1913848805;
					goto IL_0152;
				default:
					num = ((!Mathf.Approximately((programMaskOld), (1908845755))) ? 5 : 4);
					break;
				case 8:
					material = material2;
					num2 = num3;
					num4 = 1908845755;
					goto IL_0152;
				case 4:
					((Material)(target)).SetFloat((IdMaskScope), (maskScopeOld));
					((Material)(target)).SetFloat((IdSoftMask), (softMaskOld));
					return;
				case 7:
					if (!Mathf.Approximately((programMaskOld), (-875652431)))
					{
						return;
					}
					num = 2;
					break;
				case 2:
					{
						((Material)(target)).SetFloat((IdCircleRadius), (circleRadiusOld));
						((Material)(target)).SetFloat((IdCircleThickness), (circleThicknessOld));
						((Material)(target)).SetFloat((IdCircleHardness), (circleHardnessOld));
						return;
					}
					IL_0152:
					num6 = num4;
					num5 = num2;
					material3 = material;
					num = 6;
					break;
				}
			}
		}

		private void ApplyFlowLight(Material target)
		{
			int num = 0;
			Material material3 = default;
			int num5 = default;
			Material material = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				Material material2;
				int num4;
				float num6;
				switch (num)
				{
				case 2:
					material2 = material3;
					num4 = num5;
					num6 = 1908845755;
					goto IL_00cd;
				case 3:
					material2 = material3;
					num4 = num5;
					num6 = 1913848805;
					goto IL_00cd;
				case 4:
					((Material)(material)).SetFloat((num2), (num3));
					((Material)(target)).SetVector((IdFlipFlowLight), (UIAnimationAssistant.BuildFlipVector((UIAnimationAssistant.FlipMode)((int)flipFlowLightTexOld), (UIAnimationAssistant.FlipMode)((int)flipFlowLightMaskTexOld))));
					UIAnimationAssistant.SetKeyword((Material)(target), (string)("_FLOWLIGHT_ON"), ((flowLightGroupOld ? ((byte)1) : ((byte)0))) != 0);
					if (flowLightGroupOld)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					{
						((Material)(target)).SetVector((IdFlowLightTexSt), (new Vector4(flowLightTexXScaleOld, flowLightTexYScaleOld, flowLightTexXOld, flowLightTexYOld)));
						((Material)(target)).SetVector((IdFlowLightMaskSt), (new Vector4(flowLightMaskXScaleOld, flowLightMaskYScaleOld, flowLightMaskXOld, flowLightMaskYOld)));
						return;
					}
					IL_00cd:
					num3 = num6;
					num2 = num4;
					material = material2;
					num = 4;
					continue;
				}
				int idFlowLight = IdFlowLight;
				if (!flowLightGroupOld)
				{
					num5 = idFlowLight;
					material3 = target;
					num = 3;
				}
				else
				{
					num5 = idFlowLight;
					material3 = target;
					num = 2;
				}
			}
		}

		private void ApplyDissolve(Material target)
		{
			int num = 3;
			Material material2 = default;
			int num3 = default;
			Material material3 = default;
			int num6 = default;
			float num5 = default;
			while (true)
			{
				Material material;
				int num2;
				float num4;
				switch (num)
				{
				case 0:
					material = material2;
					num2 = num3;
					num4 = 1913848805;
					goto IL_00cd;
				case 1:
					((Material)(material3)).SetFloat((num6), (num5));
					((Material)(target)).SetVector((IdFlipDissolve), (UIAnimationAssistant.BuildFlipVector((UIAnimationAssistant.FlipMode)((int)flipDissolveTexOld), (UIAnimationAssistant.FlipMode)((int)flipDissolveMaskOld))));
					UIAnimationAssistant.SetKeyword((Material)(target), (string)("_DISSOLVE_ON"), ((dissolveGroupOld ? ((byte)1) : ((byte)0))) != 0);
					if (!dissolveGroupOld)
					{
						return;
					}
					num = 4;
					continue;
				case 2:
					material = material2;
					num2 = num3;
					num4 = 1908845755;
					goto IL_00cd;
				case 4:
					{
						((Material)(target)).SetVector((IdDissolveTexSt), (new Vector4(dissolveTexXScaleOld, dissolveTexYScaleOld, dissolveTexXOld, dissolveTexYOld)));
						((Material)(target)).SetVector((IdDissolveMaskSt), (new Vector4(dissolveMaskXScaleOld, dissolveMaskYScaleOld, dissolveMaskXOld, dissolveMaskYOld)));
						((Material)(target)).SetFloat((IdDissolveValue), (dissolveValueOld));
						return;
					}
					IL_00cd:
					num5 = num4;
					num6 = num2;
					material3 = material;
					num = 1;
					continue;
				}
				int idDissolve = IdDissolve;
				if (!dissolveGroupOld)
				{
					num3 = idDissolve;
					material2 = target;
					num = 0;
				}
				else
				{
					num3 = idDissolve;
					material2 = target;
					num = 2;
				}
			}
		}

		private void ApplyWarp(Material target)
		{
			int num = 0;
			Material material2 = default;
			int num3 = default;
			Material material3 = default;
			int num6 = default;
			float num5 = default;
			while (true)
			{
				Material material;
				int num2;
				float num4;
				switch (num)
				{
				case 2:
					material = material2;
					num2 = num3;
					num4 = 1908845755;
					goto IL_00db;
				case 3:
					((Material)(material3)).SetFloat((num6), (num5));
					((Material)(target)).SetVector((IdFlipWarp), (UIAnimationAssistant.BuildFlipVector((UIAnimationAssistant.FlipMode)((int)flipWarpTexOld), (UIAnimationAssistant.FlipMode)(ExprUtility.Multiply((-1691519837), (0))))));
					UIAnimationAssistant.SetKeyword((Material)(target), (string)("_WARP_ON"), ((warpGroupOld ? ((byte)1) : ((byte)0))) != 0);
					if (!warpGroupOld)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					material = material2;
					num2 = num3;
					num4 = 1913848805;
					goto IL_00db;
				case 4:
					{
						((Material)(target)).SetVector((IdWarpTexSt), (new Vector4(warpTexXScaleOld, warpTexYScaleOld, warpTexXOld, warpTexYOld)));
						((Material)(target)).SetFloat((IdWarpIntensity), (warpIntensityOld));
						((Material)(target)).SetFloat((IdWarpIntensityU), (warpIntensityUOld));
						((Material)(target)).SetFloat((IdWarpIntensityV), (warpIntensityVOld));
						return;
					}
					IL_00db:
					num5 = num4;
					num6 = num2;
					material3 = material;
					num = 3;
					continue;
				}
				int idWarp = IdWarp;
				if (!warpGroupOld)
				{
					num3 = idWarp;
					material2 = target;
					num = 1;
				}
				else
				{
					num3 = idWarp;
					material2 = target;
					num = 2;
				}
			}
		}

		private void ApplyFault(Material target)
		{
			int num = 5;
			Material material6 = default;
			int num11 = default;
			Material material3 = default;
			int num5 = default;
			Material material4 = default;
			int num7 = default;
			float num8 = default;
			Material material = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				Material material5;
				int num10;
				float num9;
				Material material2;
				int num4;
				float num6;
				switch (num)
				{
				case 4:
					material5 = material6;
					num10 = num11;
					num9 = 1908845755;
					goto IL_010f;
				case 0:
					material2 = material3;
					num4 = num5;
					num6 = 1913848805;
					goto IL_013d;
				case 1:
				{
					((Material)(target)).SetVector((IdFaultTexSt), (new Vector4(faultTexXScaleOld, faultTexYScaleOld, faultTexXOld, faultTexYOld)));
					int idFaultDirection = IdFaultDirection;
					if (!faultDirectionOld)
					{
						num5 = idFaultDirection;
						material3 = target;
						num = 0;
					}
					else
					{
						num5 = idFaultDirection;
						material3 = target;
						num = 2;
					}
					break;
				}
				default:
				{
					int idFault = IdFault;
					if (!faultGroupOld)
					{
						num11 = idFault;
						material6 = target;
						num = 6;
					}
					else
					{
						num11 = idFault;
						material6 = target;
						num = 4;
					}
					break;
				}
				case 6:
					material5 = material6;
					num10 = num11;
					num9 = 1913848805;
					goto IL_010f;
				case 7:
					((Material)(material4)).SetFloat((num7), (num8));
					UIAnimationAssistant.SetKeyword((Material)(target), (string)("_FAULT_ON"), ((faultGroupOld ? ((byte)1) : ((byte)0))) != 0);
					if (faultGroupOld)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					material2 = material3;
					num4 = num5;
					num6 = 1908845755;
					goto IL_013d;
				case 3:
					{
						((Material)(material)).SetFloat((num2), (num3));
						((Material)(target)).SetFloat((IdFaultIntensity), (faultIntensityOld));
						((Material)(target)).SetFloat((IdFaultIntensityU), (faultIntensityUOld));
						((Material)(target)).SetFloat((IdFaultIntensityV), (faultIntensityVOld));
						return;
					}
					IL_010f:
					num8 = num9;
					num7 = num10;
					material4 = material5;
					num = 7;
					break;
					IL_013d:
					num3 = num6;
					num2 = num4;
					material = material2;
					num = 3;
					break;
				}
			}
		}

		private void ApplyColorSeparation(Material target)
		{
			int num = 4;
			Material material3 = default;
			int num6 = default;
			float num5 = default;
			Material material2 = default;
			int num3 = default;
			while (true)
			{
				Material material;
				int num2;
				float num4;
				switch (num)
				{
				case 1:
					((Material)(material3)).SetFloat((num6), (num5));
					UIAnimationAssistant.SetKeyword((Material)(target), (string)("_COLORSEPARATION_ON"), ((colorSeparationGroupOld ? ((byte)1) : ((byte)0))) != 0);
					if (!colorSeparationGroupOld)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					material = material2;
					num2 = num3;
					num4 = 1913848805;
					goto IL_009e;
				case 0:
					material = material2;
					num2 = num3;
					num4 = 1908845755;
					goto IL_009e;
				case 3:
					{
						((Material)(target)).SetFloat((IdSeparationU), (separationIntensityUOld));
						((Material)(target)).SetFloat((IdSeparationV), (separationIntensityVOld));
						return;
					}
					IL_009e:
					num5 = num4;
					num6 = num2;
					material3 = material;
					num = 1;
					continue;
				}
				int idSeparation = IdSeparation;
				if (!colorSeparationGroupOld)
				{
					num3 = idSeparation;
					material2 = target;
					num = 2;
				}
				else
				{
					num3 = idSeparation;
					material2 = target;
					num = 0;
				}
			}
		}

		private void ApplySequence(Material target)
		{
			int num = 7;
			Material material4 = default;
			int num6 = default;
			Material material5 = default;
			int num8 = default;
			float num9 = default;
			Material material2 = default;
			int num4 = default;
			Material material = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				Material material3;
				int num5;
				float num7;
				Material material6;
				int num10;
				float num11;
				switch (num)
				{
				case 0:
					material3 = material4;
					num5 = num6;
					num7 = 1908845755;
					goto IL_00dc;
				case 6:
					((Material)(material5)).SetFloat((num8), (num9));
					UIAnimationAssistant.SetKeyword((Material)(target), (string)("_SEQUENCEFRAME_ON"), ((sequenceFrameGroupOld ? ((byte)1) : ((byte)0))) != 0);
					if (!sequenceFrameGroupOld)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					material3 = material4;
					num5 = num6;
					num7 = 1913848805;
					goto IL_00dc;
				case 1:
					material6 = material2;
					num10 = num4;
					num11 = 1913848805;
					goto IL_010a;
				case 5:
					material6 = material2;
					num10 = num4;
					num11 = 1908845755;
					goto IL_010a;
				default:
				{
					int idSequence = IdSequence;
					if (!sequenceFrameGroupOld)
					{
						num6 = idSequence;
						material4 = target;
						num = 4;
					}
					else
					{
						num6 = idSequence;
						material4 = target;
						num = 0;
					}
					break;
				}
				case 2:
				{
					int idSequenceMain = IdSequenceMain;
					if (!sequenceMainOld)
					{
						num4 = idSequenceMain;
						material2 = target;
						num = 1;
					}
					else
					{
						num4 = idSequenceMain;
						material2 = target;
						num = 5;
					}
					break;
				}
				case 3:
					{
						((Material)(material)).SetFloat((num2), (num3));
						((Material)(target)).SetFloat((IdSequenceRow), (sequenceMainRowOld));
						((Material)(target)).SetFloat((IdSequenceColumn), (sequenceMainColumnOld));
						((Material)(target)).SetFloat((IdSequenceTime), (sequenceMainTimeOld));
						((Material)(target)).SetInt((IdSequenceFrame), (sequenceManualFrameOld));
						return;
					}
					IL_00dc:
					num9 = num7;
					num8 = num5;
					material5 = material3;
					num = 6;
					break;
					IL_010a:
					num3 = num11;
					num2 = num10;
					material = material6;
					num = 3;
					break;
				}
			}
		}

		private void ApplyDither(Material target)
		{
			int num = 0;
			Material material2 = default;
			int num6 = default;
			float num4 = default;
			Material material4 = default;
			int num8 = default;
			Material material6 = default;
			int num10 = default;
			Material material = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				Material material3;
				int num7;
				float num5;
				Material material5;
				int num9;
				float num11;
				switch (num)
				{
				case 4:
					((Material)(material2)).SetFloat((num6), (num4));
					if (!ditherDirOnOld)
					{
						return;
					}
					num = 1;
					break;
				case 6:
					material3 = material4;
					num7 = num8;
					num5 = 1908845755;
					goto IL_01f9;
				case 2:
				{
					((Material)(target)).SetVector((IdDitherSt), (new Vector4(ditherXScaleOld, ditherYScaleOld, ditherXOld, ditherYOld)));
					Vector2 vector = UIAnimationAssistant.RotationAngleToVector((ditherRotationOld));
					((Material)(target)).SetVector((IdDitherTransform), (new Vector4(ditherRollingXOld, ditherRollingYOld, vector.x, vector.y)));
					((Material)(target)).SetFloat((IdDitherAlpha), (ditherAlphaOld));
					((Material)(target)).SetVector((IdDitherColor), (UIAnimationAssistant.ToShaderColor((ditherColorOld))));
					((Material)(target)).SetFloat((IdDitherColorRange), (ditherColorRangeOld));
					int idDitherDirOn = IdDitherDirOn;
					if (!ditherDirOnOld)
					{
						num8 = idDitherDirOn;
						material4 = target;
						num = 8;
					}
					else
					{
						num8 = idDitherDirOn;
						material4 = target;
						num = 6;
					}
					break;
				}
				case 3:
					material5 = material6;
					num9 = num10;
					num11 = 1908845755;
					goto IL_01ca;
				default:
				{
					int idDither = IdDither;
					if (!ditherGroupOld)
					{
						num10 = idDither;
						material6 = target;
						num = 5;
					}
					else
					{
						num10 = idDither;
						material6 = target;
						num = 3;
					}
					break;
				}
				case 5:
					material5 = material6;
					num9 = num10;
					num11 = 1913848805;
					goto IL_01ca;
				case 8:
					material3 = material4;
					num7 = num8;
					num5 = 1913848805;
					goto IL_01f9;
				case 7:
					((Material)(material)).SetFloat((num2), (num3));
					UIAnimationAssistant.SetKeyword((Material)(target), (string)("_DITHER_ON"), ((ditherGroupOld ? ((byte)1) : ((byte)0))) != 0);
					if (ditherGroupOld)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					{
						((Material)(target)).SetVector((IdDitherDirSt), (new Vector4(ditherDirXScaleOld, ditherDirYScaleOld, ditherDirXOld, ditherDirYOld)));
						Vector2 vector = UIAnimationAssistant.RotationAngleToVector((ditherDirRotationOld));
						((Material)(target)).SetVector((IdDitherDirTransform), (new Vector4(ditherDirRollingXOld, ditherDirRollingYOld, vector.x, vector.y)));
						((Material)(target)).SetFloat((IdDitherDirWidth), (ditherDirWidthOld));
						return;
					}
					IL_01f9:
					num4 = num5;
					num6 = num7;
					material2 = material3;
					num = 4;
					break;
					IL_01ca:
					num3 = num11;
					num2 = num9;
					material = material5;
					num = 7;
					break;
				}
			}
		}

		private unsafe static Vector4 ToShaderColor(Color color)
		{
						goto __obf_state_361_default;
			__obf_state_361_default:
				if (QualitySettings.activeColorSpace == (ColorSpace)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_361_1;
				}
				goto IL_0054;
			__obf_state_361_1:
				color = ((Color*)((nint)(&color)))->linear;
				goto IL_0054;
			__obf_state_361_2:
				{
					return new Vector4(color.r, color.g, color.b, color.a);
				}
			IL_0054:
				goto __obf_state_361_2;


		}

		private static void SetKeyword(Material target, string keyword, bool enabled)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Material)(target)).EnableKeyword((string)(keyword));
					return;
				case 0:
					((Material)(target)).DisableKeyword((string)(keyword));
					return;
				}
				if (((Material)(target)).IsKeywordEnabled((string)(keyword)) == enabled)
				{
					return;
				}
				num = (enabled ? 2 : 0);
			}
		}

		public void SyncFromMaterial()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!UIAnimationAssistant.IsNewUiShader((Material)(material))) ? 3 : 0);
					break;
				case 0:
					((UIAnimationAssistant)(this)).SyncMain();
					((UIAnimationAssistant)(this)).SyncMask();
					((UIAnimationAssistant)(this)).SyncFlowLight();
					((UIAnimationAssistant)(this)).SyncDissolve();
					((UIAnimationAssistant)(this)).SyncWarp();
					((UIAnimationAssistant)(this)).SyncFault();
					((UIAnimationAssistant)(this)).SyncColorSeparation();
					((UIAnimationAssistant)(this)).SyncSequence();
					((UIAnimationAssistant)(this)).SyncDither();
					((UIAnimationAssistant)(this)).CacheCurrentValues();
					if ((UnityEngine.Object)(_targetMaterial) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_002e;
				case 1:
					if ((UnityEngine.Object)(_targetMaterial) != (UnityEngine.Object)(material))
					{
						num = 2;
						break;
					}
					goto IL_002e;
				case 3:
					Log.Warning((string)(ZString.Format((string)("UIAnimationAssistant 同步失败：请指定使用 {0} 的材质"), (string)("VGame/Effect/NewUI"))));
					return;
				case 2:
					((UIAnimationAssistant)(this)).UploadDirty((Material)(_targetMaterial), (UIAnimationAssistant.PropDirty)(ExprUtility.Xor((2091664152), (2091664103))));
					goto IL_002e;
				case 5:
					{
						Log.Info((string)("UIAnimationAssistant 已从材质同步参数"));
						return;
					}
					IL_002e:
					num = 5;
					break;
				}
			}
		}

		private unsafe void SyncMain()
		{
			((UIAnimationAssistant)(this)).ReadColor((IdMainColor), ref mainColor);
			((UIAnimationAssistant)(this)).ReadColor((IdMainColor2), ref color2);
			((UIAnimationAssistant)(this)).ReadFlag((IdColMixing), ref colMixing);
			((UIAnimationAssistant)(this)).ReadFloat((IdMainSaturation), ref mainSaturation);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdMainTexSt), ref mainTexXScale, ref mainTexYScale, ref mainTexX, ref mainTexY);
			((UIAnimationAssistant)(this)).ReadTransform((IdMainTexTransform), ref mainTexRollingX, ref mainTexRollingY, ref mainTexRotation);
			((UIAnimationAssistant)(this)).ReadFlag((IdFlipTex), ref flipTex);
			((UIAnimationAssistant)(this)).ReadFlip((IdFlipMain), ref flipMainTex, ref flipMask);
		}

		private unsafe void SyncMask()
		{
			((UIAnimationAssistant)(this)).ReadFlag((IdMaskGroup), ref maskGroup);
			((UIAnimationAssistant)(this)).ReadProgramMask((IdProgramMask), ref programMask);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdMaskTexSt), ref maskTexXScale, ref maskTexYScale, ref maskTexX, ref maskTexY);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdProgramMaskTransform), ref programMaskXScale, ref programMaskYScale, ref programMaskX, ref programMaskY);
			((UIAnimationAssistant)(this)).ReadFlag((IdReverseMask), ref reverseMask);
			((UIAnimationAssistant)(this)).ReadFloat((IdMaskScope), ref maskScope);
			((UIAnimationAssistant)(this)).ReadFloat((IdSoftMask), ref softMask);
			((UIAnimationAssistant)(this)).ReadFlag((IdHardMask), ref hardMask);
			((UIAnimationAssistant)(this)).ReadFloat((IdGradationPow), ref gradationPow);
			((UIAnimationAssistant)(this)).ReadFloat((IdCircleRadius), ref circleRadius);
			((UIAnimationAssistant)(this)).ReadFloat((IdCircleThickness), ref circleThickness);
			((UIAnimationAssistant)(this)).ReadFloat((IdCircleHardness), ref circleHardness);
		}

		private unsafe void SyncFlowLight()
		{
			((UIAnimationAssistant)(this)).ReadFlag((IdFlowLight), ref flowLightGroup);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdFlowLightTexSt), ref flowLightTexXScale, ref flowLightTexYScale, ref flowLightTexX, ref flowLightTexY);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdFlowLightMaskSt), ref flowLightMaskXScale, ref flowLightMaskYScale, ref flowLightMaskX, ref flowLightMaskY);
			((UIAnimationAssistant)(this)).ReadFlip((IdFlipFlowLight), ref flipFlowLightTex, ref flipFlowLightMaskTex);
		}

		private unsafe void SyncDissolve()
		{
			((UIAnimationAssistant)(this)).ReadFlag((IdDissolve), ref dissolveGroup);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdDissolveTexSt), ref dissolveTexXScale, ref dissolveTexYScale, ref dissolveTexX, ref dissolveTexY);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdDissolveMaskSt), ref dissolveMaskXScale, ref dissolveMaskYScale, ref dissolveMaskX, ref dissolveMaskY);
			((UIAnimationAssistant)(this)).ReadFloat((IdDissolveValue), ref dissolveValue);
			((UIAnimationAssistant)(this)).ReadFlip((IdFlipDissolve), ref flipDissolveTex, ref flipDissolveMask);
		}

		private unsafe void SyncWarp()
		{
			((UIAnimationAssistant)(this)).ReadFlag((IdWarp), ref wrapGroup);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdWarpTexSt), ref warpTexXScale, ref warpTexYScale, ref warpTexX, ref warpTexY);
			((UIAnimationAssistant)(this)).ReadFloat((IdWarpIntensity), ref warpIntensity);
			((UIAnimationAssistant)(this)).ReadFloat((IdWarpIntensityU), ref warpIntensityU);
			((UIAnimationAssistant)(this)).ReadFloat((IdWarpIntensityV), ref warpIntensityV);
			((UIAnimationAssistant)(this)).ReadFlip((IdFlipWarp), ref flipWarpTex);
		}

		private unsafe void SyncFault()
		{
			((UIAnimationAssistant)(this)).ReadFlag((IdFault), ref faultGroup);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdFaultTexSt), ref faultTexXScale, ref faultTexYScale, ref faultTexX, ref faultTexY);
			((UIAnimationAssistant)(this)).ReadFlag((IdFaultDirection), ref faultDirection);
			((UIAnimationAssistant)(this)).ReadFloat((IdFaultIntensity), ref faultIntensity);
			((UIAnimationAssistant)(this)).ReadFloat((IdFaultIntensityU), ref faultIntensityU);
			((UIAnimationAssistant)(this)).ReadFloat((IdFaultIntensityV), ref faultIntensityV);
		}

		private unsafe void SyncColorSeparation()
		{
			((UIAnimationAssistant)(this)).ReadFlag((IdSeparation), ref colorSeparationGroup);
			((UIAnimationAssistant)(this)).ReadFloat((IdSeparationU), ref separationIntensityU);
			((UIAnimationAssistant)(this)).ReadFloat((IdSeparationV), ref separationIntensityV);
		}

		private unsafe void SyncSequence()
		{
			((UIAnimationAssistant)(this)).ReadFlag((IdSequence), ref sequenceFrameGroup);
			((UIAnimationAssistant)(this)).ReadFlag((IdSequenceMain), ref sequenceMain);
			((UIAnimationAssistant)(this)).ReadInt((IdSequenceRow), ref sequenceMainRow);
			((UIAnimationAssistant)(this)).ReadInt((IdSequenceColumn), ref sequenceMainColumn);
			((UIAnimationAssistant)(this)).ReadFloat((IdSequenceTime), ref sequenceMainTime);
			((UIAnimationAssistant)(this)).ReadInt((IdSequenceFrame), ref sequenceManualFrame);
		}

		private unsafe void SyncDither()
		{
			((UIAnimationAssistant)(this)).ReadFlag((IdDither), ref ditherGroup);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdDitherSt), ref ditherXScale, ref ditherYScale, ref ditherX, ref ditherY);
			((UIAnimationAssistant)(this)).ReadTransform((IdDitherTransform), ref ditherRollingX, ref ditherRollingY, ref ditherRotation);
			((UIAnimationAssistant)(this)).ReadFloat((IdDitherAlpha), ref ditherAlpha);
			((UIAnimationAssistant)(this)).ReadColor((IdDitherColor), ref ditherColor);
			((UIAnimationAssistant)(this)).ReadFloat((IdDitherColorRange), ref ditherColorRange);
			((UIAnimationAssistant)(this)).ReadFlag((IdDitherDirOn), ref ditherDirOn);
			((UIAnimationAssistant)(this)).ReadScaleOffset((IdDitherDirSt), ref ditherDirXScale, ref ditherDirYScale, ref ditherDirX, ref ditherDirY);
			((UIAnimationAssistant)(this)).ReadTransform((IdDitherDirTransform), ref ditherDirRollingX, ref ditherDirRollingY, ref ditherDirRotation);
			((UIAnimationAssistant)(this)).ReadFloat((IdDitherDirWidth), ref ditherDirWidth);
		}

		private unsafe void ReadColor(int propertyId, ref Color value)
		{
			int num = 0;
			ref Color reference3 = default;
			Color color3 = default;
			ref Color reference = default;
			Color color = default;
			while (true)
			{
				ref Color reference2;
				Color color2;
				switch (num)
				{
				default:
					if (!((Material)(material)).HasProperty((propertyId)))
					{
						return;
					}
					num = 3;
					break;
				case 1:
					reference2 = ref reference3;
					color2 = color3;
					goto IL_00a8;
				case 3:
					color3 = ((Material)(material)).GetColor((propertyId));
					if (QualitySettings.activeColorSpace != (ColorSpace)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						reference3 = ref value;
						num = 1;
					}
					else
					{
						reference3 = ref value;
						num = 4;
					}
					break;
				case 4:
					reference2 = ref reference3;
					color2 = ((Color*)((nint)(&color3)))->gamma;
					goto IL_00a8;
				case 2:
					{
						reference = color;
						return;
					}
					IL_00a8:
					color = color2;
					reference = ref reference2;
					num = 2;
					break;
				}
			}
		}

		private void ReadFloat(int propertyId, ref float value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Material)(material)).HasProperty((propertyId)))
					{
						break;
					}
					return;
				case 0:
					value = ((Material)(material)).GetFloat((propertyId));
					return;
				}
				num = 0;
			}
		}

		private void ReadInt(int propertyId, ref int value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					value = ((Material)(material)).GetInt((propertyId));
					return;
				}
				if (((Material)(material)).HasProperty((propertyId)))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ReadFlag(int propertyId, ref bool value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					value = ((Material)(material)).GetFloat((propertyId)) > 1671585825;
					return;
				}
				if (((Material)(material)).HasProperty((propertyId)))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ReadProgramMask(int propertyId, ref ProgramMaskMode value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					value = (ProgramMaskMode)Mathf.RoundToInt((((Material)(material)).GetFloat((propertyId))));
					return;
				}
				if (((Material)(material)).HasProperty((propertyId)))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ReadScaleOffset(int propertyId, ref float xScale, ref float yScale, ref float x, ref float y)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Material)(material)).HasProperty((propertyId)))
					{
						return;
					}
					break;
				case 0:
				{
					Vector4 vector = ((Material)(material)).GetVector((propertyId));
					xScale = vector.x;
					yScale = vector.y;
					x = vector.z;
					y = vector.w;
					return;
				}
				}
				num = 0;
			}
		}

		private void ReadTransform(int propertyId, ref float x, ref float y, ref float rotation)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Material)(material)).HasProperty((propertyId)))
					{
						return;
					}
					break;
				case 0:
				{
					Vector4 vector = ((Material)(material)).GetVector((propertyId));
					x = vector.x;
					y = vector.y;
					rotation = UIAnimationAssistant.RotationVectorToAngle((vector.z), (vector.w));
					return;
				}
				}
				num = 0;
			}
		}

		private void ReadFlip(int propertyId, ref FlipMode first)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Material)(material)).HasProperty((propertyId)))
					{
						return;
					}
					break;
				case 0:
				{
					Vector4 vector = ((Material)(material)).GetVector((propertyId));
					first = UIAnimationAssistant.VectorToFlipMode((vector.x), (vector.y));
					return;
				}
				}
				num = 0;
			}
		}

		private void ReadFlip(int propertyId, ref FlipMode first, ref FlipMode second)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Material)(material)).HasProperty((propertyId)))
					{
						return;
					}
					break;
				case 0:
				{
					Vector4 vector = ((Material)(material)).GetVector((propertyId));
					first = UIAnimationAssistant.VectorToFlipMode((vector.x), (vector.y));
					second = UIAnimationAssistant.VectorToFlipMode((vector.z), (vector.w));
					return;
				}
				}
				num = 0;
			}
		}

		private static FlipMode VectorToFlipMode(float x, float y)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (FlipMode)ExprUtility.Multiply((-1691519837), (0));
				case 0:
					if (!(y > 1671585825))
					{
						num = 3;
						break;
					}
					return (FlipMode)2;
				case 4:
					return (FlipMode)(1);
				default:
					num = ((x > 1671585825) ? 1 : 0);
					break;
				case 1:
					if (!(y > 1671585825))
					{
						num = 4;
						break;
					}
					return (FlipMode)3;
				}
			}
		}

		private static float RotationVectorToAngle(float sinValue, float cosValue)
		{
			float num2 = default;
						goto __obf_state_362_default;
			__obf_state_362_1:
				if (Mathf.Approximately((cosValue), (1913848805)))
				{
					return 1913848805;
				}
				goto IL_0050;
			__obf_state_362_default:
				if (Mathf.Approximately((sinValue), (1913848805)))
				{
					goto __obf_state_362_1;
				}
				goto IL_0050;
			__obf_state_362_3:
				num2 = ExprUtility.Multiply((Mathf.Atan2((sinValue), (cosValue))), (1645713056));
				if (!(num2 < 1913848805))
				{
					return num2;
				}
				goto __obf_state_362_2;
			__obf_state_362_2:
				{
					return ExprUtility.Add((num2), (1151386240));
				}
			IL_0050:
				goto __obf_state_362_3;


		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void PrewarmRuntimeMaterialPoolOnStartup()
		{
			int num = 1;
			Shader shader = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Warning((string)(ZString.Format((string)("UIAnimationAssistant 材质池预热失败：未找到 Shader {0}"), (string)("VGame/Effect/NewUI"))));
					return;
				default:
					MaterialPool<UIAnimationAssistant>.Dispose();
					shader = Shader.Find((string)("VGame/Effect/NewUI"));
					num = ((UnityEngine.Object)(shader) == (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 0:
				{
					Material material = new Material(shader);
					MaterialPool<UIAnimationAssistant>.Prewarm((Material)(material), (50));
					UnityEngine.Object.Destroy((UnityEngine.Object)(material));
					return;
				}
				}
			}
		}

		private void OnEnable()
		{
			((UIAnimationAssistant)(this)).RefreshTargetState();
		}

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Application.isPlaying)
					{
						break;
					}
					return;
				case 1:
					((UIAnimationAssistant)(this)).PushAnimatedValues();
					return;
				}
				num = 1;
			}
		}

		private void OnDidApplyAnimationProperties()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIAnimationAssistant)(this)).PushAnimatedValues();
					return;
				}
				if (Application.isPlaying)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void PushAnimatedValues()
		{
			int num = 4;
			PropDirty propDirty = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIAnimationAssistant)(this)).UploadDirty((Material)(_targetMaterial), (UIAnimationAssistant.PropDirty)((int)propDirty));
					return;
				case 0:
					((UIAnimationAssistant)(this)).RefreshMaskActivation();
					if ((UnityEngine.Object)(_targetMaterial) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 3:
					((UIAnimationAssistant)(this)).RefreshTargetState();
					return;
				case 2:
					propDirty = ((UIAnimationAssistant)(this)).CollectDirtyGroups();
					if (propDirty != PropDirty.None)
					{
						num = 1;
						break;
					}
					return;
				default:
					num = ((!((UIAnimationAssistant)(this)).TargetNeedsRefresh()) ? 0 : 3);
					break;
				}
			}
		}

		private bool TargetNeedsRefresh()
		{
			int num = 5;
			Shader shader = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					shader = (Shader)obj2;
					if (!(UnityEngine.Object)(_observedSourceMaterial) != (UnityEngine.Object)(material))
					{
						num = 4;
						break;
					}
					goto IL_0029;
				case 4:
					if (!(UnityEngine.Object)(_observedShader) != (UnityEngine.Object)(shader))
					{
						num = 2;
						break;
					}
					goto IL_0029;
				case 0:
					obj = ((Material)(material)).shader;
					goto IL_00df;
				case 2:
					return ((_observedInstanceRequest == ((UIAnimationAssistant)(this)).IsRuntimeInstanceRequested()) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				default:
					if (!(UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						obj = null;
						goto IL_00df;
					}
					num = 0;
					break;
				case 1:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0029:
					num = 1;
					break;
					IL_00df:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private void RefreshTargetState()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIAnimationAssistant)(this)).UploadDirty((Material)(_targetMaterial), (UIAnimationAssistant.PropDirty)(511));
					return;
				}
				((UIAnimationAssistant)(this)).PrepareTargetMaterial();
				((UIAnimationAssistant)(this)).RefreshMaskState();
				((UIAnimationAssistant)(this)).CacheCurrentValues();
				if ((UnityEngine.Object)(_targetMaterial) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnDisable()
		{
			((UIAnimationAssistant)(this)).ReleaseTargetState();
		}

		private void OnDestroy()
		{
			((UIAnimationAssistant)(this)).ReleaseTargetState();
		}

		private void ReleaseTargetState()
		{
			_alphaInstanceHeld = (byte)(0) != 0;
			((UIAnimationAssistant)(this)).ReleaseTargetBindings();
			((UIAnimationAssistant)(this)).ReleaseRuntimeMaterial();
		}

		private void ReleaseTargetBindings()
		{
			((UIAnimationAssistant)(this)).RestoreBoundMaterials();
			((UIAnimationAssistant)(this)).ClearMaskState();
			_graphic = null;
			_renderer = null;
			_particleRenderer = null;
			_targetMaterial = null;
		}

		private unsafe void PrepareTargetMaterial()
		{
			int num = 24;
			UIAnimationAssistant uIAnimationAssistant2 = default;
			UIAnimationAssistant uIAnimationAssistant6 = default;
			object observedShader = default;
			UIAnimationAssistant uIAnimationAssistant3 = default;
			object targetMaterial = default;
			int num3 = default;
			UIAnimationAssistant uIAnimationAssistant5 = default;
			Material[] array = default;
			while (true)
			{
				UIAnimationAssistant uIAnimationAssistant;
				object obj;
				int num2;
				UIAnimationAssistant uIAnimationAssistant4;
				object obj2;
				switch (num)
				{
				case 9:
					if (!((UIAnimationAssistant)(this)).EnsureRuntimeMaterial())
					{
						return;
					}
					num = 6;
					continue;
				case 11:
					num = ((UnityEngine.Object)(_graphic) != (UnityEngine.Object)(null) ? 0 : 23);
					continue;
				case 8:
					uIAnimationAssistant = uIAnimationAssistant2;
					obj = material;
					goto IL_0412;
				case 1:
					uIAnimationAssistant6._observedShader = (Shader)observedShader;
					_isMaterialValid = UIAnimationAssistant.IsNewUiShader((Material)(material));
					_observedInstanceRequest = ((UIAnimationAssistant)(this)).IsRuntimeInstanceRequested();
					if (!_isMaterialValid)
					{
						uIAnimationAssistant2 = this;
						num = 7;
					}
					else
					{
						uIAnimationAssistant2 = this;
						num = 8;
					}
					continue;
				case 0:
					((UIAnimationAssistant)(this)).BindGraphicMaterial();
					goto IL_024d;
				case 25:
					uIAnimationAssistant3._targetMaterial = (Material)targetMaterial;
					num = ((!(UnityEngine.Object)(_runtimeMaterial) != (UnityEngine.Object)(null)) ? 13 : 18);
					continue;
				case 2:
					num2 = ((UnityEngine.Object)(((Material)(_runtimeMaterial)).shader) != (UnityEngine.Object)(_observedShader) ? 1 : 0);
					goto IL_0421;
				case 14:
					((UIAnimationAssistant)(this)).WarnInvalidMaterial();
					return;
				case 21:
					if (num3 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_035a;
				case 18:
					num = ((UnityEngine.Object)(_runtimeSourceMaterial) != (UnityEngine.Object)(material) ? 26 : 2);
					continue;
				case 16:
					uIAnimationAssistant4 = uIAnimationAssistant5;
					obj2 = ((Material)(material)).shader;
					goto IL_03ea;
				case 17:
					num = (_observedInstanceRequest ? 22 : 9);
					continue;
				case 15:
					uIAnimationAssistant4 = uIAnimationAssistant5;
					obj2 = null;
					goto IL_03ea;
				case 5:
					((UIAnimationAssistant)(this)).ReleaseRuntimeMaterial();
					return;
				case 12:
					((UIAnimationAssistant)(this)).ReleaseRuntimeMaterial();
					return;
				case 3:
					if (!_alphaInstanceHeld)
					{
						num = 5;
						continue;
					}
					goto IL_027a;
				case 13:
					num2 = 0;
					goto IL_0421;
				case 22:
					array = null;
					if ((UnityEngine.Object)(_graphic) == (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					goto IL_01a2;
				case 4:
					((UIAnimationAssistant)(this)).ReleaseRuntimeMaterial();
					goto IL_035a;
				case 27:
					if (((UIAnimationAssistant)(this)).EnsureRuntimeMaterial())
					{
						num = 11;
						continue;
					}
					return;
				case 20:
					num = ((!_isMaterialValid) ? 14 : 19);
					continue;
				case 23:
					((UIAnimationAssistant)(this)).BindRendererMaterials((array));
					goto IL_024d;
				case 6:
					_targetMaterial = _runtimeMaterial;
					return;
				case 10:
					if (!((UIAnimationAssistant)(this)).TryGetTargetRendererMaterials(out *(Material[]*)((UIntPtr)(&array))))
					{
						num = 12;
						continue;
					}
					goto IL_01a2;
				case 7:
					uIAnimationAssistant = uIAnimationAssistant2;
					obj = null;
					goto IL_0412;
				case 19:
					if (!_observedInstanceRequest)
					{
						num = 3;
						continue;
					}
					goto IL_027a;
				case 26:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0421;
				case 28:
					{
						_targetMaterial = _runtimeMaterial;
						return;
					}
					IL_035a:
					num = 20;
					continue;
					IL_0421:
					num3 = num2;
					num = 21;
					continue;
					IL_01a2:
					num = 27;
					continue;
					IL_0412:
					targetMaterial = obj;
					uIAnimationAssistant3 = uIAnimationAssistant;
					num = 25;
					continue;
					IL_027a:
					num = 17;
					continue;
					IL_024d:
					num = 28;
					continue;
					IL_03ea:
					observedShader = obj2;
					uIAnimationAssistant6 = uIAnimationAssistant4;
					num = 1;
					continue;
				}
				((UIAnimationAssistant)(this)).RestoreBoundMaterials();
				_graphic = ((UnityEngine.Component)(this)).GetComponent<Graphic>();
				_renderer = null;
				_particleRenderer = null;
				_observedSourceMaterial = material;
				if (!(UnityEngine.Object)(material) != (UnityEngine.Object)(null))
				{
					uIAnimationAssistant5 = this;
					num = 15;
				}
				else
				{
					uIAnimationAssistant5 = this;
					num = 16;
				}
			}
		}

		private bool IsRuntimeInstanceRequested()
		{
						goto __obf_state_363_default;
			__obf_state_363_3:
				return _isMaterialValid;
			__obf_state_363_1:
				if (instantiateMaterialAtRuntime)
				{
					goto __obf_state_363_3;
				}
				goto IL_002d;
			__obf_state_363_default:
				if (Application.isPlaying)
				{
					goto __obf_state_363_1;
				}
				goto IL_002d;
			__obf_state_363_2:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_002d:
				goto __obf_state_363_2;


		}

		internal bool WritesMaterial(Material candidate)
		{
						goto __obf_state_364_default;
			__obf_state_364_5:
				if (!(UnityEngine.Object)(candidate) == (UnityEngine.Object)(_targetMaterial))
				{
					goto __obf_state_364_4;
				}
				goto IL_00ab;
			__obf_state_364_6:
				if (_isMaterialValid)
				{
					goto __obf_state_364_7;
				}
				goto IL_0085;
			__obf_state_364_3:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_364_7:
				if ((UnityEngine.Object)(candidate) == (UnityEngine.Object)(null))
				{
					goto IL_0085;
				}
				goto __obf_state_364_5;
			__obf_state_364_0:
				return (UnityEngine.Object)(candidate) == (UnityEngine.Object)(material);
			__obf_state_364_default:
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					goto __obf_state_364_6;
				}
				goto IL_0085;
			__obf_state_364_4:
				if (!(UnityEngine.Object)(candidate) == (UnityEngine.Object)(_runtimeMaterial))
				{
					goto __obf_state_364_0;
				}
				goto IL_00ab;
			__obf_state_364_2:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_00ab:
				goto __obf_state_364_2;
			IL_0085:
				goto __obf_state_364_3;


		}

		internal Material GetAlphaInstance(Material candidate)
		{
			bool flag = default;
						goto __obf_state_365_default;
			__obf_state_365_9:
				if ((UnityEngine.Object)(candidate) != (UnityEngine.Object)(material))
				{
					goto __obf_state_365_1;
				}
				goto IL_0066;
			__obf_state_365_1:
				if ((UnityEngine.Object)(candidate) != (UnityEngine.Object)(_targetMaterial))
				{
					goto __obf_state_365_8;
				}
				goto IL_0066;
			__obf_state_365_7:
				flag = (UnityEngine.Object)(_runtimeMaterial) == (UnityEngine.Object)(null);
				((UIAnimationAssistant)(this)).RestoreUiAlpha((Material)(material));
				if (!((UIAnimationAssistant)(this)).EnsureRuntimeMaterial())
				{
					return null;
				}
				goto __obf_state_365_6;
			__obf_state_365_4:
				((UIAnimationAssistant)(this)).UploadDirty((Material)(_runtimeMaterial), (UIAnimationAssistant.PropDirty)(ExprUtility.Xor((2091664152), (2091664103))));
				goto IL_00f2;
			__obf_state_365_8:
				if ((UnityEngine.Object)(candidate) != (UnityEngine.Object)(_runtimeMaterial))
				{
					return null;
				}
				goto IL_0066;
			__obf_state_365_default:
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					goto __obf_state_365_2;
				}
				goto IL_0159;
			__obf_state_365_5:
				if (!(UnityEngine.Object)(candidate) == (UnityEngine.Object)(null))
				{
					goto __obf_state_365_9;
				}
				goto IL_0159;
			__obf_state_365_2:
				if (_isMaterialValid)
				{
					goto __obf_state_365_5;
				}
				goto IL_0159;
			__obf_state_365_6:
				_alphaInstanceHeld = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				_targetMaterial = _runtimeMaterial;
				if (flag)
				{
					goto __obf_state_365_4;
				}
				goto IL_00f2;
			__obf_state_365_3:
				{
					return _runtimeMaterial;
				}
			IL_00f2:
				goto __obf_state_365_3;
			IL_0066:
				goto __obf_state_365_7;
			IL_0159:
				return null;


		}

		internal void ReleaseAlphaInstance()
		{
			int num = 5;
			UIAnimationAssistant uIAnimationAssistant3 = default;
			UIAnimationAssistant uIAnimationAssistant = default;
			object targetMaterial = default;
			while (true)
			{
				UIAnimationAssistant uIAnimationAssistant2;
				object obj;
				switch (num)
				{
				case 7:
					_alphaInstanceHeld = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = (((UIAnimationAssistant)(this)).IsRuntimeInstanceRequested() ? 6 : 8);
					break;
				case 8:
					((UIAnimationAssistant)(this)).ReleaseRuntimeMaterial();
					if (!_isMaterialValid)
					{
						uIAnimationAssistant3 = this;
						num = 3;
					}
					else
					{
						uIAnimationAssistant3 = this;
						num = 2;
					}
					break;
				case 1:
					((UIAnimationAssistant)(this)).UploadDirty((Material)(_targetMaterial), (UIAnimationAssistant.PropDirty)(511));
					return;
				case 3:
					uIAnimationAssistant2 = uIAnimationAssistant3;
					obj = null;
					goto IL_01a0;
				case 6:
					if ((UnityEngine.Object)(_runtimeMaterial) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				default:
					if (!_alphaInstanceHeld)
					{
						return;
					}
					num = 7;
					break;
				case 2:
					uIAnimationAssistant2 = uIAnimationAssistant3;
					obj = material;
					goto IL_01a0;
				case 4:
					if (((Material)(_runtimeMaterial)).HasProperty((IdUiAlpha)))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					((Material)(_runtimeMaterial)).SetFloat((IdUiAlpha), (1908845755));
					return;
				case 9:
					{
						uIAnimationAssistant._targetMaterial = (Material)targetMaterial;
						((UIAnimationAssistant)(this)).RestoreUiAlpha((Material)(material));
						if ((UnityEngine.Object)(_targetMaterial) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						return;
					}
					IL_01a0:
					targetMaterial = obj;
					uIAnimationAssistant = uIAnimationAssistant2;
					num = 9;
					break;
				}
			}
		}

		internal void RestoreUiAlpha(Material target)
		{
						goto __obf_state_366_default;
			__obf_state_366_3:
				if (!((Material)(target)).HasProperty((IdUiAlpha)))
				{
					return;
				}
				goto __obf_state_366_0;
			__obf_state_366_default:
				if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_366_3;
			__obf_state_366_0:
				if (!(((Material)(target)).GetFloat((IdUiAlpha)) >= 1221030169))
				{
					goto __obf_state_366_1;
				}
				return;
			__obf_state_366_1:
				((Material)(target)).SetFloat((IdUiAlpha), (1908845755));
				return;


		}

		private static bool IsNewUiShader(Material target)
		{
			int num = 8;
			Shader shader = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(target) == (UnityEngine.Object)(null) ? 2 : 5);
					break;
				case 1:
					num = ((UnityEngine.Object)(s_newUiShader) == (UnityEngine.Object)(shader) ? 6 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					shader = ((Material)(target)).shader;
					num = ((UnityEngine.Object)(shader) == (UnityEngine.Object)(null) ? 0 : 1);
					break;
				case 4:
					num = ((!(((UnityEngine.Object)(shader)).name != "VGame/Effect/NewUI")) ? 3 : 7);
					break;
				case 3:
					s_newUiShader = shader;
					return (byte)(1) != 0;
				}
			}
		}

		private void WarnInvalidMaterial()
		{
			int num = 0;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 1:
					text2 = ((UnityEngine.Object)(((Material)(material)).shader)).name;
					goto IL_0091;
				case 2:
					if (!(UnityEngine.Object)(((Material)(material)).shader) != (UnityEngine.Object)(null))
					{
						text2 = "null";
						goto IL_0091;
					}
					num = 1;
					break;
				default:
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 3:
					{
						string text = (string)obj;
						Log.Warning((string)(ZString.Format((string)("UIAnimationAssistant 仅支持 {0}，当前材质 {1} 使用 {2}"), (string)("VGame/Effect/NewUI"), (string)(((UnityEngine.Object)(material)).name), (string)(text))));
						return;
					}
					IL_0091:
					obj = text2;
					num = 3;
					break;
				}
			}
		}

		public static void PrewarmRuntimeMaterials(Material source, int count)
		{
						goto __obf_state_367_default;
			__obf_state_367_2:
				if (count <= 0)
				{
					return;
				}
				goto __obf_state_367_0;
			__obf_state_367_default:
				if (UIAnimationAssistant.IsNewUiShader((Material)(source)))
				{
					goto __obf_state_367_2;
				}
				return;
			__obf_state_367_0:
				MaterialPool<UIAnimationAssistant>.Prewarm((Material)(source), (count));
				return;


		}

		public static void DisposeRuntimeMaterials()
		{
			MaterialPool<UIAnimationAssistant>.Dispose();
		}

		private bool EnsureRuntimeMaterial()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(_runtimeMaterial) != (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 2:
					_runtimeMaterial = MaterialPool<UIAnimationAssistant>.GetMaterial((Material)(material));
					num = ((UnityEngine.Object)(_runtimeMaterial) == (UnityEngine.Object)(null) ? 4 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 0:
					_runtimeSourceMaterial = material;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private void BindGraphicMaterial()
		{
			_originalGraphicMaterial = ((Graphic)(_graphic)).material;
			((Graphic)(_graphic)).material = (Material)(_runtimeMaterial);
		}

		private bool TryGetTargetRendererMaterials(out Material[] materials)
		{
			int num = 7;
			UIAnimationAssistant uIAnimationAssistant2 = default;
			ref Material[] reference2 = default;
			ref Material[] reference3 = default;
			object obj3 = default;
			UIAnimationAssistant uIAnimationAssistant = default;
			object originalParticleTrailMaterial = default;
			while (true)
			{
				ref Material[] reference;
				object obj;
				UIAnimationAssistant uIAnimationAssistant3;
				object obj2;
				switch (num)
				{
				case 9:
					_particleRenderer = _renderer as ParticleSystemRenderer;
					if (!(UnityEngine.Object)(_particleRenderer) != (UnityEngine.Object)(null))
					{
						uIAnimationAssistant2 = this;
						num = 8;
					}
					else
					{
						uIAnimationAssistant2 = this;
						num = 2;
					}
					break;
				case 10:
					reference = ref reference2;
					obj = null;
					goto IL_0188;
				case 2:
					uIAnimationAssistant3 = uIAnimationAssistant2;
					obj2 = ((ParticleSystemRenderer)(_particleRenderer)).trailMaterial;
					goto IL_01af;
				default:
					_renderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
					if (!(UnityEngine.Object)(_renderer) != (UnityEngine.Object)(null))
					{
						reference2 = ref materials;
						num = 10;
					}
					else
					{
						reference2 = ref materials;
						num = 0;
					}
					break;
				case 5:
					if (!(UnityEngine.Object)(_originalParticleTrailMaterial) == (UnityEngine.Object)(material))
					{
						num = 1;
						break;
					}
					goto IL_0098;
				case 4:
					reference3 = (Material[])obj3;
					num = ((materials == null) ? 6 : 9);
					break;
				case 6:
					return (byte)(0) != 0;
				case 8:
					uIAnimationAssistant3 = uIAnimationAssistant2;
					obj2 = null;
					goto IL_01af;
				case 3:
					uIAnimationAssistant._originalParticleTrailMaterial = (Material)originalParticleTrailMaterial;
					if (!UIAnimationAssistant.ContainsMaterial((materials), (Material)(material)))
					{
						num = 5;
						break;
					}
					goto IL_0098;
				case 11:
					return (byte)(1) != 0;
				case 0:
					reference = ref reference2;
					obj = ((Renderer)(_renderer)).sharedMaterials;
					goto IL_0188;
				case 1:
					{
						_renderer = null;
						_particleRenderer = null;
						_originalParticleTrailMaterial = null;
						materials = null;
						return (byte)(0) != 0;
					}
					IL_01af:
					originalParticleTrailMaterial = obj2;
					uIAnimationAssistant = uIAnimationAssistant3;
					num = 3;
					break;
					IL_0098:
					num = 11;
					break;
					IL_0188:
					obj3 = obj;
					reference3 = ref reference;
					num = 4;
					break;
				}
			}
		}

		private static bool ContainsMaterial(Material[] materials, Material target)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_003c;
				case 4:
					num2 += 1;
					goto IL_003c;
				case 3:
					return (byte)(1) != 0;
				case 2:
					num = ((UnityEngine.Object)(materials[num2]) == (UnityEngine.Object)(target) ? 3 : 4);
					break;
				case 0:
					num = ((num2 < materials.Length) ? 2 : 1);
					break;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_003c:
					num = 0;
					break;
				}
			}
		}

		private void BindRendererMaterials(Material[] originalMaterials)
		{
			int num2 = default;
			Material[] array = default;
						goto __obf_state_368_default;
			__obf_state_368_7:
				if (!(UnityEngine.Object)(_particleRenderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_368_2;
				}
				goto IL_00fe;
			__obf_state_368_9:
				if (!(UnityEngine.Object)(originalMaterials[num2]) != (UnityEngine.Object)(material))
				{
					if (array == null)
					{
						goto __obf_state_368_5;
					}
					goto IL_0074;
				}
				goto IL_015c;
			__obf_state_368_default:
				array = null;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00dd;
			__obf_state_368_3:
				if (num2 < originalMaterials.Length)
				{
					goto __obf_state_368_9;
				}
				if (array != null)
				{
					goto __obf_state_368_8;
				}
				goto IL_00d2;
			__obf_state_368_2:
				if ((UnityEngine.Object)(_originalParticleTrailMaterial) != (UnityEngine.Object)(material))
				{
					goto IL_00fe;
				}
				goto __obf_state_368_0;
			__obf_state_368_1:
				num2 += 1;
				goto IL_00dd;
			__obf_state_368_8:
				_originalRendererMaterials = originalMaterials;
				((Renderer)(_renderer)).sharedMaterials = (array);
				goto IL_00d2;
			__obf_state_368_5:
				array = (Material[])originalMaterials.Clone();
				goto IL_0074;
			__obf_state_368_6:
				_originalParticleTrailMaterial = null;
				return;
			__obf_state_368_4:
				array[num2] = _runtimeMaterial;
				goto IL_015c;
			__obf_state_368_0:
				{
					((ParticleSystemRenderer)(_particleRenderer)).trailMaterial = (Material)(_runtimeMaterial);
					return;
				}
			IL_00fe:
				goto __obf_state_368_6;
			IL_015c:
				goto __obf_state_368_1;
			IL_00d2:
				goto __obf_state_368_7;
			IL_0074:
				goto __obf_state_368_4;
			IL_00dd:
				goto __obf_state_368_3;


		}

		private void RestoreBoundMaterials()
		{
						goto __obf_state_369_default;
			__obf_state_369_8:
				if ((UnityEngine.Object)(((ParticleSystemRenderer)(_particleRenderer)).trailMaterial) == (UnityEngine.Object)(_runtimeMaterial))
				{
					goto __obf_state_369_9;
				}
				goto IL_0113;
			__obf_state_369_default:
				if ((UnityEngine.Object)(_graphic) != (UnityEngine.Object)(null))
				{
					goto __obf_state_369_5;
				}
				goto IL_0088;
			__obf_state_369_2:
				((Graphic)(_graphic)).material = (Material)(_originalGraphicMaterial);
				goto IL_0088;
			__obf_state_369_0:
				((Renderer)(_renderer)).sharedMaterials = (_originalRendererMaterials);
				goto IL_0134;
			__obf_state_369_6:
				if ((UnityEngine.Object)(_particleRenderer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_369_3;
				}
				goto IL_0113;
			__obf_state_369_3:
				if ((UnityEngine.Object)(_originalParticleTrailMaterial) != (UnityEngine.Object)(null))
				{
					goto __obf_state_369_8;
				}
				goto IL_0113;
			__obf_state_369_11:
				if ((UnityEngine.Object)(_renderer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_369_4;
				}
				goto IL_0134;
			__obf_state_369_7:
				if ((UnityEngine.Object)(((Graphic)(_graphic)).material) == (UnityEngine.Object)(_runtimeMaterial))
				{
					goto __obf_state_369_2;
				}
				goto IL_0088;
			__obf_state_369_5:
				if ((UnityEngine.Object)(_runtimeMaterial) != (UnityEngine.Object)(null))
				{
					goto __obf_state_369_7;
				}
				goto IL_0088;
			__obf_state_369_9:
				((ParticleSystemRenderer)(_particleRenderer)).trailMaterial = (Material)(_originalParticleTrailMaterial);
				goto IL_0113;
			__obf_state_369_4:
				if (_originalRendererMaterials != null)
				{
					goto __obf_state_369_0;
				}
				goto IL_0134;
			__obf_state_369_10:
				{
					_originalGraphicMaterial = null;
					_originalRendererMaterials = null;
					_originalParticleTrailMaterial = null;
					return;
				}
			IL_0134:
				goto __obf_state_369_6;
			IL_0113:
				goto __obf_state_369_10;
			IL_0088:
				goto __obf_state_369_11;


		}

		private void OnTransformParentChanged()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Graphic)(_graphic)).SetMaterialDirty();
					return;
				}
				((UIAnimationAssistant)(this)).RefreshMaskState();
				if ((UnityEngine.Object)(_graphic) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void RefreshMaskState()
		{
			int num = 0;
			UIAnimationAssistant uIAnimationAssistant3 = default;
			Transform transform = default;
			UIAnimationAssistant uIAnimationAssistant = default;
			object maskOnParent = default;
			while (true)
			{
				UIAnimationAssistant uIAnimationAssistant2;
				object obj;
				switch (num)
				{
				case 3:
					uIAnimationAssistant2 = uIAnimationAssistant3;
					obj = ((UnityEngine.Component)(transform)).GetComponentInParent<Mask>();
					goto IL_0082;
				case 1:
					uIAnimationAssistant2 = uIAnimationAssistant3;
					obj = null;
					goto IL_0082;
				case 2:
					{
						uIAnimationAssistant._maskOnParent = (Mask)maskOnParent;
						_hasActiveMask = ((UIAnimationAssistant)(this)).HasActiveMask();
						return;
					}
					IL_0082:
					maskOnParent = obj;
					uIAnimationAssistant = uIAnimationAssistant2;
					num = 2;
					continue;
				}
				_maskOnSelf = ((UnityEngine.Component)(this)).GetComponent<Mask>();
				transform = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
				if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					uIAnimationAssistant3 = this;
					num = 1;
				}
				else
				{
					uIAnimationAssistant3 = this;
					num = 3;
				}
			}
		}

		private void RefreshMaskActivation()
		{
			bool flag = default;
						goto __obf_state_370_default;
			__obf_state_370_2:
				((Graphic)(_graphic)).SetMaterialDirty();
				return;
			__obf_state_370_default:
				flag = ((UIAnimationAssistant)(this)).HasActiveMask();
				if (_hasActiveMask == flag)
				{
					return;
				}
				goto __obf_state_370_0;
			__obf_state_370_0:
				_hasActiveMask = flag;
				if ((UnityEngine.Object)(_graphic) != (UnityEngine.Object)(null))
				{
					goto __obf_state_370_2;
				}
				return;


		}

		internal bool HasActiveMask()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((Behaviour)(_maskOnParent)).isActiveAndEnabled;
				case 1:
					if (!((Behaviour)(_maskOnSelf)).isActiveAndEnabled)
					{
						goto IL_0085;
					}
					num = 5;
					break;
				default:
					if ((UnityEngine.Object)(_maskOnSelf) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0085;
				case 0:
					num = ((!(UnityEngine.Object)(_maskOnParent) != (UnityEngine.Object)(null)) ? 4 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_0085:
					num = 0;
					break;
				}
			}
		}

		private void ClearMaskState()
		{
			_maskOnSelf = null;
			_maskOnParent = null;
			_hasActiveMask = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_skipMaterialModifier = (byte)(0) != 0;
		}

		private void ReleaseRuntimeMaterial()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_runtimeMaterial) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					MaterialPool<UIAnimationAssistant>.PutMaterial((Material)(_runtimeMaterial));
					_runtimeMaterial = null;
					_runtimeSourceMaterial = null;
					return;
				}
				num = 0;
			}
		}

		private static Vector2 FlipModeToVector(FlipMode mode)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					return new Vector2(1913848805, 1908845755);
				case 2:
					return new Vector2(1908845755, 1913848805);
				case 0:
					return new Vector2(1908845755, 1908845755);
				case 1:
					return Vector2.zero;
				}
				num = ExprUtility.Subtract(((int)mode), (1)) switch
				{
					0 => 2, 
					1 => 3, 
					2 => 0, 
					_ => 1, 
				};
			}
		}

		private static Vector4 BuildFlipVector(FlipMode first, FlipMode second)
		{
			Vector2 vector = UIAnimationAssistant.FlipModeToVector((UIAnimationAssistant.FlipMode)((int)first));
			Vector2 vector2 = UIAnimationAssistant.FlipModeToVector((UIAnimationAssistant.FlipMode)((int)second));
			return new Vector4(vector.x, vector.y, vector2.x, vector2.y);
		}

		private static Vector2 RotationAngleToVector(float angle)
		{
			float num = ExprUtility.Multiply((angle), (-290689601));
			return new Vector2(Mathf.Sin((num)), Mathf.Cos((num)));
		}

		private void CacheCurrentValues()
		{
			((UIAnimationAssistant)(this)).CollectDirtyGroups();
		}

		private PropDirty CollectDirtyGroups()
		{
			return (PropDirty)ExprUtility.Or((ExprUtility.Or(((int)(((UIAnimationAssistant)(this)).CacheMain() | ((UIAnimationAssistant)(this)).CacheMask() | ((UIAnimationAssistant)(this)).CacheFlowLight() | ((UIAnimationAssistant)(this)).CacheDissolve() | ((UIAnimationAssistant)(this)).CacheWarp() | ((UIAnimationAssistant)(this)).CacheFault() | ((UIAnimationAssistant)(this)).CacheColorSeparation())), ((int)((UIAnimationAssistant)(this)).CacheSequence()))), ((int)((UIAnimationAssistant)(this)).CacheDither()));
		}

		private unsafe PropDirty CacheMain()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (PropDirty)(0);
				case 0:
					return (PropDirty)(1);
				}
				num = ((UIAnimationAssistant.UpdateColorCache((mainColor), ref mainColorOld) | UIAnimationAssistant.UpdateBoolCache(((colMixing ? ((byte)1) : ((byte)0))) != 0, ref colMixingOld) | UIAnimationAssistant.UpdateColorCache((color2), ref color2Old) | UIAnimationAssistant.UpdateFloatCache((mainSaturation), ref mainSaturationOld) | UIAnimationAssistant.UpdateScaleOffsetCache((mainTexXScale), (mainTexYScale), (mainTexX), (mainTexY), ref mainTexXScaleOld, ref mainTexYScaleOld, ref mainTexXOld, ref mainTexYOld) | UIAnimationAssistant.UpdateScrollCache((mainTexRollingX), (mainTexRollingY), (mainTexRotation), ref mainTexRollingXOld, ref mainTexRollingYOld, ref mainTexRotationOld) | UIAnimationAssistant.UpdateBoolCache(((flipTex ? ((byte)1) : ((byte)0))) != 0, ref flipTexOld) | UIAnimationAssistant.UpdateFlipCache((UIAnimationAssistant.FlipMode)((int)flipMainTex), (UIAnimationAssistant.FlipMode)((int)flipMask), ref flipMainTexOld, ref flipMaskOld)) ? 0 : 2);
			}
		}

		private unsafe PropDirty CacheMask()
		{
			int num = 2;
			int num43 = default;
			int num8 = default;
			int num52 = default;
			int num51 = default;
			int num40 = default;
			int num44 = default;
			int num45 = default;
			bool flag = default;
			int num22 = default;
			int num24 = default;
			int num25 = default;
			int num3 = default;
			int num10 = default;
			int num11 = default;
			int num12 = default;
			int num50 = default;
			int num49 = default;
			int num32 = default;
			int num47 = default;
			int num15 = default;
			int num13 = default;
			int num27 = default;
			int num35 = default;
			int num36 = default;
			int num20 = default;
			int num21 = default;
			int num6 = default;
			int num7 = default;
			while (true)
			{
				int num16;
				int num14;
				int num29;
				int num30;
				int num42;
				int num37;
				int num38;
				int num23;
				int num9;
				int num31;
				int num33;
				int num39;
				int num41;
				int num46;
				int num48;
				int num26;
				int num28;
				int num2;
				int num4;
				int num17;
				int num18;
				int num5;
				switch (num)
				{
				case 19:
					num16 = num43;
					num14 = 0;
					goto IL_05c7;
				case 15:
					num29 = num8;
					num30 = (UIAnimationAssistant.UpdateApproxCache((gradationPow), ref gradationPowOld) ? 1 : 0);
					goto IL_0591;
				case 21:
				{
					int num54 = num52 | num51;
					if (maskGroup)
					{
						num40 = num54;
						num = 18;
					}
					else
					{
						num40 = num54;
						num = 7;
					}
					break;
				}
				case 16:
					num42 = ExprUtility.Or((num44), (num45));
					if (flag)
					{
						num43 = num42;
						num = 29;
						break;
					}
					goto IL_05ba;
				case 26:
					num29 = num8;
					num30 = 0;
					goto IL_0591;
				case 8:
					num16 = num43;
					num14 = (UIAnimationAssistant.UpdateApproxTripleCache((circleRadius), (circleThickness), (circleHardness), ref circleRadiusOld, ref circleThicknessOld, ref circleHardnessOld) ? 1 : 0);
					goto IL_05c7;
				case 3:
					num37 = num22;
					num38 = 0;
					goto IL_04ef;
				case 25:
					num23 = ExprUtility.Or((num24), (num25));
					if (flag)
					{
						num3 = num23;
						num = 17;
						break;
					}
					goto IL_0518;
				case 22:
					num9 = ExprUtility.Or((num10), (num11));
					if (flag)
					{
						num12 = num9;
						num = 12;
						break;
					}
					goto IL_054e;
				case 31:
				{
					int num53 = ExprUtility.Or((num50), (num49));
					if (maskGroup)
					{
						num32 = num53;
						num = 20;
					}
					else
					{
						num32 = num53;
						num = 32;
					}
					break;
				}
				case 32:
					num31 = num32;
					num33 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0474;
				case 18:
					num39 = num40;
					num41 = (((uint)programMask > (uint)(0)) ? 1 : 0);
					goto IL_049d;
				case 28:
					num46 = num47;
					num48 = (UIAnimationAssistant.UpdateApproxCache(((float)programMask), ref programMaskOld) ? 1 : 0);
					goto IL_044c;
				default:
				{
					bool flag2 = UIAnimationAssistant.UpdateBoolCache(((maskGroup ? ((byte)1) : ((byte)0))) != 0, ref maskGroupOld);
					if (maskGroup)
					{
						num47 = (flag2 ? 1 : 0);
						num = 28;
					}
					else
					{
						num47 = (flag2 ? 1 : 0);
						num = 27;
					}
					break;
				}
				case 27:
					num46 = num47;
					num48 = 0;
					goto IL_044c;
				case 11:
					if ((num15 | num13) == 0)
					{
						num = 24;
						break;
					}
					return (PropDirty)2;
				case 24:
					return (PropDirty)(0);
				case 9:
					num26 = num27;
					num28 = 0;
					goto IL_04c6;
				case 29:
					num42 = num43;
					if (programMask == (ProgramMaskMode)3)
					{
						num43 = num42;
						num = 8;
						break;
					}
					goto IL_05ba;
				case 14:
					num37 = num22;
					num38 = (UIAnimationAssistant.UpdateBoolCache(((reverseMask ? ((byte)1) : ((byte)0))) != 0, ref reverseMaskOld) ? 1 : 0);
					goto IL_04ef;
				case 7:
					num39 = num40;
					num41 = 0;
					goto IL_049d;
				case 17:
					num23 = num3;
					if (programMask == (ProgramMaskMode)(1))
					{
						num3 = num23;
						num = 1;
						break;
					}
					goto IL_0518;
				case 0:
				{
					int num34 = num35;
					flag = (byte)num36 != 0;
					if (flag)
					{
						num27 = num34;
						num = 10;
					}
					else
					{
						num27 = num34;
						num = 9;
					}
					break;
				}
				case 1:
					num2 = num3;
					num4 = (UIAnimationAssistant.UpdateFloatPairCache((maskScope), (softMask), ref maskScopeOld, ref softMaskOld) ? 1 : 0);
					goto IL_0525;
				case 20:
					num31 = num32;
					num33 = (UIAnimationAssistant.UpdateScaleOffsetCache((maskTexXScale), (maskTexYScale), (maskTexX), (maskTexY), ref maskTexXScaleOld, ref maskTexYScaleOld, ref maskTexXOld, ref maskTexYOld) ? 1 : 0);
					goto IL_0474;
				case 12:
					num9 = num12;
					if (programMask == (ProgramMaskMode)2)
					{
						num12 = num9;
						num = 23;
						break;
					}
					goto IL_054e;
				case 10:
					num26 = num27;
					num28 = (UIAnimationAssistant.UpdateScaleOffsetCache((programMaskXScale), (programMaskYScale), (programMaskX), (programMaskY), ref programMaskXScaleOld, ref programMaskYScaleOld, ref programMaskXOld, ref programMaskYOld) ? 1 : 0);
					goto IL_04c6;
				case 23:
					num17 = num12;
					num18 = (UIAnimationAssistant.UpdateBoolCache(((hardMask ? ((byte)1) : ((byte)0))) != 0, ref hardMaskOld) ? 1 : 0);
					goto IL_055b;
				case 5:
				{
					int num19 = ExprUtility.Or((num20), (num21));
					if (flag)
					{
						num22 = num19;
						num = 14;
					}
					else
					{
						num22 = num19;
						num = 3;
					}
					break;
				}
				case 4:
					num17 = num12;
					num18 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_055b;
				case 30:
					num5 = num8;
					if (programMask == (ProgramMaskMode)2)
					{
						num8 = num5;
						num = 15;
						break;
					}
					goto IL_0584;
				case 13:
					num5 = ExprUtility.Or((num6), (num7));
					if (flag)
					{
						num8 = num5;
						num = 30;
						break;
					}
					goto IL_0584;
				case 6:
					{
						num2 = num3;
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0525;
					}
					IL_05c7:
					num13 = num14;
					num15 = num16;
					num = 11;
					break;
					IL_0584:
					num8 = num5;
					num = 26;
					break;
					IL_054e:
					num12 = num9;
					num = 4;
					break;
					IL_055b:
					num7 = num18;
					num6 = num17;
					num = 13;
					break;
					IL_0525:
					num11 = num4;
					num10 = num2;
					num = 22;
					break;
					IL_0518:
					num3 = num23;
					num = 6;
					break;
					IL_04ef:
					num25 = num38;
					num24 = num37;
					num = 25;
					break;
					IL_04c6:
					num21 = num28;
					num20 = num26;
					num = 5;
					break;
					IL_0591:
					num45 = num30;
					num44 = num29;
					num = 16;
					break;
					IL_05ba:
					num43 = num42;
					num = 19;
					break;
					IL_044c:
					num49 = num48;
					num50 = num46;
					num = 31;
					break;
					IL_049d:
					num36 = num41;
					num35 = num39;
					num = 0;
					break;
					IL_0474:
					num51 = num33;
					num52 = num31;
					num = 21;
					break;
				}
			}
		}

		private unsafe PropDirty CacheFlowLight()
		{
			int num = 1;
			int num12 = default;
			int num14 = default;
			int num7 = default;
			int num10 = default;
			int num9 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				int num11;
				int num13;
				int num15;
				int num6;
				int num8;
				switch (num)
				{
				case 2:
					num11 = num12;
					num13 = num14;
					num15 = (UIAnimationAssistant.UpdateScaleOffsetCache((flowLightMaskXScale), (flowLightMaskYScale), (flowLightMaskX), (flowLightMaskY), ref flowLightMaskXScaleOld, ref flowLightMaskYScaleOld, ref flowLightMaskXOld, ref flowLightMaskYOld) ? 1 : 0);
					goto IL_015f;
				default:
				{
					bool flag3 = UIAnimationAssistant.UpdateBoolCache(((flowLightGroup ? ((byte)1) : ((byte)0))) != 0, ref flowLightGroupOld);
					if (flowLightGroup)
					{
						num7 = (flag3 ? 1 : 0);
						num = 6;
					}
					else
					{
						num7 = (flag3 ? 1 : 0);
						num = 0;
					}
					break;
				}
				case 4:
				{
					int num16 = num10;
					bool flag = (byte)num9 != 0;
					bool flag2 = flag;
					if (flowLightGroup)
					{
						num14 = (flag2 ? 1 : 0);
						num12 = num16;
						num = 2;
					}
					else
					{
						num14 = (flag2 ? 1 : 0);
						num12 = num16;
						num = 5;
					}
					break;
				}
				case 5:
					num11 = num12;
					num13 = num14;
					num15 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_015f;
				case 6:
					num6 = num7;
					num8 = (UIAnimationAssistant.UpdateScaleOffsetCache((flowLightTexXScale), (flowLightTexYScale), (flowLightTexX), (flowLightTexY), ref flowLightTexXScaleOld, ref flowLightTexYScaleOld, ref flowLightTexXOld, ref flowLightTexYOld) ? 1 : 0);
					goto IL_0133;
				case 0:
					num6 = num7;
					num8 = 0;
					goto IL_0133;
				case 3:
					{
						int num2 = num3;
						bool flag = (byte)ExprUtility.Or((num4), (num5)) != 0;
						flag = (byte)ExprUtility.Or((flag ? 1 : 0), (UIAnimationAssistant.UpdateFlipCache((UIAnimationAssistant.FlipMode)((int)flipFlowLightTex), (UIAnimationAssistant.FlipMode)((int)flipFlowLightMaskTex), ref flipFlowLightTexOld, ref flipFlowLightMaskTexOld) ? 1 : 0)) != 0;
						return UIAnimationAssistant.GetDirtyGroup((((byte)num2)) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (UIAnimationAssistant.PropDirty)(4));
					}
					IL_0133:
					num9 = num8;
					num10 = num6;
					num = 4;
					break;
					IL_015f:
					num5 = num15;
					num4 = num13;
					num3 = num11;
					num = 3;
					break;
				}
			}
		}

		private unsafe PropDirty CacheDissolve()
		{
			int num = 5;
			int num22 = default;
			int num21 = default;
			int num6 = default;
			int num19 = default;
			int num18 = default;
			int num11 = default;
			int num9 = default;
			int num7 = default;
			int num16 = default;
			int num17 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				int num23;
				int num24;
				int num25;
				int num13;
				int num14;
				int num12;
				int num10;
				int num8;
				switch (num)
				{
				case 7:
					num23 = num22;
					num24 = num21;
					num25 = 0;
					goto IL_01d7;
				case 4:
					num13 = num6;
					num14 = 0;
					goto IL_017c;
				case 8:
					num13 = num6;
					num14 = (UIAnimationAssistant.UpdateScaleOffsetCache((dissolveTexXScale), (dissolveTexYScale), (dissolveTexX), (dissolveTexY), ref dissolveTexXScaleOld, ref dissolveTexYScaleOld, ref dissolveTexXOld, ref dissolveTexYOld) ? 1 : 0);
					goto IL_017c;
				case 9:
					num12 = num19;
					num10 = num18;
					num8 = (UIAnimationAssistant.UpdateScaleOffsetCache((dissolveMaskXScale), (dissolveMaskYScale), (dissolveMaskX), (dissolveMaskY), ref dissolveMaskXScaleOld, ref dissolveMaskYScaleOld, ref dissolveMaskXOld, ref dissolveMaskYOld) ? 1 : 0);
					goto IL_01a8;
				case 0:
					num12 = num19;
					num10 = num18;
					num8 = 0;
					goto IL_01a8;
				case 1:
					num23 = num22;
					num24 = num21;
					num25 = (UIAnimationAssistant.UpdateFloatCache((dissolveValue), ref dissolveValueOld) ? 1 : 0);
					goto IL_01d7;
				case 3:
				{
					int num20 = num11;
					bool flag = (byte)(num9 | num7) != 0;
					bool flag4 = flag;
					if (dissolveGroup)
					{
						num21 = (flag4 ? 1 : 0);
						num22 = num20;
						num = 1;
					}
					else
					{
						num21 = (flag4 ? 1 : 0);
						num22 = num20;
						num = 7;
					}
					break;
				}
				case 2:
				{
					int num15 = num16;
					bool flag = (byte)num17 != 0;
					bool flag3 = flag;
					if (dissolveGroup)
					{
						num18 = (flag3 ? 1 : 0);
						num19 = num15;
						num = 9;
					}
					else
					{
						num18 = (flag3 ? 1 : 0);
						num19 = num15;
						num = 0;
					}
					break;
				}
				default:
				{
					bool flag2 = UIAnimationAssistant.UpdateBoolCache(((dissolveGroup ? ((byte)1) : ((byte)0))) != 0, ref dissolveGroupOld);
					if (dissolveGroup)
					{
						num6 = (flag2 ? 1 : 0);
						num = 8;
					}
					else
					{
						num6 = (flag2 ? 1 : 0);
						num = 4;
					}
					break;
				}
				case 6:
					{
						int num2 = num3;
						bool flag = (byte)ExprUtility.Or((num4), (num5)) != 0;
						flag |= UIAnimationAssistant.UpdateFlipCache((UIAnimationAssistant.FlipMode)((int)flipDissolveTex), (UIAnimationAssistant.FlipMode)((int)flipDissolveMask), ref flipDissolveTexOld, ref flipDissolveMaskOld);
						return UIAnimationAssistant.GetDirtyGroup((((byte)num2)) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (UIAnimationAssistant.PropDirty)(8));
					}
					IL_01a8:
					num7 = num8;
					num9 = num10;
					num11 = num12;
					num = 3;
					break;
					IL_017c:
					num17 = num14;
					num16 = num13;
					num = 2;
					break;
					IL_01d7:
					num5 = num25;
					num4 = num24;
					num3 = num23;
					num = 6;
					break;
				}
			}
		}

		private unsafe PropDirty CacheWarp()
		{
			int num = 7;
			int num13 = default;
			int num12 = default;
			int num18 = default;
			int num19 = default;
			int num20 = default;
			int num21 = default;
			int num22 = default;
			int num7 = default;
			int num10 = default;
			int num11 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				int num23;
				int num24;
				int num25;
				int num16;
				int num15;
				int num14;
				int num6;
				int num8;
				switch (num)
				{
				case 5:
					num23 = num13;
					num24 = num12;
					num25 = 0;
					goto IL_019c;
				case 8:
				{
					int num17 = num18;
					bool flag = (byte)(num19 | num20) != 0;
					bool flag3 = flag;
					if (wrapGroup)
					{
						num21 = (flag3 ? 1 : 0);
						num22 = num17;
						num = 9;
					}
					else
					{
						num21 = (flag3 ? 1 : 0);
						num22 = num17;
						num = 4;
					}
					break;
				}
				case 4:
					num16 = num22;
					num15 = num21;
					num14 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01cb;
				default:
				{
					bool flag4 = UIAnimationAssistant.UpdateBoolCache(((wrapGroup ? ((byte)1) : ((byte)0))) != 0, ref warpGroupOld);
					if (wrapGroup)
					{
						num7 = (flag4 ? 1 : 0);
						num = 6;
					}
					else
					{
						num7 = (flag4 ? 1 : 0);
						num = 1;
					}
					break;
				}
				case 6:
					num6 = num7;
					num8 = (UIAnimationAssistant.UpdateScaleOffsetCache((warpTexXScale), (warpTexYScale), (warpTexX), (warpTexY), ref warpTexXScaleOld, ref warpTexYScaleOld, ref warpTexXOld, ref warpTexYOld) ? 1 : 0);
					goto IL_0170;
				case 0:
					num23 = num13;
					num24 = num12;
					num25 = (UIAnimationAssistant.UpdateFloatCache((warpIntensity), ref warpIntensityOld) ? 1 : 0);
					goto IL_019c;
				case 9:
					num16 = num22;
					num15 = num21;
					num14 = (UIAnimationAssistant.UpdateFloatPairCache((warpIntensityU), (warpIntensityV), ref warpIntensityUOld, ref warpIntensityVOld) ? 1 : 0);
					goto IL_01cb;
				case 3:
				{
					int num9 = num10;
					bool flag = (byte)num11 != 0;
					bool flag2 = flag;
					if (wrapGroup)
					{
						num12 = (flag2 ? 1 : 0);
						num13 = num9;
						num = 0;
					}
					else
					{
						num12 = (flag2 ? 1 : 0);
						num13 = num9;
						num = 5;
					}
					break;
				}
				case 1:
					num6 = num7;
					num8 = 0;
					goto IL_0170;
				case 2:
					{
						int num2 = num3;
						bool flag = (byte)(num4 | num5) != 0;
						flag |= UIAnimationAssistant.UpdateFlipCache((UIAnimationAssistant.FlipMode)((int)flipWarpTex), ref flipWarpTexOld);
						return UIAnimationAssistant.GetDirtyGroup((((byte)num2)) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (UIAnimationAssistant.PropDirty)(16));
					}
					IL_01cb:
					num5 = num14;
					num4 = num15;
					num3 = num16;
					num = 2;
					break;
					IL_0170:
					num11 = num8;
					num10 = num6;
					num = 3;
					break;
					IL_019c:
					num20 = num25;
					num19 = num24;
					num18 = num23;
					num = 8;
					break;
				}
			}
		}

		private unsafe PropDirty CacheFault()
		{
			int num = 7;
			int num24 = default;
			int num26 = default;
			int num32 = default;
			int num33 = default;
			int num34 = default;
			int num18 = default;
			int num19 = default;
			int num20 = default;
			int num21 = default;
			int num22 = default;
			int num12 = default;
			int num7 = default;
			int num9 = default;
			int num15 = default;
			int num16 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				int num23;
				int num25;
				int num27;
				int num28;
				int num29;
				int num30;
				int num6;
				int num8;
				int num10;
				int num11;
				int num13;
				switch (num)
				{
				case 1:
					num23 = num24;
					num25 = num26;
					num27 = (UIAnimationAssistant.UpdateFloatPairCache((faultIntensityU), (faultIntensityV), ref faultIntensityUOld, ref faultIntensityVOld) ? 1 : 0);
					goto IL_0255;
				case 9:
				{
					int num31 = num32;
					bool flag = (byte)(num33 | num34) != 0;
					bool flag5 = flag;
					if (faultGroup)
					{
						num26 = (flag5 ? 1 : 0);
						num24 = num31;
						num = 1;
					}
					else
					{
						num26 = (flag5 ? 1 : 0);
						num24 = num31;
						num = 0;
					}
					break;
				}
				case 12:
				{
					int num17 = num18;
					bool flag = (byte)(num19 | num20) != 0;
					bool flag3 = flag;
					if (faultGroup)
					{
						num21 = (flag3 ? 1 : 0);
						num22 = num17;
						num = 10;
					}
					else
					{
						num21 = (flag3 ? 1 : 0);
						num22 = num17;
						num = 4;
					}
					break;
				}
				case 4:
					num28 = num22;
					num29 = num21;
					num30 = 0;
					goto IL_0226;
				default:
				{
					bool flag4 = UIAnimationAssistant.UpdateBoolCache(((faultGroup ? ((byte)1) : ((byte)0))) != 0, ref faultGroupOld);
					if (faultGroup)
					{
						num12 = (flag4 ? 1 : 0);
						num = 5;
					}
					else
					{
						num12 = (flag4 ? 1 : 0);
						num = 8;
					}
					break;
				}
				case 6:
					num6 = num7;
					num8 = num9;
					num10 = (UIAnimationAssistant.UpdateFloatCache((faultIntensity), ref faultIntensityOld) ? 1 : 0);
					goto IL_01f7;
				case 0:
					num23 = num24;
					num25 = num26;
					num27 = 0;
					goto IL_0255;
				case 8:
					num11 = num12;
					num13 = 0;
					goto IL_01cb;
				case 10:
					num28 = num22;
					num29 = num21;
					num30 = (UIAnimationAssistant.UpdateBoolCache(((faultDirection ? ((byte)1) : ((byte)0))) != 0, ref faultDirectionOld) ? 1 : 0);
					goto IL_0226;
				case 3:
				{
					int num14 = num15;
					bool flag = (byte)num16 != 0;
					bool flag2 = flag;
					if (faultGroup)
					{
						num9 = (flag2 ? 1 : 0);
						num7 = num14;
						num = 6;
					}
					else
					{
						num9 = (flag2 ? 1 : 0);
						num7 = num14;
						num = 11;
					}
					break;
				}
				case 5:
					num11 = num12;
					num13 = (UIAnimationAssistant.UpdateScaleOffsetCache((faultTexXScale), (faultTexYScale), (faultTexX), (faultTexY), ref faultTexXScaleOld, ref faultTexYScaleOld, ref faultTexXOld, ref faultTexYOld) ? 1 : 0);
					goto IL_01cb;
				case 11:
					num6 = num7;
					num8 = num9;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01f7;
				case 2:
					{
						int num2 = num3;
						bool flag = (byte)(num4 | num5) != 0;
						return UIAnimationAssistant.GetDirtyGroup((((byte)num2)) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (UIAnimationAssistant.PropDirty)(32));
					}
					IL_01cb:
					num16 = num13;
					num15 = num11;
					num = 3;
					break;
					IL_01f7:
					num20 = num10;
					num19 = num8;
					num18 = num6;
					num = 12;
					break;
					IL_0255:
					num5 = num27;
					num4 = num25;
					num3 = num23;
					num = 2;
					break;
					IL_0226:
					num34 = num30;
					num33 = num29;
					num32 = num28;
					num = 9;
					break;
				}
			}
		}

		private unsafe PropDirty CacheColorSeparation()
		{
			int num = 5;
			int num7 = default;
			int num9 = default;
			int num11 = default;
			int num15 = default;
			int num14 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				int num6;
				int num8;
				int num10;
				int num12;
				int num13;
				switch (num)
				{
				case 4:
					num6 = num7;
					num8 = num9;
					num10 = (UIAnimationAssistant.UpdateFloatCache((separationIntensityV), ref separationIntensityVOld) ? 1 : 0);
					goto IL_00fc;
				case 1:
					num12 = num11;
					num13 = (UIAnimationAssistant.UpdateFloatCache((separationIntensityU), ref separationIntensityUOld) ? 1 : 0);
					goto IL_00d0;
				case 3:
					num12 = num11;
					num13 = 0;
					goto IL_00d0;
				case 2:
				{
					int num16 = num15;
					bool flag = (byte)num14 != 0;
					bool flag3 = flag;
					if (colorSeparationGroup)
					{
						num9 = (flag3 ? 1 : 0);
						num7 = num16;
						num = 4;
					}
					else
					{
						num9 = (flag3 ? 1 : 0);
						num7 = num16;
						num = 0;
					}
					break;
				}
				default:
				{
					bool flag2 = UIAnimationAssistant.UpdateBoolCache(((colorSeparationGroup ? ((byte)1) : ((byte)0))) != 0, ref colorSeparationGroupOld);
					if (colorSeparationGroup)
					{
						num11 = (flag2 ? 1 : 0);
						num = 1;
					}
					else
					{
						num11 = (flag2 ? 1 : 0);
						num = 3;
					}
					break;
				}
				case 0:
					num6 = num7;
					num8 = num9;
					num10 = 0;
					goto IL_00fc;
				case 6:
					{
						int num2 = num3;
						bool flag = (byte)ExprUtility.Or((num4), (num5)) != 0;
						return UIAnimationAssistant.GetDirtyGroup((((byte)num2)) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (UIAnimationAssistant.PropDirty)(64));
					}
					IL_00d0:
					num14 = num13;
					num15 = num12;
					num = 2;
					break;
					IL_00fc:
					num5 = num10;
					num4 = num8;
					num3 = num6;
					num = 6;
					break;
				}
			}
		}

		private unsafe PropDirty CacheSequence()
		{
			int num = 0;
			bool flag2 = default;
			int num7 = default;
			bool flag4 = default;
			int num11 = default;
			int num9 = default;
			int num8 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				int num3;
				int num5;
				int num6;
				switch (num)
				{
				case 11:
					flag2 = (byte)num7 != 0;
					num = (sequenceFrameGroup ? 7 : 9);
					break;
				case 1:
					sequenceMainRow = Mathf.Max((1), (sequenceMainRow));
					sequenceMainColumn = Mathf.Max((1), (sequenceMainColumn));
					sequenceManualFrame = Mathf.Max((ExprUtility.Multiply((-1691519837), (0))), (sequenceManualFrame));
					sequenceMainRowOld = sequenceMainRow;
					sequenceMainColumnOld = sequenceMainColumn;
					sequenceMainTimeOld = sequenceMainTime;
					sequenceManualFrameOld = sequenceManualFrame;
					flag4 = (byte)(1) != 0;
					goto IL_0154;
				case 5:
					if (sequenceMainColumn == sequenceMainColumnOld)
					{
						num = 4;
						break;
					}
					goto IL_015f;
				case 7:
					num2 = (sequenceMain ? 1 : 0);
					goto IL_02c4;
				case 13:
					if (ExprUtility.And((num11), (flag2 ? 1 : 0)) != 0)
					{
						num = 1;
						break;
					}
					goto IL_0154;
				case 4:
					if (Mathf.Approximately((sequenceMainTime), (sequenceMainTimeOld)))
					{
						num = 2;
						break;
					}
					goto IL_015f;
				case 12:
				{
					int num10 = num9;
					bool flag3 = (byte)num8 != 0;
					flag4 = (byte)((uint)num10 | (flag3 ? 1u : 0u)) != 0;
					if (sequenceMainRow == sequenceMainRowOld)
					{
						num = 5;
						break;
					}
					goto IL_015f;
				}
				case 14:
					num3 = num4;
					num5 = 0;
					goto IL_02a8;
				default:
				{
					bool flag = UIAnimationAssistant.UpdateBoolCache(((sequenceFrameGroup ? ((byte)1) : ((byte)0))) != 0, ref sequenceFrameGroupOld);
					if (sequenceFrameGroup)
					{
						num4 = (flag ? 1 : 0);
						num = 6;
					}
					else
					{
						num4 = (flag ? 1 : 0);
						num = 14;
					}
					break;
				}
				case 8:
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02b7;
				case 2:
					num6 = ((((sequenceManualFrame == sequenceManualFrameOld) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_02b7;
				case 6:
					num3 = num4;
					num5 = (UIAnimationAssistant.UpdateBoolCache(((sequenceMain ? ((byte)1) : ((byte)0))) != 0, ref sequenceMainOld) ? 1 : 0);
					goto IL_02a8;
				case 10:
					return (PropDirty)(0);
				case 9:
					num2 = 0;
					goto IL_02c4;
				case 3:
					{
						return (PropDirty)(128);
					}
					IL_02b7:
					num7 = num6;
					num = 11;
					break;
					IL_02a8:
					num8 = num5;
					num9 = num3;
					num = 12;
					break;
					IL_015f:
					num = 8;
					break;
					IL_0154:
					num = ((!flag4) ? 10 : 3);
					break;
					IL_02c4:
					num11 = num2;
					num = 13;
					break;
				}
			}
		}

		private unsafe PropDirty CacheDither()
		{
			int num = 26;
			int num17 = default;
			int num16 = default;
			int num11 = default;
			int num10 = default;
			int num19 = default;
			int num21 = default;
			int num78 = default;
			int num79 = default;
			int num80 = default;
			int num39 = default;
			int num37 = default;
			int num64 = default;
			int num63 = default;
			int num62 = default;
			bool flag3 = default;
			int num48 = default;
			int num46 = default;
			int num13 = default;
			int num14 = default;
			int num15 = default;
			int num44 = default;
			int num54 = default;
			int num56 = default;
			int num29 = default;
			int num74 = default;
			int num75 = default;
			int num76 = default;
			int num34 = default;
			int num32 = default;
			int num24 = default;
			int num26 = default;
			int num69 = default;
			int num70 = default;
			int num71 = default;
			int num59 = default;
			int num60 = default;
			int num61 = default;
			int num51 = default;
			int num52 = default;
			int num42 = default;
			int num43 = default;
			int num7 = default;
			int num8 = default;
			int num9 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				int num81;
				int num82;
				int num83;
				int num65;
				int num66;
				int num67;
				int num18;
				int num20;
				int num22;
				int num36;
				int num38;
				int num40;
				int num45;
				int num47;
				int num49;
				int num84;
				int num85;
				int num53;
				int num55;
				int num57;
				int num23;
				int num25;
				int num27;
				int num28;
				int num30;
				int num31;
				int num33;
				int num35;
				switch (num)
				{
				case 25:
					num81 = num17;
					num82 = num16;
					num83 = 0;
					goto IL_0513;
				case 0:
					num65 = num11;
					num66 = num10;
					num67 = (UIAnimationAssistant.UpdateScrollCache((ditherDirRollingX), (ditherDirRollingY), (ditherDirRotation), ref ditherDirRollingXOld, ref ditherDirRollingYOld, ref ditherDirRotationOld) ? 1 : 0);
					goto IL_05a0;
				case 20:
					num18 = num19;
					num20 = num21;
					num22 = (UIAnimationAssistant.UpdateColorCache((ditherColor), ref ditherColorOld) ? 1 : 0);
					goto IL_04e4;
				case 18:
				{
					int num77 = num78;
					bool flag = (byte)ExprUtility.Or((num79), (num80)) != 0;
					bool flag10 = flag;
					if (ditherGroup)
					{
						num39 = (flag10 ? 1 : 0);
						num37 = num77;
						num = 17;
					}
					else
					{
						num39 = (flag10 ? 1 : 0);
						num37 = num77;
						num = 28;
					}
					break;
				}
				case 22:
				{
					int num72 = num64;
					bool flag = (byte)(num63 | num62) != 0;
					bool flag8 = flag;
					if (flag3)
					{
						num48 = (flag8 ? 1 : 0);
						num46 = num72;
						num = 16;
					}
					else
					{
						num48 = (flag8 ? 1 : 0);
						num46 = num72;
						num = 30;
					}
					break;
				}
				case 11:
					num65 = num11;
					num66 = num10;
					num67 = 0;
					goto IL_05a0;
				case 17:
					num36 = num37;
					num38 = num39;
					num40 = (UIAnimationAssistant.UpdateBoolCache(((ditherDirOn ? ((byte)1) : ((byte)0))) != 0, ref ditherDirOnOld) ? 1 : 0);
					goto IL_0542;
				case 30:
					num45 = num46;
					num47 = num48;
					num49 = 0;
					goto IL_0571;
				case 8:
				{
					int num12 = num13;
					bool flag = (byte)ExprUtility.Or((num14), (num15)) != 0;
					bool flag4 = flag;
					if (ditherGroup)
					{
						num16 = (flag4 ? 1 : 0);
						num17 = num12;
						num = 6;
					}
					else
					{
						num16 = (flag4 ? 1 : 0);
						num17 = num12;
						num = 25;
					}
					break;
				}
				case 29:
					num84 = num44;
					num85 = (UIAnimationAssistant.UpdateScaleOffsetCache((ditherXScale), (ditherYScale), (ditherX), (ditherY), ref ditherXScaleOld, ref ditherYScaleOld, ref ditherXOld, ref ditherYOld) ? 1 : 0);
					goto IL_0459;
				case 24:
					num84 = num44;
					num85 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0459;
				case 27:
					num53 = num54;
					num55 = num56;
					num57 = 0;
					goto IL_04b5;
				case 4:
					num18 = num19;
					num20 = num21;
					num22 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04e4;
				case 6:
					num81 = num17;
					num82 = num16;
					num83 = (UIAnimationAssistant.UpdateFloatCache((ditherColorRange), ref ditherColorRangeOld) ? 1 : 0);
					goto IL_0513;
				default:
				{
					bool flag11 = UIAnimationAssistant.UpdateBoolCache(((ditherGroup ? ((byte)1) : ((byte)0))) != 0, ref ditherGroupOld);
					if (ditherGroup)
					{
						num29 = (flag11 ? 1 : 0);
						num = 14;
					}
					else
					{
						num29 = (flag11 ? 1 : 0);
						num = 21;
					}
					break;
				}
				case 7:
				{
					int num73 = num74;
					bool flag = (byte)(num75 | num76) != 0;
					bool flag9 = flag;
					if (flag3)
					{
						num34 = (flag9 ? 1 : 0);
						num32 = num73;
						num = 23;
					}
					else
					{
						num34 = (flag9 ? 1 : 0);
						num32 = num73;
						num = 10;
					}
					break;
				}
				case 3:
					num23 = num24;
					num25 = num26;
					num27 = 0;
					goto IL_0486;
				case 12:
				{
					int num68 = num69;
					bool flag = (byte)(num70 | num71) != 0;
					bool flag7 = flag;
					if (ditherGroup)
					{
						num21 = (flag7 ? 1 : 0);
						num19 = num68;
						num = 20;
					}
					else
					{
						num21 = (flag7 ? 1 : 0);
						num19 = num68;
						num = 4;
					}
					break;
				}
				case 13:
				{
					int num58 = num59;
					bool flag = (byte)ExprUtility.Or((num60), (num61)) != 0;
					bool flag6 = flag;
					if (ditherGroup)
					{
						num56 = (flag6 ? 1 : 0);
						num54 = num58;
						num = 15;
					}
					else
					{
						num56 = (flag6 ? 1 : 0);
						num54 = num58;
						num = 27;
					}
					break;
				}
				case 15:
					num53 = num54;
					num55 = num56;
					num57 = (UIAnimationAssistant.UpdateFloatCache((ditherAlpha), ref ditherAlphaOld) ? 1 : 0);
					goto IL_04b5;
				case 2:
				{
					int num50 = num51;
					bool flag = (byte)num52 != 0;
					bool flag5 = flag;
					if (ditherGroup)
					{
						num26 = (flag5 ? 1 : 0);
						num24 = num50;
						num = 19;
					}
					else
					{
						num26 = (flag5 ? 1 : 0);
						num24 = num50;
						num = 3;
					}
					break;
				}
				case 21:
					num28 = num29;
					num30 = 0;
					goto IL_0430;
				case 16:
					num45 = num46;
					num47 = num48;
					num49 = (UIAnimationAssistant.UpdateScaleOffsetCache((ditherDirXScale), (ditherDirYScale), (ditherDirX), (ditherDirY), ref ditherDirXScaleOld, ref ditherDirYScaleOld, ref ditherDirXOld, ref ditherDirYOld) ? 1 : 0);
					goto IL_0571;
				case 5:
				{
					int num41 = num42;
					flag3 = (byte)num43 != 0;
					if (ditherGroup)
					{
						num44 = num41;
						num = 29;
					}
					else
					{
						num44 = num41;
						num = 24;
					}
					break;
				}
				case 28:
					num36 = num37;
					num38 = num39;
					num40 = 0;
					goto IL_0542;
				case 10:
					num31 = num32;
					num33 = num34;
					num35 = 0;
					goto IL_05cf;
				case 23:
					num31 = num32;
					num33 = num34;
					num35 = (UIAnimationAssistant.UpdateFloatCache((ditherDirWidth), ref ditherDirWidthOld) ? 1 : 0);
					goto IL_05cf;
				case 14:
					num28 = num29;
					num30 = (ditherDirOn ? 1 : 0);
					goto IL_0430;
				case 19:
					num23 = num24;
					num25 = num26;
					num27 = (UIAnimationAssistant.UpdateScrollCache((ditherRollingX), (ditherRollingY), (ditherRotation), ref ditherRollingXOld, ref ditherRollingYOld, ref ditherRotationOld) ? 1 : 0);
					goto IL_0486;
				case 9:
				{
					int num6 = num7;
					bool flag = (byte)ExprUtility.Or((num8), (num9)) != 0;
					bool flag2 = flag;
					if (flag3)
					{
						num10 = (flag2 ? 1 : 0);
						num11 = num6;
						num = 0;
					}
					else
					{
						num10 = (flag2 ? 1 : 0);
						num11 = num6;
						num = 11;
					}
					break;
				}
				case 1:
					{
						int num2 = num3;
						bool flag = (byte)(num4 | num5) != 0;
						return UIAnimationAssistant.GetDirtyGroup((((byte)num2)) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (UIAnimationAssistant.PropDirty)(ExprUtility.Multiply((-1546547293), (589040384))));
					}
					IL_05cf:
					num5 = num35;
					num4 = num33;
					num3 = num31;
					num = 1;
					break;
					IL_04e4:
					num15 = num22;
					num14 = num20;
					num13 = num18;
					num = 8;
					break;
					IL_0430:
					num43 = num30;
					num42 = num28;
					num = 5;
					break;
					IL_0571:
					num9 = num49;
					num8 = num47;
					num7 = num45;
					num = 9;
					break;
					IL_0542:
					num62 = num40;
					num63 = num38;
					num64 = num36;
					num = 22;
					break;
					IL_0486:
					num61 = num27;
					num60 = num25;
					num59 = num23;
					num = 13;
					break;
					IL_05a0:
					num76 = num67;
					num75 = num66;
					num74 = num65;
					num = 7;
					break;
					IL_0513:
					num80 = num83;
					num79 = num82;
					num78 = num81;
					num = 18;
					break;
					IL_04b5:
					num71 = num57;
					num70 = num55;
					num69 = num53;
					num = 12;
					break;
					IL_0459:
					num52 = num85;
					num51 = num84;
					num = 2;
					break;
				}
			}
		}

		private static PropDirty GetDirtyGroup(bool switched, bool valuesChanged, PropDirty group)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(switched | valuesChanged))
					{
						break;
					}
					return group;
				case 0:
					return (PropDirty)ExprUtility.Multiply((-1691519837), (0));
				}
				num = 0;
			}
		}

		private static bool UpdateBoolCache(bool value, ref bool cached)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((value != cached) ? 2 : 0);
					break;
				case 2:
					cached = value;
					return (byte)(1) != 0;
				}
			}
		}

		private static bool UpdateFloatCache(float value, ref float cached)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((value == cached) ? 0 : 2);
					break;
				case 2:
					cached = value;
					return (byte)(1) != 0;
				}
			}
		}

		private static bool UpdateApproxCache(float value, ref float cached)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = (Mathf.Approximately((value), (cached)) ? 2 : 0);
					break;
				case 0:
					cached = value;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private static bool UpdateColorCache(Color value, ref Color cached)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((value) == (cached) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					cached = value;
					return (byte)(1) != 0;
				}
			}
		}

		private static bool UpdateFloatPairCache(float a, float b, ref float aOld, ref float bOld)
		{
						goto __obf_state_371_default;
			__obf_state_371_1:
				if (b == bOld)
				{
					goto __obf_state_371_0;
				}
				goto IL_0036;
			__obf_state_371_default:
				if (a == aOld)
				{
					goto __obf_state_371_1;
				}
				goto IL_0036;
			__obf_state_371_0:
				return (byte)(0) != 0;
			__obf_state_371_2:
				{
					aOld = a;
					bOld = b;
					return (byte)(1) != 0;
				}
			IL_0036:
				goto __obf_state_371_2;


		}

		private static bool UpdateApproxTripleCache(float a, float b, float c, ref float aOld, ref float bOld, ref float cOld)
		{
						goto __obf_state_372_default;
			__obf_state_372_3:
				return (byte)(0) != 0;
			__obf_state_372_4:
				if (Mathf.Approximately((c), (cOld)))
				{
					goto __obf_state_372_3;
				}
				goto IL_002e;
			__obf_state_372_default:
				if (Mathf.Approximately((a), (aOld)))
				{
					goto __obf_state_372_0;
				}
				goto IL_002e;
			__obf_state_372_0:
				if (Mathf.Approximately((b), (bOld)))
				{
					goto __obf_state_372_4;
				}
				goto IL_002e;
			__obf_state_372_2:
				{
					aOld = a;
					bOld = b;
					cOld = c;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_002e:
				goto __obf_state_372_2;


		}

		private static bool UpdateScaleOffsetCache(float xScale, float yScale, float x, float y, ref float xScaleOld, ref float yScaleOld, ref float xOld, ref float yOld)
		{
						goto __obf_state_373_default;
			__obf_state_373_4:
				if (yScale == yScaleOld)
				{
					goto __obf_state_373_5;
				}
				goto IL_002e;
			__obf_state_373_2:
				if (y == yOld)
				{
					goto __obf_state_373_0;
				}
				goto IL_002e;
			__obf_state_373_default:
				if (xScale == xScaleOld)
				{
					goto __obf_state_373_4;
				}
				goto IL_002e;
			__obf_state_373_0:
				return (byte)(0) != 0;
			__obf_state_373_5:
				if (x == xOld)
				{
					goto __obf_state_373_2;
				}
				goto IL_002e;
			__obf_state_373_3:
				{
					xScaleOld = xScale;
					yScaleOld = yScale;
					xOld = x;
					yOld = y;
					return (byte)(1) != 0;
				}
			IL_002e:
				goto __obf_state_373_3;


		}

		private static bool UpdateScrollCache(float scrollX, float scrollY, float rotation, ref float scrollXOld, ref float scrollYOld, ref float rotationOld)
		{
						goto __obf_state_374_default;
			__obf_state_374_default:
				if (scrollX == scrollXOld)
				{
					goto __obf_state_374_2;
				}
				goto IL_0053;
			__obf_state_374_1:
				if (Mathf.Approximately((rotation), (rotationOld)))
				{
					goto __obf_state_374_0;
				}
				goto IL_0053;
			__obf_state_374_0:
				return (byte)(0) != 0;
			__obf_state_374_2:
				if (scrollY == scrollYOld)
				{
					goto __obf_state_374_1;
				}
				goto IL_0053;
			__obf_state_374_3:
				{
					scrollXOld = scrollX;
					scrollYOld = scrollY;
					rotationOld = rotation;
					return (byte)(1) != 0;
				}
			IL_0053:
				goto __obf_state_374_3;


		}

		private static bool UpdateFlipCache(FlipMode value, ref FlipMode cached)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((value != cached) ? 1 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					cached = value;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private static bool UpdateFlipCache(FlipMode first, FlipMode second, ref FlipMode firstOld, ref FlipMode secondOld)
		{
						goto __obf_state_375_default;
			__obf_state_375_1:
				return (byte)(0) != 0;
			__obf_state_375_default:
				if (first == firstOld)
				{
					goto __obf_state_375_3;
				}
				goto IL_0031;
			__obf_state_375_3:
				if (second == secondOld)
				{
					goto __obf_state_375_1;
				}
				goto IL_0031;
			__obf_state_375_0:
				{
					firstOld = first;
					secondOld = second;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0031:
				goto __obf_state_375_0;


		}
	}
}
