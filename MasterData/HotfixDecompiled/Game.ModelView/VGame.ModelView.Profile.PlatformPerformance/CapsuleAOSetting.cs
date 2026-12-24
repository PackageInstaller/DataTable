namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "CapsuleAORenderFeatureSetting", menuName = "性能分级配置文件/CapsuleAORenderFeatureSetting", order = 1)]
	public class CapsuleAOSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CapsuleAORenderFeatureSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<CapsuleAORenderFeatureSettingPair, CapsuleAORenderFeatureSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(CapsuleAORenderFeatureSettingPair p)
			{
				return p.level;
			}

			internal CapsuleAORenderFeatureSettingData <get_customSettingData>b__5_1(CapsuleAORenderFeatureSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private CapsuleAORenderFeatureSettingPair[] _settingPairs;

		private Dictionary<PerformanceLevel, CapsuleAORenderFeatureSettingData> _customSettingData;

		public override string showName => ((PerformanceType)ExprUtility.Xor((-2097817526), (-2097817525))/*cast due to constrained. prefix*/).ToString();

		public Dictionary<PerformanceLevel, CapsuleAORenderFeatureSettingData> customSettingData
		{
			get
			{
				int num = 0;
				Func<CapsuleAORenderFeatureSettingPair, PerformanceLevel> func4 = default;
				CapsuleAORenderFeatureSettingPair[] array3 = default;
				CapsuleAOSetting capsuleAOSetting3 = default;
				CapsuleAOSetting capsuleAOSetting2 = default;
				CapsuleAORenderFeatureSettingPair[] array2 = default;
				Func<CapsuleAORenderFeatureSettingPair, PerformanceLevel> func2 = default;
				Func<CapsuleAORenderFeatureSettingPair, CapsuleAORenderFeatureSettingData> func5 = default;
				Dictionary<PerformanceLevel, CapsuleAORenderFeatureSettingData> result = default;
				while (true)
				{
					CapsuleAOSetting capsuleAOSetting4;
					CapsuleAORenderFeatureSettingPair[] array4;
					Func<CapsuleAORenderFeatureSettingPair, PerformanceLevel> func6;
					Dictionary<PerformanceLevel, CapsuleAORenderFeatureSettingData> dictionary;
					CapsuleAOSetting capsuleAOSetting;
					CapsuleAORenderFeatureSettingPair[] array;
					Func<CapsuleAORenderFeatureSettingPair, PerformanceLevel> func;
					Func<CapsuleAORenderFeatureSettingPair, CapsuleAORenderFeatureSettingData> func3;
					switch (num)
					{
					case 4:
						capsuleAOSetting4 = this;
						array4 = _settingPairs;
						func6 = <>c.<>9__5_0;
						if (func6 == null)
						{
							func4 = func6;
							array3 = array4;
							capsuleAOSetting3 = capsuleAOSetting4;
							num = 3;
							break;
						}
						goto IL_00e5;
					case 2:
						dictionary = (capsuleAOSetting2._customSettingData = ((IEnumerable<CapsuleAORenderFeatureSettingPair>)(array2)).ToDictionary((Func<CapsuleAORenderFeatureSettingPair, PerformanceLevel>)(func2), (Func<CapsuleAORenderFeatureSettingPair, CapsuleAORenderFeatureSettingData>)(func5)));
						goto IL_011b;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 4;
							break;
						}
						goto IL_011b;
					case 3:
						capsuleAOSetting4 = capsuleAOSetting3;
						array4 = array3;
						func6 = (<>c.<>9__5_0 = (CapsuleAORenderFeatureSettingPair p) => p.level);
						goto IL_00e5;
					case 1:
						capsuleAOSetting = capsuleAOSetting3;
						array = array3;
						func = func4;
						func3 = <>c.<>9__5_1;
						if (func3 == null)
						{
							func5 = func3;
							func2 = func;
							array2 = array;
							capsuleAOSetting2 = capsuleAOSetting;
							num = 5;
							break;
						}
						goto IL_0108;
					case 5:
						capsuleAOSetting = capsuleAOSetting2;
						array = array2;
						func = func2;
						func3 = (<>c.<>9__5_1 = (CapsuleAORenderFeatureSettingPair p) => p.data);
						goto IL_0108;
					case 6:
						{
							return result;
						}
						IL_0108:
						func5 = func3;
						func2 = func;
						array2 = array;
						capsuleAOSetting2 = capsuleAOSetting;
						num = 2;
						break;
						IL_00e5:
						func4 = func6;
						array3 = array4;
						capsuleAOSetting3 = capsuleAOSetting4;
						num = 1;
						break;
						IL_011b:
						result = dictionary;
						num = 6;
						break;
					}
				}
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 3;
			CapsuleAORenderFeature capsuleAORenderFeature = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					capsuleAORenderFeature = ((IEnumerable<CapsuleAORenderFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<CapsuleAORenderFeature>())).FirstOrDefault();
					num = ((!(UnityEngine.Object)(capsuleAORenderFeature) == (UnityEngine.Object)(null)) ? 2 : 4);
					break;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset == null) ? 1 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
				{
					CapsuleAORenderFeatureSettingData capsuleAORenderFeatureSettingData = ((CapsuleAOSetting)(this)).customSettingData[level];
					((ScriptableRendererFeature)(capsuleAORenderFeature)).SetActive(((capsuleAORenderFeatureSettingData.enable ? ((byte)1) : ((byte)0))) != 0);
					((ScriptableRendererFeature)(capsuleAORenderFeature)).SetActive(((capsuleAORenderFeatureSettingData.enable ? ((byte)1) : ((byte)0))) != 0);
					capsuleAORenderFeature.settings.enable = capsuleAORenderFeatureSettingData.enable;
					capsuleAORenderFeature.settings.Quality = capsuleAORenderFeatureSettingData.Quality;
					capsuleAORenderFeature.settings.ScreenScale = capsuleAORenderFeatureSettingData.ScreenScale;
					capsuleAORenderFeature.settings.AOScale = capsuleAORenderFeatureSettingData.AOScale;
					return (byte)(1) != 0;
				}
				}
			}
		}

		public CapsuleAOSetting()
		{
			CapsuleAORenderFeatureSettingPair[] array = new CapsuleAORenderFeatureSettingPair[5];
			array[0] = new CapsuleAORenderFeatureSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new CapsuleAORenderFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[1] = new CapsuleAORenderFeatureSettingPair
			{
				level = (PerformanceLevel)3,
				data = new CapsuleAORenderFeatureSettingData((byte)(1) != 0)
			};
			array[2] = new CapsuleAORenderFeatureSettingPair
			{
				level = (PerformanceLevel)2,
				data = new CapsuleAORenderFeatureSettingData((byte)(1) != 0)
			};
			array[3] = new CapsuleAORenderFeatureSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new CapsuleAORenderFeatureSettingData((byte)(1) != 0)
			};
			array[4] = new CapsuleAORenderFeatureSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new CapsuleAORenderFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
