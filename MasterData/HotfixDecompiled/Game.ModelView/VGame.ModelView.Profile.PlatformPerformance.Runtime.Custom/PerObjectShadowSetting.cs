namespace VGame.ModelView.Profile.PlatformPerformance.Runtime.Custom
{
	[Serializable]
	[CreateAssetMenu(fileName = "PerObjectShadowFeatureSetting", menuName = "性能分级配置文件/PerObjectShadowFeatureSetting", order = 1)]
	public class PerObjectShadowSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PerObjectShadowFeatureSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<PerObjectShadowFeatureSettingPair, PerObjectShadowFeatureSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(PerObjectShadowFeatureSettingPair p)
			{
				return p.level;
			}

			internal PerObjectShadowFeatureSettingData <get_customSettingData>b__5_1(PerObjectShadowFeatureSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private PerObjectShadowFeatureSettingPair[] _settingPairs;

		private Dictionary<PerformanceLevel, PerObjectShadowFeatureSettingData> _customSettingData;

		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)2;
				return performanceType.ToString();
			}
		}

		public Dictionary<PerformanceLevel, PerObjectShadowFeatureSettingData> customSettingData
		{
			get
			{
				int num = 2;
				PerObjectShadowSetting perObjectShadowSetting4 = default;
				PerObjectShadowFeatureSettingPair[] array4 = default;
				Func<PerObjectShadowFeatureSettingPair, PerformanceLevel> func6 = default;
				Func<PerObjectShadowFeatureSettingPair, PerObjectShadowFeatureSettingData> func2 = default;
				Func<PerObjectShadowFeatureSettingPair, PerformanceLevel> func = default;
				PerObjectShadowFeatureSettingPair[] array = default;
				PerObjectShadowSetting perObjectShadowSetting = default;
				Dictionary<PerformanceLevel, PerObjectShadowFeatureSettingData> result = default;
				while (true)
				{
					PerObjectShadowSetting perObjectShadowSetting2;
					PerObjectShadowFeatureSettingPair[] array2;
					Func<PerObjectShadowFeatureSettingPair, PerformanceLevel> func3;
					Func<PerObjectShadowFeatureSettingPair, PerObjectShadowFeatureSettingData> func4;
					Dictionary<PerformanceLevel, PerObjectShadowFeatureSettingData> dictionary;
					PerObjectShadowSetting perObjectShadowSetting3;
					PerObjectShadowFeatureSettingPair[] array3;
					Func<PerObjectShadowFeatureSettingPair, PerformanceLevel> func5;
					switch (num)
					{
					case 3:
						perObjectShadowSetting2 = perObjectShadowSetting4;
						array2 = array4;
						func3 = func6;
						func4 = <>c.<>9__5_1;
						if (func4 == null)
						{
							func2 = func4;
							func = func3;
							array = array2;
							perObjectShadowSetting = perObjectShadowSetting2;
							num = 4;
							break;
						}
						goto IL_0105;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 0;
							break;
						}
						goto IL_0118;
					case 1:
						perObjectShadowSetting3 = perObjectShadowSetting4;
						array3 = array4;
						func5 = (<>c.<>9__5_0 = (PerObjectShadowFeatureSettingPair p) => p.level);
						goto IL_00e2;
					case 0:
						perObjectShadowSetting3 = this;
						array3 = _settingPairs;
						func5 = <>c.<>9__5_0;
						if (func5 == null)
						{
							func6 = func5;
							array4 = array3;
							perObjectShadowSetting4 = perObjectShadowSetting3;
							num = 1;
							break;
						}
						goto IL_00e2;
					case 4:
						perObjectShadowSetting2 = perObjectShadowSetting;
						array2 = array;
						func3 = func;
						func4 = (<>c.<>9__5_1 = (PerObjectShadowFeatureSettingPair p) => p.data);
						goto IL_0105;
					case 6:
						dictionary = (perObjectShadowSetting._customSettingData = ((IEnumerable<PerObjectShadowFeatureSettingPair>)(array)).ToDictionary((Func<PerObjectShadowFeatureSettingPair, PerformanceLevel>)(func), (Func<PerObjectShadowFeatureSettingPair, PerObjectShadowFeatureSettingData>)(func2)));
						goto IL_0118;
					case 5:
						{
							return result;
						}
						IL_00e2:
						func6 = func5;
						array4 = array3;
						perObjectShadowSetting4 = perObjectShadowSetting3;
						num = 3;
						break;
						IL_0105:
						func2 = func4;
						func = func3;
						array = array2;
						perObjectShadowSetting = perObjectShadowSetting2;
						num = 6;
						break;
						IL_0118:
						result = dictionary;
						num = 5;
						break;
					}
				}
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 0;
			PerObjectShadowFeature perObjectShadowFeature = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					perObjectShadowFeature = ((IEnumerable<PerObjectShadowFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<PerObjectShadowFeature>())).FirstOrDefault();
					num = ((!(UnityEngine.Object)(perObjectShadowFeature) == (UnityEngine.Object)(null)) ? 4 : 1);
					break;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset != null) ? 3 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
				{
					PerObjectShadowFeatureSettingData perObjectShadowFeatureSettingData = ((PerObjectShadowSetting)(this)).customSettingData[level];
					perObjectShadowFeature.settings.enable = perObjectShadowFeatureSettingData.enable;
					perObjectShadowFeature.settings.largeTileCount = perObjectShadowFeatureSettingData.largeTileCount;
					perObjectShadowFeature.settings.largeRoleTextureSize = perObjectShadowFeatureSettingData.largeRoleTextureSize;
					perObjectShadowFeature.settings.mergeShadowRTScale = perObjectShadowFeatureSettingData.mergeShadowRTScale;
					perObjectShadowFeature.settings.PCFRadius = perObjectShadowFeatureSettingData.PCFRadius;
					perObjectShadowFeature.settings.frameRate = perObjectShadowFeatureSettingData.frameRate;
					perObjectShadowFeature.settings.enableTemporalDitherSample = perObjectShadowFeatureSettingData.enableTemporalDitherSample;
					perObjectShadowFeature.settings.enableShadowMerge = perObjectShadowFeatureSettingData.enableShadowMerge;
					perObjectShadowFeature.settings.mainLightDirThreshold = perObjectShadowFeatureSettingData.mainLightDirThreshold;
					return (byte)(1) != 0;
				}
				}
			}
		}

		public static void EnableOptimization(bool enable)
		{
			PerObjectShadowFeature.EnableOptimization = enable;
		}

		public PerObjectShadowSetting()
		{
			PerObjectShadowFeatureSettingPair[] array = new PerObjectShadowFeatureSettingPair[5];
			array[0] = new PerObjectShadowFeatureSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new PerObjectShadowFeatureSettingData((byte)(1) != 0)
			};
			array[1] = new PerObjectShadowFeatureSettingPair
			{
				level = (PerformanceLevel)3,
				data = new PerObjectShadowFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[2] = new PerObjectShadowFeatureSettingPair
			{
				level = (PerformanceLevel)2,
				data = new PerObjectShadowFeatureSettingData((byte)(1) != 0)
			};
			array[3] = new PerObjectShadowFeatureSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new PerObjectShadowFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[4] = new PerObjectShadowFeatureSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new PerObjectShadowFeatureSettingData((byte)(1) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
