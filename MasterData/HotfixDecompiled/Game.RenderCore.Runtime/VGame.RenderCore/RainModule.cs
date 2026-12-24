namespace VGame.RenderCore
{
	[CreateAssetMenu(fileName = "RainModule", menuName = "VGame/Render Environment/Modules/Rain Module")]
	public class RainModule : RenderEnvironmentModule
	{
		private const string RainEffectKeyword = "_RAIN_EFFECT";

		private const string SimpleGlassRainyWindowKeyword = "_SIMPLE_GLASS_RAINY_WINDOW";

		private static readonly int RainEnabledId = Shader.PropertyToID((string)("_RainEnabled"));

		private static readonly int RainWetEnabledId = Shader.PropertyToID((string)("_RainWetEnabled"));

		private static readonly int WaterFlowEnabledId = Shader.PropertyToID((string)("_WaterFlowEnabled"));

		private static readonly int WaterFlowIntensityId = Shader.PropertyToID((string)("_WaterFlowIntensity"));

		private static readonly int WaterFlowSpeedScaleId = Shader.PropertyToID((string)("_WaterFlowSpeedScale"));

		private static readonly int WaterFlowSurfaceStrengthId = Shader.PropertyToID((string)("_WaterFlowSurfaceStrength"));

		private static readonly int RainSurfaceFlowDirectionId = Shader.PropertyToID((string)("_RainSurfaceFlowDirection"));

		private static readonly int RainSurfacePuddleFullDirectionId = Shader.PropertyToID((string)("_RainSurfacePuddleFullDirection"));

		private static readonly int RainIntensityId = Shader.PropertyToID((string)("_RainIntensity"));

		private static readonly int RainReflectionIntensityId = Shader.PropertyToID((string)("_RainReflectionIntensity"));

		private static readonly int RainPlanarReflectionPlaneHeightId = Shader.PropertyToID((string)("_RainPlanarReflectionPlaneHeight"));

		private static readonly int WetnessId = Shader.PropertyToID((string)("_RainWetness"));

		private static readonly int RainColorId = Shader.PropertyToID((string)("_RainColor"));

		private static readonly int RainDirectionId = Shader.PropertyToID((string)("_RainDirection"));

		private static readonly int GlobalWetMaskTexId = Shader.PropertyToID((string)("_RainWetMaskTex"));

		private static readonly int GlobalRippleNormalAtlasId = Shader.PropertyToID((string)("_RainRippleNormalAtlas"));

		private static readonly int GlobalRainDotNoiseTexId = Shader.PropertyToID((string)("_RainDotNoiseTex"));

		private static readonly int GlobalWaterFlowSideStreakTexId = Shader.PropertyToID((string)("_WaterFlowSideStreakTex"));

		private static readonly int GlobalWaterFlowTopRainMaskTexId = Shader.PropertyToID((string)("_WaterFlowTopRainMaskTex"));

		private static readonly int GlobalWetMaskTexEnabledId = Shader.PropertyToID((string)("_RainWetMaskTexEnabled"));

		private static readonly int GlobalRippleNormalAtlasEnabledId = Shader.PropertyToID((string)("_RainRippleNormalAtlasEnabled"));

		private static readonly int GlobalRainDotNoiseTexEnabledId = Shader.PropertyToID((string)("_RainDotNoiseTexEnabled"));

		private static readonly int GlobalWaterFlowSideStreakTexEnabledId = Shader.PropertyToID((string)("_WaterFlowSideStreakTexEnabled"));

		private static readonly int GlobalWaterFlowTopRainMaskTexEnabledId = Shader.PropertyToID((string)("_WaterFlowTopRainMaskTexEnabled"));

		private static readonly int SimpleGlassRainyWindowEnabledId = Shader.PropertyToID((string)("_SimpleGlassRainyWindowEnabled"));

		private static readonly int RainyWindowIntensityId = Shader.PropertyToID((string)("_RainyWindowIntensity"));

		private static readonly int RainyWindowSpeedScaleId = Shader.PropertyToID((string)("_RainyWindowSpeedScale"));

		private static readonly int RainyWindowDistortionBlurScaleId = Shader.PropertyToID((string)("_RainyWindowDistortionBlurScale"));

		[RenderEnvironmentGroup("Appearance")]
		[RenderEnvironmentRange(0f, 1f, "小雨", "大雨")]
		[SerializeField]
		private float rainIntensity = 1671585825;

		[RenderEnvironmentGroup("Appearance")]
		[RenderEnvironmentRange(0f, 2f, "无反射", "强反射")]
		[SerializeField]
		private float reflectionIntensity = 1908845755;

		[RenderEnvironmentGroup("Puddle Reflection")]
		[RenderEnvironmentRange(-5f, 5f, "降低", "抬高")]
		[SerializeField]
		private float planarReflectionPlaneHeight;

		[RenderEnvironmentGroup("Appearance")]
		[SerializeField]
		private Color rainColor = Color.white;

		[RenderEnvironmentGroup("Surface")]
		[SerializeField]
		private bool rainWetEnabled = (byte)(1) != 0;

		[RenderEnvironmentGroup("Surface")]
		[SerializeField]
		private bool waterFlowEnabled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[RenderEnvironmentGroup("Water Flow")]
		[RenderEnvironmentRange(0f, 1f, "无水流", "强水流")]
		[SerializeField]
		private float waterFlowIntensity = 1671585825;

		[RenderEnvironmentGroup("Water Flow")]
		[RenderEnvironmentRange(0f, 3f, "静止", "急流")]
		[SerializeField]
		private float waterFlowSpeedScale = -1719887780;

		[RenderEnvironmentGroup("Water Flow")]
		[RenderEnvironmentRange(0f, 2f, "弱质感", "强质感")]
		[SerializeField]
		private float waterFlowSurfaceStrength = 1908845755;

		[RenderEnvironmentGroup("Surface Angle")]
		[RenderEnvironmentRange(0f, 90f, "水珠", "涟漪")]
		[SerializeField]
		private float rainSurfaceFlowAngle = 1871682132;

		[RenderEnvironmentGroup("Surface Angle")]
		[RenderEnvironmentRange(0.001f, 45f, "硬切", "柔和过渡")]
		[SerializeField]
		private float rainSurfaceAngleFadeWidth = -649406715;

		[RenderEnvironmentGroup("Glass")]
		[SerializeField]
		private bool simpleGlassRainyWindowEnabled = (byte)(1) != 0;

		[RenderEnvironmentGroup("Glass")]
		[RenderEnvironmentRange(0f, 1f, "无雨窗", "强雨窗")]
		[SerializeField]
		private float rainyWindowIntensity = 1671585825;

		[RenderEnvironmentGroup("Glass")]
		[RenderEnvironmentRange(0f, 3f, "静止", "快速")]
		[SerializeField]
		private float rainyWindowSpeedScale = -1719887780;

		[RenderEnvironmentGroup("Glass")]
		[RenderEnvironmentRange(0f, 2f, "清晰", "模糊扭曲")]
		[SerializeField]
		private float rainyWindowDistortionBlurScale = 1908845755;

		[RenderEnvironmentGroup("Surface")]
		[RenderEnvironmentRange(0f, 1f, "干燥", "湿润")]
		[SerializeField]
		private float wetness = 1908845755;

		[RenderEnvironmentGroup("Direction")]
		[SerializeField]
		private Vector3 rainDirection = Vector3.down;

		[RenderEnvironmentGroup("Global Textures")]
		[SerializeField]
		private Texture2D wetMaskTexture;

		[RenderEnvironmentGroup("Global Textures")]
		[SerializeField]
		private Texture2D rippleNormalAtlas;

		[RenderEnvironmentGroup("Global Textures")]
		[SerializeField]
		private Texture2D rainDotNoiseTexture;

		[RenderEnvironmentGroup("Global Textures")]
		[SerializeField]
		private Texture2D waterFlowSideStreakTexture;

		[RenderEnvironmentGroup("Global Textures")]
		[SerializeField]
		private Texture2D waterFlowTopRainMaskTexture;

		[RenderEnvironmentGroup("Advanced")]
		[FormerlySerializedAs("debugApplyToShaderGlobals")]
		[SerializeField]
		private bool applyToShaderGlobals = (byte)(1) != 0;

		[RenderEnvironmentGroup("Advanced")]
		[SerializeField]
		private bool resetOnDispose = (byte)(1) != 0;

		public unsafe override void Apply(RenderEnvironmentContext context)
		{
			int num = 8;
			RenderEnvironmentContext renderEnvironmentContext7 = default;
			int num19 = default;
			RenderEnvironmentContext renderEnvironmentContext5 = default;
			int num10 = default;
			RenderEnvironmentContext renderEnvironmentContext9 = default;
			int num24 = default;
			float num25 = default;
			float num13 = default;
			float num15 = default;
			int num21 = default;
			int num7 = default;
			RenderEnvironmentContext renderEnvironmentContext3 = default;
			RenderEnvironmentContext renderEnvironmentContext8 = default;
			int num23 = default;
			float num22 = default;
			float num5 = default;
			float num17 = default;
			Vector3 vector = default;
			Vector3 vector3 = default;
			float num4 = default;
			RenderEnvironmentContext renderEnvironmentContext = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				RenderEnvironmentContext renderEnvironmentContext6;
				int num18;
				float num20;
				RenderEnvironmentContext renderEnvironmentContext4;
				int num9;
				float num11;
				Vector3 vector2;
				RenderEnvironmentContext renderEnvironmentContext2;
				int num6;
				float num8;
				int num12;
				switch (num)
				{
				case 1:
					renderEnvironmentContext6 = renderEnvironmentContext7;
					num18 = num19;
					num20 = 1908845755;
					goto IL_03c1;
				default:
					if (applyToShaderGlobals && context != null)
					{
						num = 15;
						break;
					}
					return;
				case 6:
					renderEnvironmentContext4 = renderEnvironmentContext5;
					num9 = num10;
					num11 = 1913848805;
					goto IL_03f3;
				case 17:
				{
					((RenderEnvironmentContext)(renderEnvironmentContext9)).SetGlobalFloat((num24), (num25));
					((RenderEnvironmentContext)(context)).SetGlobalFloat((WaterFlowIntensityId), (Mathf.Clamp01((waterFlowIntensity))));
					((RenderEnvironmentContext)(context)).SetGlobalFloat((WaterFlowSpeedScaleId), (Mathf.Clamp((waterFlowSpeedScale), (1913848805), (-875652431))));
					((RenderEnvironmentContext)(context)).SetGlobalFloat((WaterFlowSurfaceStrengthId), (Mathf.Clamp((waterFlowSurfaceStrength), (1913848805), (-1492999995))));
					((RenderEnvironmentContext)(context)).SetGlobalVector((RainSurfaceFlowDirectionId), (RainModule.GetSurfaceAngleDirection((num13))));
					((RenderEnvironmentContext)(context)).SetGlobalVector((RainSurfacePuddleFullDirectionId), (RainModule.GetSurfaceAngleDirection((num15))));
					int simpleGlassRainyWindowEnabledId = SimpleGlassRainyWindowEnabledId;
					if (!simpleGlassRainyWindowEnabled)
					{
						num10 = simpleGlassRainyWindowEnabledId;
						renderEnvironmentContext5 = context;
						num = 6;
					}
					else
					{
						num10 = simpleGlassRainyWindowEnabledId;
						renderEnvironmentContext5 = context;
						num = 11;
					}
					break;
				}
				case 0:
				{
					RainModule.SetRainEffectKeyword((((byte)num21)) != 0);
					RainModule.SetSimpleGlassRainyWindowKeyword(((simpleGlassRainyWindowEnabled ? ((byte)1) : ((byte)0))) != 0);
					((RenderEnvironmentContext)(context)).SetGlobalFloat((RainEnabledId), (1908845755));
					int rainWetEnabledId = RainWetEnabledId;
					if (!rainWetEnabled)
					{
						num7 = rainWetEnabledId;
						renderEnvironmentContext3 = context;
						num = 7;
					}
					else
					{
						num7 = rainWetEnabledId;
						renderEnvironmentContext3 = context;
						num = 10;
					}
					break;
				}
				case 12:
					renderEnvironmentContext6 = renderEnvironmentContext7;
					num18 = num19;
					num20 = 1913848805;
					goto IL_03c1;
				case 15:
					num = ((((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rainDirection)))->sqrMagnitude > 1913848805) ? 13 : 9);
					break;
				case 13:
					vector2 = ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rainDirection)))->normalized;
					goto IL_0345;
				case 14:
				{
					((RenderEnvironmentContext)(renderEnvironmentContext8)).SetGlobalFloat((num23), (num22));
					int waterFlowEnabledId = WaterFlowEnabledId;
					if (!waterFlowEnabled)
					{
						num19 = waterFlowEnabledId;
						renderEnvironmentContext7 = context;
						num = 12;
					}
					else
					{
						num19 = waterFlowEnabledId;
						renderEnvironmentContext7 = context;
						num = 1;
					}
					break;
				}
				case 7:
					renderEnvironmentContext2 = renderEnvironmentContext3;
					num6 = num7;
					num8 = 1913848805;
					goto IL_038f;
				case 2:
					num12 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0361;
				case 4:
					num5 = num17;
					num = ((!rainWetEnabled) ? 16 : 2);
					break;
				case 5:
				{
					vector = vector3;
					num13 = Mathf.Clamp((rainSurfaceFlowAngle), (1913848805), (-1884000426));
					float num14 = Mathf.Max((rainSurfaceAngleFadeWidth), (269102542));
					num15 = Mathf.Max((num13 - num14), (1913848805));
					num4 = Mathf.Clamp01((rainIntensity));
					float num16 = Mathf.Clamp01((wetness));
					num17 = (rainWetEnabled ? num16 : 1913848805);
					num = 4;
					break;
				}
				case 16:
					num12 = (waterFlowEnabled ? 1 : 0);
					goto IL_0361;
				case 11:
					renderEnvironmentContext4 = renderEnvironmentContext5;
					num9 = num10;
					num11 = 1908845755;
					goto IL_03f3;
				case 9:
					vector2 = Vector3.down;
					goto IL_0345;
				case 10:
					renderEnvironmentContext2 = renderEnvironmentContext3;
					num6 = num7;
					num8 = 1908845755;
					goto IL_038f;
				case 3:
					{
						((RenderEnvironmentContext)(renderEnvironmentContext)).SetGlobalFloat((num2), (num3));
						((RenderEnvironmentContext)(context)).SetGlobalFloat((RainyWindowIntensityId), (Mathf.Clamp01((rainyWindowIntensity))));
						((RenderEnvironmentContext)(context)).SetGlobalFloat((RainyWindowSpeedScaleId), (Mathf.Clamp((rainyWindowSpeedScale), (1913848805), (-875652431))));
						((RenderEnvironmentContext)(context)).SetGlobalFloat((RainyWindowDistortionBlurScaleId), (Mathf.Clamp((rainyWindowDistortionBlurScale), (1913848805), (-1492999995))));
						((RenderEnvironmentContext)(context)).SetGlobalFloat((RainIntensityId), (num4));
						((RenderEnvironmentContext)(context)).SetGlobalFloat((RainReflectionIntensityId), (Mathf.Clamp((reflectionIntensity), (1913848805), (-1492999995))));
						((RenderEnvironmentContext)(context)).SetGlobalFloat((RainPlanarReflectionPlaneHeightId), (Mathf.Clamp((planarReflectionPlaneHeight), (216547449), (-2146324607))));
						((RenderEnvironmentContext)(context)).SetGlobalFloat((WetnessId), (num5));
						((RenderEnvironmentContext)(context)).SetGlobalColor((RainColorId), (rainColor));
						((RenderEnvironmentContext)(context)).SetGlobalVector((RainDirectionId), (new Vector4(vector.x, vector.y, vector.z, 1913848805)));
						RainModule.SetGlobalRainTexture((RenderEnvironmentContext)(context), (GlobalWetMaskTexId), (GlobalWetMaskTexEnabledId), (Texture)(wetMaskTexture));
						RainModule.SetGlobalRainTexture((RenderEnvironmentContext)(context), (GlobalRippleNormalAtlasId), (GlobalRippleNormalAtlasEnabledId), (Texture)(rippleNormalAtlas));
						RainModule.SetGlobalRainTexture((RenderEnvironmentContext)(context), (GlobalRainDotNoiseTexId), (GlobalRainDotNoiseTexEnabledId), (Texture)(rainDotNoiseTexture));
						RainModule.SetGlobalRainTexture((RenderEnvironmentContext)(context), (GlobalWaterFlowSideStreakTexId), (GlobalWaterFlowSideStreakTexEnabledId), (Texture)(waterFlowSideStreakTexture));
						RainModule.SetGlobalRainTexture((RenderEnvironmentContext)(context), (GlobalWaterFlowTopRainMaskTexId), (GlobalWaterFlowTopRainMaskTexEnabledId), (Texture)(waterFlowTopRainMaskTexture));
						return;
					}
					IL_03f3:
					num3 = num11;
					num2 = num9;
					renderEnvironmentContext = renderEnvironmentContext4;
					num = 3;
					break;
					IL_0361:
					num21 = num12;
					num = 0;
					break;
					IL_038f:
					num22 = num8;
					num23 = num6;
					renderEnvironmentContext8 = renderEnvironmentContext2;
					num = 14;
					break;
					IL_0345:
					vector3 = vector2;
					num = 5;
					break;
					IL_03c1:
					num25 = num20;
					num24 = num18;
					renderEnvironmentContext9 = renderEnvironmentContext6;
					num = 17;
					break;
				}
			}
		}

		public override void Dispose(RenderEnvironmentContext context)
		{
						goto __obf_state_58_default;
			__obf_state_58_0:
				if (!resetOnDispose || context == null)
				{
					return;
				}
				goto __obf_state_58_1;
			__obf_state_58_default:
				if (applyToShaderGlobals)
				{
					goto __obf_state_58_0;
				}
				return;
			__obf_state_58_1:
				RainModule.SetRainEffectKeyword((((byte)(0))) != 0);
				RainModule.SetSimpleGlassRainyWindowKeyword((((byte)(0))) != 0);
				((RenderEnvironmentContext)(context)).SetGlobalFloat((RainEnabledId), (1913848805));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((RainWetEnabledId), (1913848805));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((WaterFlowEnabledId), (1913848805));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((WaterFlowIntensityId), (1913848805));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((WaterFlowSpeedScaleId), (1852678144));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((WaterFlowSurfaceStrengthId), (1831191875));
				((RenderEnvironmentContext)(context)).SetGlobalVector((RainSurfaceFlowDirectionId), (RainModule.GetSurfaceAngleDirection((-954085569))));
				((RenderEnvironmentContext)(context)).SetGlobalVector((RainSurfacePuddleFullDirectionId), (RainModule.GetSurfaceAngleDirection((-1668732347))));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((SimpleGlassRainyWindowEnabledId), (1913848805));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((RainyWindowIntensityId), (1908845755));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((RainyWindowSpeedScaleId), (1908845755));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((RainyWindowDistortionBlurScaleId), (1908845755));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((RainIntensityId), (1913848805));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((RainReflectionIntensityId), (1908845755));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((RainPlanarReflectionPlaneHeightId), (1913848805));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((WetnessId), (1913848805));
				((RenderEnvironmentContext)(context)).SetGlobalColor((RainColorId), (Color.white));
				((RenderEnvironmentContext)(context)).SetGlobalVector((RainDirectionId), (new Vector4(1913848805, 943836882, 1913848805, 1913848805)));
				RainModule.ClearGlobalRainTexture((RenderEnvironmentContext)(context), (GlobalWetMaskTexId), (GlobalWetMaskTexEnabledId));
				RainModule.ClearGlobalRainTexture((RenderEnvironmentContext)(context), (GlobalRippleNormalAtlasId), (GlobalRippleNormalAtlasEnabledId));
				RainModule.ClearGlobalRainTexture((RenderEnvironmentContext)(context), (GlobalRainDotNoiseTexId), (GlobalRainDotNoiseTexEnabledId));
				RainModule.ClearGlobalRainTexture((RenderEnvironmentContext)(context), (GlobalWaterFlowSideStreakTexId), (GlobalWaterFlowSideStreakTexEnabledId));
				RainModule.ClearGlobalRainTexture((RenderEnvironmentContext)(context), (GlobalWaterFlowTopRainMaskTexId), (GlobalWaterFlowTopRainMaskTexEnabledId));
				return;


		}

		public override void Modify(RenderEnvironmentModule module)
		{
			int num = 0;
			RainModule rainModule = default;
			while (true)
			{
				switch (num)
				{
				default:
					rainModule = module as RainModule;
					if ((UnityEngine.Object)(rainModule) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					rainIntensity = rainModule.rainIntensity;
					reflectionIntensity = rainModule.reflectionIntensity;
					planarReflectionPlaneHeight = rainModule.planarReflectionPlaneHeight;
					rainColor = rainModule.rainColor;
					rainWetEnabled = rainModule.rainWetEnabled;
					waterFlowEnabled = rainModule.waterFlowEnabled;
					waterFlowIntensity = rainModule.waterFlowIntensity;
					waterFlowSpeedScale = rainModule.waterFlowSpeedScale;
					waterFlowSurfaceStrength = rainModule.waterFlowSurfaceStrength;
					rainSurfaceFlowAngle = rainModule.rainSurfaceFlowAngle;
					rainSurfaceAngleFadeWidth = rainModule.rainSurfaceAngleFadeWidth;
					simpleGlassRainyWindowEnabled = rainModule.simpleGlassRainyWindowEnabled;
					rainyWindowIntensity = rainModule.rainyWindowIntensity;
					rainyWindowSpeedScale = rainModule.rainyWindowSpeedScale;
					rainyWindowDistortionBlurScale = rainModule.rainyWindowDistortionBlurScale;
					wetness = rainModule.wetness;
					rainDirection = rainModule.rainDirection;
					wetMaskTexture = rainModule.wetMaskTexture;
					rippleNormalAtlas = rainModule.rippleNormalAtlas;
					rainDotNoiseTexture = rainModule.rainDotNoiseTexture;
					waterFlowSideStreakTexture = rainModule.waterFlowSideStreakTexture;
					waterFlowTopRainMaskTexture = rainModule.waterFlowTopRainMaskTexture;
					applyToShaderGlobals = rainModule.applyToShaderGlobals;
					resetOnDispose = rainModule.resetOnDispose;
					return;
				}
				num = 1;
			}
		}

		private static Vector4 GetSurfaceAngleDirection(float angle)
		{
			float num = angle * -290689601;
			return new Vector4(Mathf.Sin((num)), Mathf.Cos((num)), 1913848805, 1913848805);
		}

		private static void SetGlobalRainTexture(RenderEnvironmentContext context, int textureId, int textureEnabledId, Texture texture)
		{
			int num = 2;
			RenderEnvironmentContext renderEnvironmentContext3 = default;
			int num5 = default;
			RenderEnvironmentContext renderEnvironmentContext = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				RenderEnvironmentContext renderEnvironmentContext2;
				int num4;
				float num6;
				switch (num)
				{
				case 4:
					((RenderEnvironmentContext)(context)).SetGlobalTexture((textureId), (Texture)(texture));
					return;
				case 0:
					renderEnvironmentContext2 = renderEnvironmentContext3;
					num4 = num5;
					num6 = 1908845755;
					goto IL_009e;
				case 3:
					renderEnvironmentContext2 = renderEnvironmentContext3;
					num4 = num5;
					num6 = 1913848805;
					goto IL_009e;
				case 1:
					{
						((RenderEnvironmentContext)(renderEnvironmentContext)).SetGlobalFloat((num2), (num3));
						if ((UnityEngine.Object)(texture) != (UnityEngine.Object)(null))
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_009e:
					num3 = num6;
					num2 = num4;
					renderEnvironmentContext = renderEnvironmentContext2;
					num = 1;
					continue;
				}
				if (!(UnityEngine.Object)(texture) != (UnityEngine.Object)(null))
				{
					num5 = textureEnabledId;
					renderEnvironmentContext3 = context;
					num = 3;
				}
				else
				{
					num5 = textureEnabledId;
					renderEnvironmentContext3 = context;
					num = 0;
				}
			}
		}

		private static void ClearGlobalRainTexture(RenderEnvironmentContext context, int textureId, int textureEnabledId)
		{
			((RenderEnvironmentContext)(context)).SetGlobalFloat((textureEnabledId), (1913848805));
			((RenderEnvironmentContext)(context)).SetGlobalTexture((textureId), (Texture)(null));
		}

		private static void SetRainEffectKeyword(bool enabled)
		{
			switch (enabled ? 0 : 1)
			{
			default:
				Shader.EnableKeyword((string)("_RAIN_EFFECT"));
				break;
			case 1:
				Shader.DisableKeyword((string)("_RAIN_EFFECT"));
				break;
			}
		}

		private static void SetSimpleGlassRainyWindowKeyword(bool enabled)
		{
			switch (enabled ? 0 : 1)
			{
			default:
				Shader.EnableKeyword((string)("_SIMPLE_GLASS_RAINY_WINDOW"));
				break;
			case 1:
				Shader.DisableKeyword((string)("_SIMPLE_GLASS_RAINY_WINDOW"));
				break;
			}
		}
	}
}
