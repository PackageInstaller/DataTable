namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "UpSamplingLevelSetting", menuName = "性能分级配置文件/UpSamplingLevelSetting", order = 1)]
	public class UpSamplingLevelSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<UpSamplingLevelSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<UpSamplingLevelSettingPair, UpSamplingLevelSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(UpSamplingLevelSettingPair p)
			{
				return p.level;
			}

			internal UpSamplingLevelSettingData <get_customSettingData>b__5_1(UpSamplingLevelSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private UpSamplingLevelSettingPair[] _settingPairs;

		private Dictionary<PerformanceLevel, UpSamplingLevelSettingData> _customSettingData;

		public override string showName => "UpSamplingLevel";

		public Dictionary<PerformanceLevel, UpSamplingLevelSettingData> customSettingData
		{
			get
			{
				int num = 5;
				UpSamplingLevelSetting upSamplingLevelSetting3 = default;
				UpSamplingLevelSettingPair[] array3 = default;
				UpSamplingLevelSetting upSamplingLevelSetting2 = default;
				UpSamplingLevelSettingPair[] array2 = default;
				Func<UpSamplingLevelSettingPair, PerformanceLevel> func2 = default;
				Func<UpSamplingLevelSettingPair, UpSamplingLevelSettingData> func5 = default;
				Func<UpSamplingLevelSettingPair, PerformanceLevel> func4 = default;
				Dictionary<PerformanceLevel, UpSamplingLevelSettingData> result = default;
				while (true)
				{
					UpSamplingLevelSetting upSamplingLevelSetting4;
					UpSamplingLevelSettingPair[] array4;
					Func<UpSamplingLevelSettingPair, PerformanceLevel> func6;
					Dictionary<PerformanceLevel, UpSamplingLevelSettingData> dictionary;
					UpSamplingLevelSetting upSamplingLevelSetting;
					UpSamplingLevelSettingPair[] array;
					Func<UpSamplingLevelSettingPair, PerformanceLevel> func;
					Func<UpSamplingLevelSettingPair, UpSamplingLevelSettingData> func3;
					switch (num)
					{
					case 0:
						upSamplingLevelSetting4 = upSamplingLevelSetting3;
						array4 = array3;
						func6 = (<>c.<>9__5_0 = (UpSamplingLevelSettingPair p) => p.level);
						goto IL_00e2;
					case 4:
						dictionary = (upSamplingLevelSetting2._customSettingData = ((IEnumerable<UpSamplingLevelSettingPair>)(array2)).ToDictionary((Func<UpSamplingLevelSettingPair, PerformanceLevel>)(func2), (Func<UpSamplingLevelSettingPair, UpSamplingLevelSettingData>)(func5)));
						goto IL_0118;
					case 1:
						upSamplingLevelSetting4 = this;
						array4 = _settingPairs;
						func6 = <>c.<>9__5_0;
						if (func6 == null)
						{
							func4 = func6;
							array3 = array4;
							upSamplingLevelSetting3 = upSamplingLevelSetting4;
							num = 0;
							break;
						}
						goto IL_00e2;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 1;
							break;
						}
						goto IL_0118;
					case 6:
						upSamplingLevelSetting = upSamplingLevelSetting3;
						array = array3;
						func = func4;
						func3 = <>c.<>9__5_1;
						if (func3 == null)
						{
							func5 = func3;
							func2 = func;
							array2 = array;
							upSamplingLevelSetting2 = upSamplingLevelSetting;
							num = 3;
							break;
						}
						goto IL_0105;
					case 3:
						upSamplingLevelSetting = upSamplingLevelSetting2;
						array = array2;
						func = func2;
						func3 = (<>c.<>9__5_1 = (UpSamplingLevelSettingPair p) => p.data);
						goto IL_0105;
					case 2:
						{
							return result;
						}
						IL_0118:
						result = dictionary;
						num = 2;
						break;
						IL_0105:
						func5 = func3;
						func2 = func;
						array2 = array;
						upSamplingLevelSetting2 = upSamplingLevelSetting;
						num = 4;
						break;
						IL_00e2:
						func4 = func6;
						array3 = array4;
						upSamplingLevelSetting3 = upSamplingLevelSetting4;
						num = 6;
						break;
					}
				}
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 0;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset == null) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).upscalingFilter = (UpscalingFilterSelection)((int)((UpSamplingLevelSetting)(this)).customSettingData[level].filter);
					return (byte)(1) != 0;
				}
			}
		}

		public UpSamplingLevelSetting()
		{
			UpSamplingLevelSettingPair[] array = new UpSamplingLevelSettingPair[5];
			array[0] = new UpSamplingLevelSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new UpSamplingLevelSettingData((byte)(1) != 0)
			};
			array[1] = new UpSamplingLevelSettingPair
			{
				level = (PerformanceLevel)3,
				data = new UpSamplingLevelSettingData((byte)(1) != 0)
			};
			array[2] = new UpSamplingLevelSettingPair
			{
				level = (PerformanceLevel)2,
				data = new UpSamplingLevelSettingData((byte)(1) != 0)
			};
			array[3] = new UpSamplingLevelSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new UpSamplingLevelSettingData((byte)(1) != 0)
			};
			array[4] = new UpSamplingLevelSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0)),
				data = new UpSamplingLevelSettingData((byte)(1) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
