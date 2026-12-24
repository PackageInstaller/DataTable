namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "CSMSetting", menuName = "性能分级配置文件/CSMSetting", order = 1)]
	public class CSMSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSMSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<CSMSettingPair, CSMSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(CSMSettingPair p)
			{
				return p.level;
			}

			internal CSMSettingData <get_customSettingData>b__5_1(CSMSettingPair p)
			{
				return p.data;
			}
		}

		public CSMSettingData data;

		private Dictionary<PerformanceLevel, CSMSettingData> _customSettingData;

		[SerializeField]
		private CSMSettingPair[] _settingPairs;

		private const int AdaptiveMinShadowmapResolution = 512;

		private const float AdaptiveShadowDistanceFactor = 0.6f;

		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)3;
				return performanceType.ToString();
			}
		}

		public Dictionary<PerformanceLevel, CSMSettingData> customSettingData
		{
			get
			{
				int num = 1;
				CSMSetting cSMSetting2 = default;
				CSMSettingPair[] array2 = default;
				Func<CSMSettingPair, PerformanceLevel> func2 = default;
				Func<CSMSettingPair, CSMSettingData> func5 = default;
				Func<CSMSettingPair, PerformanceLevel> func6 = default;
				CSMSettingPair[] array4 = default;
				CSMSetting cSMSetting4 = default;
				Dictionary<PerformanceLevel, CSMSettingData> result = default;
				while (true)
				{
					CSMSetting cSMSetting3;
					CSMSettingPair[] array3;
					Func<CSMSettingPair, PerformanceLevel> func3;
					Func<CSMSettingPair, CSMSettingData> func4;
					Dictionary<PerformanceLevel, CSMSettingData> dictionary;
					CSMSetting cSMSetting;
					CSMSettingPair[] array;
					Func<CSMSettingPair, PerformanceLevel> func;
					switch (num)
					{
					case 3:
						cSMSetting3 = cSMSetting2;
						array3 = array2;
						func3 = func2;
						func4 = <>c.<>9__5_1;
						if (func4 == null)
						{
							func5 = func4;
							func6 = func3;
							array4 = array3;
							cSMSetting4 = cSMSetting3;
							num = 0;
							break;
						}
						goto IL_010b;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 6;
							break;
						}
						goto IL_011e;
					case 0:
						cSMSetting3 = cSMSetting4;
						array3 = array4;
						func3 = func6;
						func4 = (<>c.<>9__5_1 = (CSMSettingPair p) => p.data);
						goto IL_010b;
					case 2:
						dictionary = (cSMSetting4._customSettingData = ((IEnumerable<CSMSettingPair>)(array4)).ToDictionary((Func<CSMSettingPair, PerformanceLevel>)(func6), (Func<CSMSettingPair, CSMSettingData>)(func5)));
						goto IL_011e;
					case 4:
						cSMSetting = cSMSetting2;
						array = array2;
						func = (<>c.<>9__5_0 = (CSMSettingPair p) => p.level);
						goto IL_00e8;
					case 6:
						cSMSetting = this;
						array = _settingPairs;
						func = <>c.<>9__5_0;
						if (func == null)
						{
							func2 = func;
							array2 = array;
							cSMSetting2 = cSMSetting;
							num = 4;
							break;
						}
						goto IL_00e8;
					case 5:
						{
							return result;
						}
						IL_00e8:
						func2 = func;
						array2 = array;
						cSMSetting2 = cSMSetting;
						num = 3;
						break;
						IL_010b:
						func5 = func4;
						func6 = func3;
						array4 = array3;
						cSMSetting4 = cSMSetting3;
						num = 2;
						break;
						IL_011e:
						result = dictionary;
						num = 5;
						break;
					}
				}
			}
		}

		public override void RefreshSetting(bool b)
		{
			int num = 2;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CustomSetting)(this)).ApplyCustomSettingLevel((PerformanceLevel)((int)((CustomSetting)(this)).level));
					return;
				case 0:
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).supportsMainLightShadows = (((byte)(0))) != 0;
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).maxAdditionalLightsCount = (4);
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).supportsAdditionalLightShadows = (((byte)(0))) != 0;
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).maxAdditionalLightsCount = (ExprUtility.Add((2018297415), (-2018297411)));
					return;
				}
				universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
				if ((UnityEngine.Object)(universalRenderPipelineAsset) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = ((!b) ? 0 : 1);
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 1;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = ((!(UnityEngine.Object)(universalRenderPipelineAsset) == (UnityEngine.Object)(null)) ? 2 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
				{
					CSMSettingData cSMSettingData = ((CSMSetting)(this)).customSettingData[level];
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).mainLightRenderingMode = (LightRenderingMode)((int)cSMSettingData.mainLightRenderingMode);
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).supportsMainLightShadows = ((cSMSettingData.supportsMainLightShadows ? ((byte)1) : ((byte)0))) != 0;
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).mainLightShadowmapResolution = ((int)cSMSettingData.mainLightShadowmapResolution);
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).additionalLightsRenderingMode = (LightRenderingMode)((int)cSMSettingData.additionalLightsRenderingMode);
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).maxAdditionalLightsCount = (cSMSettingData.maxAdditionalLightsCount);
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).supportsAdditionalLightShadows = ((cSMSettingData.supportsAdditionalLightShadows ? ((byte)1) : ((byte)0))) != 0;
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).additionalLightsShadowmapResolution = ((int)cSMSettingData.additionalLightsShadowmapResolution);
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).additionalLightsCookieResolutionPublic = (LightCookieResolution)((int)cSMSettingData.additionalLightsCookieResolutionPublic);
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).shadowDistance = (cSMSettingData.shadowDistance);
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).shadowCascadeCount = (cSMSettingData.shadowCascadeCount);
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).supportsSoftShadows = ((cSMSettingData.supportsSoftShadows ? ((byte)1) : ((byte)0))) != 0;
					Log.LogInfo((string)("ApplyShadow : {0}  {1}"), (UnityEngine.ShadowQuality)((int)QualitySettings.shadows), (UnityEngine.ShadowResolution)((int)QualitySettings.shadowResolution));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				}
			}
		}

		public override bool ApplyAdaptiveDownLevel(PerformanceLevel baseLevel, PerformanceLevel targetLevel)
		{
			int num = 4;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					if (!(UnityEngine.Object)(universalRenderPipelineAsset) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_006f;
				default:
					num = ((!((CustomSetting)(this)).ApplyCustomSettingLevel((PerformanceLevel)((int)baseLevel))) ? 2 : 3);
					break;
				case 0:
					if (((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).supportsMainLightShadows)
					{
						num = 1;
						break;
					}
					goto IL_006f;
				case 1:
					{
						int num2 = Mathf.Max((1), (baseLevel - targetLevel));
						((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).mainLightShadowmapResolution = (Mathf.Max((512), (((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).mainLightShadowmapResolution >> (num2 & (31)))));
						UniversalRenderPipelineAsset universalRenderPipelineAsset2 = universalRenderPipelineAsset;
						((UniversalRenderPipelineAsset)(universalRenderPipelineAsset2)).shadowDistance = (ExprUtility.Multiply((((UniversalRenderPipelineAsset)(universalRenderPipelineAsset2)).shadowDistance), (Mathf.Pow((-1889653745), (num2)))));
						Log.LogInfo((string)("[AdaptiveLodMgr] CSM 降档：shadowmap={0} distance={1}"), (((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).mainLightShadowmapResolution), (((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).shadowDistance));
						return (byte)(1) != 0;
					}
					IL_006f:
					num = 5;
					break;
				}
			}
		}

		public CSMSetting()
		{
			CSMSettingPair[] array = new CSMSettingPair[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = new CSMSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new CSMSettingData()
			};
			array[1] = new CSMSettingPair
			{
				level = (PerformanceLevel)3,
				data = new CSMSettingData()
			};
			array[2] = new CSMSettingPair
			{
				level = (PerformanceLevel)2,
				data = new CSMSettingData()
			};
			array[3] = new CSMSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new CSMSettingData()
			};
			array[ExprUtility.Add((2018297415), (-2018297411))] = new CSMSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0)),
				data = new CSMSettingData()
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
