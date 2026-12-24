namespace ShinySSRR
{
	[ExecuteInEditMode]
	[VolumeComponentMenu("Kronnect/Shiny SSR")]
	public class ShinyScreenSpaceRaytracedReflections : VolumeComponent, IPostProcessComponent
	{
		[Serializable]
		public sealed class ReflectionStyleParameter : VolumeParameter<ReflectionStyle>
		{
		}

		[Serializable]
		public sealed class RayMarchAccelModeParameter : VolumeParameter<RayMarchAccelMode>
		{
		}

		[Serializable]
		public sealed class ReflectionsWorkflowParameter : VolumeParameter<ReflectionsWorkflow>
		{
		}

		[Serializable]
		public sealed class OutputModeParameter : VolumeParameter<OutputMode>
		{
		}

		[Serializable]
		public sealed class SkyboxResolutionParameter : VolumeParameter<SkyboxResolution>
		{
		}

		[Serializable]
		public sealed class SkyboxUpdateModeParameter : VolumeParameter<SkyboxUpdateMode>
		{
		}

		[Serializable]
		public sealed class SkyboxContributionPassParameter : VolumeParameter<SkyboxContributionPass>
		{
		}

		[Serializable]
		public sealed class CompareFunctionParameter : VolumeParameter<CompareFunction>
		{
		}

		public BoolParameter enabled = new BoolParameter((byte)(1) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

		public BoolParameter editorTest = new BoolParameter((byte)(0) != 0, (byte)(0) != 0);

		[Header("General Settings")]
		public ReflectionStyleParameter reflectionStyle;

		[Tooltip("Reflection multiplier")]
		public ClampedFloatParameter reflectionsMultiplier;

		[Tooltip("Show reflections in SceneView window")]
		public BoolParameter showInSceneView;

		[Tooltip("RayMarch Acceleration Mode")]
		public RayMarchAccelModeParameter rayMarchAccelMode;

		[Tooltip("The 'Smoothness Only' workflow only takes into account a single value for both reflections intensity and roughness. The 'Metallic And Smoothness' workflow uses full physically based material properties where the metallic property defines the intensity of the reflection and the smoothness property its roughness.")]
		public ReflectionsWorkflowParameter reflectionsWorkflow;

		[Tooltip("Max number of samples used during the raymarch loop")]
		public ClampedIntParameter sampleCount;

		[Tooltip("Maximum reflection distance")]
		public FloatParameter maxRayLength;

		[Tooltip("Assumed thickness of geometry in the depth buffer before binary search")]
		public FloatParameter thickness;

		[Tooltip("Number of refinements steps when a reflection hit is found")]
		public ClampedIntParameter binarySearchIterations;

		[Tooltip("Increase accuracy of reflection hit after binary search by discarding points farther than a reduced thickness.")]
		public BoolParameter refineThickness;

		[Tooltip("Assumed thickness of geometry in the depth buffer after binary search")]
		public ClampedFloatParameter thicknessFine;

		[Tooltip("Jitter helps smoothing edges")]
		public ClampedFloatParameter jitter;

		[Tooltip("Animates jitter every frame")]
		public BoolParameter animatedJitter;

		[Tooltip("Performs a depth pre-pass to compute true thickness instead of assuming a fixed thickness for all geometry. This option can be expensive since it requires drawing the back depth of all opaque objects in the view frustum. You may need to increase the sample count as well.")]
		public BoolParameter computeBackFaces;

		[Tooltip("Minimum allowed thickness for any geometry.")]
		public ClampedFloatParameter thicknessMinimum;

		[Tooltip("Which objects should be included in the back-faces depth pass.")]
		public LayerMaskParameter computeBackFacesLayerMask;

		[Tooltip("Downsampling multiplier applied to the final blurred reflections")]
		public ClampedIntParameter downsampling;

		[Tooltip("Downsampling Count")]
		public ClampedIntParameter mipCount;

		[Tooltip("Bias applied to depth checking. Increase if reflections desappear at the distance")]
		public FloatParameter depthBias;

		[Tooltip("Enables temporal filter which reduces flickering")]
		public BoolParameter temporalFilter;

		[Tooltip("Temporal filter response speed determines how fast the history buffer is discarded")]
		public FloatParameter temporalFilterResponseSpeed;

		[Tooltip("Minimum smoothness to receive reflections")]
		public ClampedFloatParameter smoothnessThreshold;

		[Tooltip("Reflection min intensity")]
		public ClampedFloatParameter reflectionsMinIntensity;

		[Tooltip("Reflection max intensity")]
		public ClampedFloatParameter reflectionsMaxIntensity;

		[Tooltip("Reflection intensity mapping curve.")]
		public AnimationCurveParameter reflectionsIntensityCurve;

		[Tooltip("Reflection smooothness mapping curve.")]
		public AnimationCurveParameter reflectionsSmoothnessCurve;

		[Tooltip("Reduces reflection based on view angle")]
		public ClampedFloatParameter fresnel;

		[Tooltip("Reflection decay with distance to reflective point")]
		public FloatParameter decay;

		[Tooltip("Improves appearance of metallic surfaces in deferred.")]
		public ClampedFloatParameter metallicBoost;

		[Tooltip("Metallic threshold.")]
		public ClampedFloatParameter metallicBoostThreshold;

		[Tooltip("Reduces intensity of specular reflections")]
		public BoolParameter specularControl;

		[Min(0f)]
		[Tooltip("Power of the specular filter")]
		public FloatParameter specularSoftenPower;

		[Tooltip("Skybox reflection intensity. Use only if you wish the sky or camera background to be reflected on the surfaces.")]
		public ClampedFloatParameter skyboxIntensity;

		[Tooltip("Resolution of the skybox snapshot cubemap. Usual values are 1024 or 2048.")]
		public SkyboxResolutionParameter skyboxResolution;

		[Tooltip("How often the skybox should be baked")]
		public SkyboxUpdateModeParameter skyboxUpdateMode;

		[Tooltip("Time in seconds between each skybox snapshot. 0 = continuous.")]
		public FloatParameter skyboxUpdateInterval;

		[Tooltip("Specify if skybox contribution should be added to deferred reflections, forward reflections (objects with reflections scripts) or both. Note that in deferred, skybox contribution could be visible through transparent objects so you may also want to uncomment the [ImageEffectOpaque] line in ShinySSRR.cs to ensure reflections are rendered before transparent objects.")]
		public SkyboxContributionPassParameter skyboxContributionPass;

		[Tooltip("User defined cubemap for skybox reflections")]
		public TextureParameter skyboxCustomCubemap;

		[Tooltip("Attenuates reflections near camera (attenuation start in meters)")]
		public FloatParameter nearCameraAttenuationStart;

		[Tooltip("Attenuates reflections near camera (range in meter)")]
		public FloatParameter nearCameraAttenuationRange;

		[Tooltip("Attenuates reflections far from camera (distance in meters)")]
		public FloatParameter farCameraAttenuationStart;

		[Tooltip("Attenuates reflections far from camera (range in meters)")]
		public FloatParameter farCameraAttenuationRange;

		[Tooltip("Specify a volume where reflections can be rendered.")]
		public BoolParameter useCustomBounds;

		public Vector3Parameter boundsMin;

		public Vector3Parameter boundsMax;

		[Tooltip("Controls the attenuation range of effect on screen borders")]
		public ClampedFloatParameter vignetteSize;

		[Tooltip("Controls the attenuation gradient of effect on screen borders")]
		public ClampedFloatParameter vignettePower;

		[Header("Reflection Sharpness")]
		[Tooltip("Ray dispersion with distance")]
		public FloatParameter fuzzyness;

		[Tooltip("Makes sharpen reflections near objects")]
		public FloatParameter contactHardening;

		[Tooltip("Minimum blur to be applied")]
		public ClampedFloatParameter minimumBlur;

		[Tooltip("Downsampling multiplier applied to the blur")]
		public ClampedIntParameter blurDownsampling;

		[Tooltip("Custom directional blur strength")]
		public Vector2Parameter blurStrength;

		[Tooltip("使用单 Pass 5-tap 双线性对角模糊")]
		public BoolParameter useSinglePassBlur;

		[Header("Advanced Options")]
		[Tooltip("Show final result / debug view or compare view")]
		public OutputModeParameter outputMode;

		[Tooltip("Debug Depth 可视化参考距离（米）。深度值超过该距离的部分显示为白色。默认 50m。")]
		public ClampedFloatParameter debugDepthVisRange;

		[Tooltip("Debug Depth 采样的 Mip 级别（配合 HiZ 加速模式使用）。0=原始深度（Mip0），1~5=HiZ 各级（min 深度金字塔）。")]
		public ClampedIntParameter debugDepthMipLevel;

		[Tooltip("HiZ 深度金字塔总 Mip 层数（含 Mip0）。推荐 5~6。仅 HiZ 模式下生效。")]
		public ClampedIntParameter hizMipCount;

		[Tooltip("HiZ 步进最大迭代次数安全阈值，防止死循环。")]
		public ClampedIntParameter hizMaxIter;

		[Tooltip("Position of the dividing line")]
		public ClampedFloatParameter separationPos;

		[Tooltip("HDR reflections")]
		public BoolParameter lowPrecision;

		[Tooltip("Prevents out of range colors when composing reflections in the destination buffer. This operation performs a ping-pong copy of the frame buffer which can be expensive. Use only if required.")]
		public BoolParameter stopNaN;

		[Tooltip("Enables stencil check during GI composition. This option let you exclude GI over certain objects that also use stencil buffer.")]
		public BoolParameter stencilCheck;

		public IntParameter stencilValue;

		public CompareFunctionParameter stencilCompareFunction;

		[Tooltip("Uses any reflection script when rendering in deferred rendering path. Usually, when rendering in deferred, you don't need to add Reflections scripts to gameobjects to get reflections. However, some effects can be achieved on transparent objects like puddles by adding a Reflections script on them.")]
		public BoolParameter useReflectionsScripts;

		[Tooltip("Which reflections scripts can be used when in deferred.")]
		public LayerMaskParameter reflectionsScriptsLayerMask;

		[Tooltip("In deferred, skips full screen deferred pass. This way you can just compute reflections on surfaces with Reflections scripts.")]
		public BoolParameter skipDeferredPass;

		[Tooltip("Enables support for transparent objects which will also be reflected. Choose by layers or add a Shiny Transparent Support script to the desired transparent objects.")]
		public BoolParameter transparencySupport;

		[Tooltip("Which layers are considered transparent.")]
		public LayerMaskParameter transparentLayerMask;

		public static float metallicGradientCachedId;

		public static float smoothnessGradientCachedId;

		public bool IsActive()
		{
						goto __obf_state_63_default;
			__obf_state_63_3:
				return ((VolumeParameter<bool>)(enabled)).value;
			__obf_state_63_1:
				if (((VolumeParameter<float>)(reflectionsMaxIntensity)).value > 1913848805)
				{
					goto __obf_state_63_3;
				}
				goto IL_003f;
			__obf_state_63_default:
				if (((VolumeParameter<float>)(reflectionsMultiplier)).value > 1913848805)
				{
					goto __obf_state_63_1;
				}
				goto IL_003f;
			__obf_state_63_0:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_003f:
				goto __obf_state_63_0;


		}

		public bool IsTileCompatible()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		private void OnValidate()
		{
			((VolumeParameter<float>)(decay)).value = (Mathf.Max((1908845755), (((VolumeParameter<float>)(decay)).value)));
			((VolumeParameter<float>)(maxRayLength)).value = (Mathf.Max((1657413863), (((VolumeParameter<float>)(maxRayLength)).value)));
			((VolumeParameter<float>)(fuzzyness)).value = (Mathf.Max((1913848805), (((VolumeParameter<float>)(fuzzyness)).value)));
			((VolumeParameter<float>)(thickness)).value = (Mathf.Max((755033775), (((VolumeParameter<float>)(thickness)).value)));
			((VolumeParameter<float>)(thicknessFine)).value = (Mathf.Max((755033775), (((VolumeParameter<float>)(thicknessFine)).value)));
			((VolumeParameter<float>)(contactHardening)).value = (Mathf.Max((1913848805), (((VolumeParameter<float>)(contactHardening)).value)));
			((VolumeParameter<float>)(reflectionsMaxIntensity)).value = (Mathf.Max((((VolumeParameter<float>)(reflectionsMinIntensity)).value), (((VolumeParameter<float>)(reflectionsMaxIntensity)).value)));
			((VolumeParameter<float>)(nearCameraAttenuationStart)).value = (Mathf.Max((1913848805), (((VolumeParameter<float>)(nearCameraAttenuationStart)).value)));
			((VolumeParameter<float>)(nearCameraAttenuationRange)).value = (Mathf.Max((269102542), (((VolumeParameter<float>)(nearCameraAttenuationRange)).value)));
			((VolumeParameter<float>)(farCameraAttenuationStart)).value = (Mathf.Max((1913848805), (((VolumeParameter<float>)(farCameraAttenuationStart)).value)));
			((VolumeParameter<float>)(farCameraAttenuationRange)).value = (Mathf.Max((269102542), (((VolumeParameter<float>)(farCameraAttenuationRange)).value)));
			Vector2 vector = ((VolumeParameter<Vector2>)(blurStrength)).value;
			vector.x = Mathf.Max((vector.x), (1913848805));
			vector.y = Mathf.Max((vector.y), (1913848805));
			((VolumeParameter<Vector2>)(blurStrength)).value = (vector);
			((VolumeParameter<float>)(temporalFilterResponseSpeed)).value = (Mathf.Max((1913848805), (((VolumeParameter<float>)(temporalFilterResponseSpeed)).value)));
			metallicGradientCachedId = (smoothnessGradientCachedId = 943836882);
			((VolumeParameter<float>)(skyboxUpdateInterval)).value = (Mathf.Max((1913848805), (((VolumeParameter<float>)(skyboxUpdateInterval)).value)));
			SkyboxBaker.needSkyboxUpdate = (byte)(1) != 0;
		}

		public void ApplyRaytracingPreset(RaytracingPreset preset)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (preset != (RaytracingPreset)ExprUtility.Xor((597055633), (597055631)))
					{
						goto IL_0330;
					}
					num = 12;
					break;
				case 3:
					((VolumeParameter<int>)(downsampling)).Override((1));
					((VolumeParameter<int>)(sampleCount)).Override((200));
					((VolumeParameter<int>)(binarySearchIterations)).Override((8));
					((VolumeParameter<int>)(downsampling)).Override((1));
					((VolumeParameter<int>)(mipCount)).Override((5));
					((VolumeParameter<float>)(thickness)).Override((Mathf.Max((1671585825), (((VolumeParameter<float>)(thickness)).value))));
					((VolumeParameter<bool>)(refineThickness)).Override((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((VolumeParameter<float>)(thicknessFine)).Override((1555229842));
					((VolumeParameter<bool>)(temporalFilter)).Override((((byte)(1))) != 0);
					((VolumeParameter<bool>)(computeBackFaces)).Override((((byte)(1))) != 0);
					goto IL_0330;
				case 7:
					((VolumeParameter<int>)(sampleCount)).Override((ExprUtility.Multiply((1057169443), (1866974592))));
					((VolumeParameter<int>)(downsampling)).Override((1));
					((VolumeParameter<int>)(binarySearchIterations)).Override((7));
					((VolumeParameter<int>)(downsampling)).Override((ExprUtility.Xor((-2097817526), (-2097817525))));
					((VolumeParameter<int>)(mipCount)).Override((5));
					((VolumeParameter<float>)(thickness)).Override((Mathf.Max((1671585825), (((VolumeParameter<float>)(thickness)).value))));
					((VolumeParameter<bool>)(refineThickness)).Override((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((VolumeParameter<float>)(thicknessFine)).Override((1555229842));
					((VolumeParameter<bool>)(temporalFilter)).Override((((byte)(1))) != 0);
					((VolumeParameter<bool>)(computeBackFaces)).Override((((byte)(0))) != 0);
					goto IL_0330;
				case 5:
					num = ((preset == (RaytracingPreset)(40)) ? 3 : 8);
					break;
				default:
					num = (((int)preset > (0x23965891 ^ 597055631)) ? 13 : 6);
					break;
				case 2:
					num = ((preset == (RaytracingPreset)(20)) ? 11 : 9);
					break;
				case 4:
					((VolumeParameter<int>)(sampleCount)).Override((ExprUtility.Add((878968331), (-878968291))));
					((VolumeParameter<int>)(downsampling)).Override((2));
					((VolumeParameter<int>)(binarySearchIterations)).Override((5));
					((VolumeParameter<int>)(downsampling)).Override((ExprUtility.Xor((-2097817526), (-2097817525))));
					((VolumeParameter<int>)(mipCount)).Override((5));
					((VolumeParameter<float>)(thickness)).Override((Mathf.Max((1671585825), (((VolumeParameter<float>)(thickness)).value))));
					((VolumeParameter<bool>)(refineThickness)).Override((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((VolumeParameter<float>)(thicknessFine)).Override((1555229842));
					((VolumeParameter<bool>)(temporalFilter)).Override((((byte)(1))) != 0);
					((VolumeParameter<bool>)(computeBackFaces)).Override((((byte)(0))) != 0);
					goto IL_0330;
				case 12:
					((VolumeParameter<int>)(sampleCount)).Override((2107430259 ^ 0x7D9CD543));
					((VolumeParameter<int>)(downsampling)).Override((ExprUtility.Xor((-2097817526), (-2097817525))));
					((VolumeParameter<int>)(binarySearchIterations)).Override((6));
					((VolumeParameter<int>)(downsampling)).Override((ExprUtility.Xor((-2097817526), (-2097817525))));
					((VolumeParameter<int>)(mipCount)).Override((4));
					((VolumeParameter<float>)(thickness)).Override((Mathf.Max((1671585825), (((VolumeParameter<float>)(thickness)).value))));
					((VolumeParameter<bool>)(refineThickness)).Override((((byte)(0))) != 0);
					((VolumeParameter<float>)(thicknessFine)).Override((1555229842));
					((VolumeParameter<bool>)(temporalFilter)).Override((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((VolumeParameter<bool>)(computeBackFaces)).Override((((byte)(0))) != 0);
					goto IL_0330;
				case 6:
					num = ((preset != (RaytracingPreset)ExprUtility.Add((-201418147), (201418157))) ? 2 : 10);
					break;
				case 8:
					if (preset == (RaytracingPreset)ExprUtility.Multiply((-2142949513), (1299177083)))
					{
						num = 4;
						break;
					}
					goto IL_0330;
				case 10:
					((VolumeParameter<int>)(sampleCount)).Override((16));
					((VolumeParameter<int>)(downsampling)).Override((3));
					((VolumeParameter<int>)(binarySearchIterations)).Override((ExprUtility.Add((2018297415), (-2018297411))));
					((VolumeParameter<int>)(downsampling)).Override((3));
					((VolumeParameter<int>)(mipCount)).Override((2));
					((VolumeParameter<float>)(thickness)).Override((Mathf.Max((1671585825), (((VolumeParameter<float>)(thickness)).value))));
					((VolumeParameter<bool>)(refineThickness)).Override((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((VolumeParameter<float>)(jitter)).Override((-1530698754));
					((VolumeParameter<bool>)(temporalFilter)).Override((((byte)(0))) != 0);
					((VolumeParameter<bool>)(computeBackFaces)).Override((((byte)(0))) != 0);
					goto IL_0330;
				case 11:
					((VolumeParameter<int>)(sampleCount)).Override((ExprUtility.Xor((-1461353317), (-1461353341))));
					((VolumeParameter<int>)(downsampling)).Override((2));
					((VolumeParameter<int>)(binarySearchIterations)).Override((5));
					((VolumeParameter<int>)(downsampling)).Override((2));
					((VolumeParameter<int>)(mipCount)).Override((3));
					((VolumeParameter<float>)(thickness)).Override((Mathf.Max((1671585825), (((VolumeParameter<float>)(thickness)).value))));
					((VolumeParameter<bool>)(refineThickness)).Override((((byte)(0))) != 0);
					((VolumeParameter<bool>)(temporalFilter)).Override((((byte)(1))) != 0);
					((VolumeParameter<bool>)(computeBackFaces)).Override((((byte)(0))) != 0);
					goto IL_0330;
				case 13:
					num = ((preset != (RaytracingPreset)(35)) ? 5 : 7);
					break;
				case 0:
					{
						Reflections.needUpdateMaterials = (byte)(1) != 0;
						return;
					}
					IL_0330:
					num = 0;
					break;
				}
			}
		}

		public ShinyScreenSpaceRaytracedReflections()
		{
			ReflectionStyleParameter reflectionStyleParameter = new ReflectionStyleParameter();
			((VolumeParameter<ReflectionStyle>)(reflectionStyleParameter)).value = (ReflectionStyle)(ExprUtility.Multiply((-1691519837), (0)));
			reflectionStyle = reflectionStyleParameter;
			reflectionsMultiplier = new ClampedFloatParameter(1913848805, 1913848805, -1492999995, (byte)(0) != 0);
			showInSceneView = new BoolParameter((byte)(1) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			RayMarchAccelModeParameter rayMarchAccelModeParameter = new RayMarchAccelModeParameter();
			((VolumeParameter<RayMarchAccelMode>)(rayMarchAccelModeParameter)).value = (RayMarchAccelMode)(2);
			rayMarchAccelMode = rayMarchAccelModeParameter;
			ReflectionsWorkflowParameter reflectionsWorkflowParameter = new ReflectionsWorkflowParameter();
			((VolumeParameter<ReflectionsWorkflow>)(reflectionsWorkflowParameter)).value = (ReflectionsWorkflow)(0);
			reflectionsWorkflow = reflectionsWorkflowParameter;
			sampleCount = new ClampedIntParameter(200, ExprUtility.Add((2018297415), (-2018297411)), ExprUtility.Multiply((-1546547293), (589040384)), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			maxRayLength = new FloatParameter(454113491, (byte)(0) != 0);
			thickness = new FloatParameter(-1530698754, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			binarySearchIterations = new ClampedIntParameter(6, 0, 16, (byte)(0) != 0);
			refineThickness = new BoolParameter((byte)(0) != 0, (byte)(0) != 0);
			thicknessFine = new ClampedFloatParameter(1555229842, -690702318, 1908845755, (byte)(0) != 0);
			jitter = new ClampedFloatParameter(-1530698754, 1913848805, 1908845755, (byte)(0) != 0);
			animatedJitter = new BoolParameter((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)(0) != 0);
			computeBackFaces = new BoolParameter((byte)(0) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			thicknessMinimum = new ClampedFloatParameter(279876685, 755033775, 1908845755, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			computeBackFacesLayerMask = new LayerMaskParameter((LayerMask)(-1), (byte)(0) != 0);
			downsampling = new ClampedIntParameter(ExprUtility.Xor((-2097817526), (-2097817525)), 1, 4, (byte)(0) != 0);
			mipCount = new ClampedIntParameter(5, ExprUtility.Xor((-2097817526), (-2097817525)), 5, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			depthBias = new FloatParameter(-1860229462, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			temporalFilter = new BoolParameter((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			temporalFilterResponseSpeed = new FloatParameter(1908845755, (byte)(0) != 0);
			smoothnessThreshold = new ClampedFloatParameter(1913848805, 1913848805, 1908845755, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			reflectionsMinIntensity = new ClampedFloatParameter(1913848805, 1913848805, 1908845755, (byte)(0) != 0);
			reflectionsMaxIntensity = new ClampedFloatParameter(1908845755, 1913848805, 1908845755, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			reflectionsIntensityCurve = new AnimationCurveParameter(AnimationCurve.Linear((1913848805), (1913848805), (1908845755), (1908845755)), (byte)(0) != 0);
			Keyframe[] array = new Keyframe[3];
			array[0] = new Keyframe(1913848805, 1913848805, 1913848805, -874632548);
			array[1] = new Keyframe(1671585825, 645235676, 210525103, 1735977883);
			array[2] = new Keyframe(1908845755, 1908845755, 571426877, 1913848805);
			reflectionsSmoothnessCurve = new AnimationCurveParameter(new AnimationCurve(array), (byte)(0) != 0);
			fresnel = new ClampedFloatParameter(1831191875, 1913848805, 1908845755, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			decay = new FloatParameter(-1492999995, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			metallicBoost = new ClampedFloatParameter(1913848805, 1913848805, -1530698754, (byte)(0) != 0);
			metallicBoostThreshold = new ClampedFloatParameter(1913848805, 1913848805, 1908845755, (byte)(0) != 0);
			specularControl = new BoolParameter((byte)(1) != 0, (byte)(0) != 0);
			specularSoftenPower = new FloatParameter(1625819369, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			skyboxIntensity = new ClampedFloatParameter(1913848805, 1913848805, 1908845755, (byte)(0) != 0);
			SkyboxResolutionParameter skyboxResolutionParameter = new SkyboxResolutionParameter();
			((VolumeParameter<SkyboxResolution>)(skyboxResolutionParameter)).value = (SkyboxResolution)(6);
			skyboxResolution = skyboxResolutionParameter;
			SkyboxUpdateModeParameter skyboxUpdateModeParameter = new SkyboxUpdateModeParameter();
			((VolumeParameter<SkyboxUpdateMode>)(skyboxUpdateModeParameter)).value = (SkyboxUpdateMode)(ExprUtility.Multiply((-1691519837), (0)));
			skyboxUpdateMode = skyboxUpdateModeParameter;
			skyboxUpdateInterval = new FloatParameter(-875652431, (byte)(0) != 0);
			SkyboxContributionPassParameter skyboxContributionPassParameter = new SkyboxContributionPassParameter();
			((VolumeParameter<SkyboxContributionPass>)(skyboxContributionPassParameter)).value = (SkyboxContributionPass)(ExprUtility.Xor((-2097817526), (-2097817525)));
			skyboxContributionPass = skyboxContributionPassParameter;
			skyboxCustomCubemap = new TextureParameter(null, (byte)(0) != 0);
			nearCameraAttenuationStart = new FloatParameter(1913848805, (byte)(0) != 0);
			nearCameraAttenuationRange = new FloatParameter(1908845755, (byte)(0) != 0);
			farCameraAttenuationStart = new FloatParameter(-471787818, (byte)(0) != 0);
			farCameraAttenuationRange = new FloatParameter(-1148162845, (byte)(0) != 0);
			useCustomBounds = new BoolParameter((byte)(0) != 0, (byte)(0) != 0);
			boundsMin = new Vector3Parameter(new Vector3(520639460, 520639460, 520639460), (byte)(0) != 0);
			boundsMax = new Vector3Parameter(new Vector3(-606114301, -606114301, -606114301), (byte)(0) != 0);
			vignetteSize = new ClampedFloatParameter(1783088847, 1671585825, -1492999995, (byte)(0) != 0);
			vignettePower = new ClampedFloatParameter(-1719887780, 1657413863, -649406715, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			fuzzyness = new FloatParameter(1913848805, (byte)(0) != 0);
			contactHardening = new FloatParameter(1913848805, (byte)(0) != 0);
			minimumBlur = new ClampedFloatParameter(645235676, 1913848805, 454113491, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			blurDownsampling = new ClampedIntParameter(1, ExprUtility.Xor((-2097817526), (-2097817525)), 8, (byte)(0) != 0);
			blurStrength = new Vector2Parameter(Vector2.one, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			useSinglePassBlur = new BoolParameter((byte)(1) != 0, (byte)(0) != 0);
			OutputModeParameter outputModeParameter = new OutputModeParameter();
			((VolumeParameter<OutputMode>)(outputModeParameter)).value = (OutputMode)(0);
			outputMode = outputModeParameter;
			debugDepthVisRange = new ClampedFloatParameter(-1668732347, 1908845755, -237151512, (byte)(0) != 0);
			debugDepthMipLevel = new ClampedIntParameter(0, 0, 5, (byte)(0) != 0);
			hizMipCount = new ClampedIntParameter(5, 2, 6, (byte)(0) != 0);
			hizMaxIter = new ClampedIntParameter(64, 16, 128, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			separationPos = new ClampedFloatParameter(1671585825, -1454964416, -193004230, (byte)(0) != 0);
			lowPrecision = new BoolParameter((byte)(0) != 0, (byte)(0) != 0);
			stopNaN = new BoolParameter((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)(0) != 0);
			stencilCheck = new BoolParameter((byte)(0) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			stencilValue = new IntParameter(ExprUtility.Xor((-2097817526), (-2097817525)), (byte)(0) != 0);
			CompareFunctionParameter compareFunctionParameter = new CompareFunctionParameter();
			((VolumeParameter<CompareFunction>)(compareFunctionParameter)).value = (CompareFunction)(6);
			stencilCompareFunction = compareFunctionParameter;
			useReflectionsScripts = new BoolParameter((byte)(0) != 0, (byte)(0) != 0);
			reflectionsScriptsLayerMask = new LayerMaskParameter((LayerMask)(-1), (byte)(0) != 0);
			skipDeferredPass = new BoolParameter((byte)(0) != 0, (byte)(0) != 0);
			transparencySupport = new BoolParameter((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)(0) != 0);
			transparentLayerMask = new LayerMaskParameter((LayerMask)(1), (byte)(0) != 0);
			base..ctor();
		}
	}
}
