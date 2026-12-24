namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "URPLevelSetting", menuName = "性能分级配置文件/URPLevelSetting", order = 1)]
	public class URPLevelSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<URPLevelSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<URPLevelSettingPair, URPLevelSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(URPLevelSettingPair p)
			{
				return p.level;
			}

			internal URPLevelSettingData <get_customSettingData>b__5_1(URPLevelSettingPair p)
			{
				return p.data;
			}
		}

		public URPLevelSettingData data;

		private Dictionary<PerformanceLevel, URPLevelSettingData> _customSettingData;

		[SerializeField]
		private URPLevelSettingPair[] _settingPairs;

		public override string showName => ((PerformanceType)(11)/*cast due to constrained. prefix*/).ToString();

		public Dictionary<PerformanceLevel, URPLevelSettingData> customSettingData
		{
			get
			{
				int num = 2;
				URPLevelSetting uRPLevelSetting2 = default;
				URPLevelSettingPair[] array2 = default;
				Func<URPLevelSettingPair, PerformanceLevel> func2 = default;
				Func<URPLevelSettingPair, URPLevelSettingData> func6 = default;
				Func<URPLevelSettingPair, PerformanceLevel> func4 = default;
				URPLevelSettingPair[] array3 = default;
				URPLevelSetting uRPLevelSetting3 = default;
				Dictionary<PerformanceLevel, URPLevelSettingData> result = default;
				while (true)
				{
					Dictionary<PerformanceLevel, URPLevelSettingData> dictionary;
					URPLevelSetting uRPLevelSetting4;
					URPLevelSettingPair[] array4;
					Func<URPLevelSettingPair, PerformanceLevel> func5;
					URPLevelSetting uRPLevelSetting;
					URPLevelSettingPair[] array;
					Func<URPLevelSettingPair, PerformanceLevel> func;
					Func<URPLevelSettingPair, URPLevelSettingData> func3;
					switch (num)
					{
					case 3:
						dictionary = (uRPLevelSetting2._customSettingData = ((IEnumerable<URPLevelSettingPair>)(array2)).ToDictionary((Func<URPLevelSettingPair, PerformanceLevel>)(func2), (Func<URPLevelSettingPair, URPLevelSettingData>)(func6)));
						goto IL_0112;
					case 1:
						uRPLevelSetting4 = this;
						array4 = _settingPairs;
						func5 = <>c.<>9__5_0;
						if (func5 == null)
						{
							func4 = func5;
							array3 = array4;
							uRPLevelSetting3 = uRPLevelSetting4;
							num = 4;
							break;
						}
						goto IL_00dc;
					case 6:
						uRPLevelSetting = uRPLevelSetting3;
						array = array3;
						func = func4;
						func3 = <>c.<>9__5_1;
						if (func3 == null)
						{
							func6 = func3;
							func2 = func;
							array2 = array;
							uRPLevelSetting2 = uRPLevelSetting;
							num = 5;
							break;
						}
						goto IL_00ff;
					case 4:
						uRPLevelSetting4 = uRPLevelSetting3;
						array4 = array3;
						func5 = (<>c.<>9__5_0 = (URPLevelSettingPair p) => p.level);
						goto IL_00dc;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 1;
							break;
						}
						goto IL_0112;
					case 5:
						uRPLevelSetting = uRPLevelSetting2;
						array = array2;
						func = func2;
						func3 = (<>c.<>9__5_1 = (URPLevelSettingPair p) => p.data);
						goto IL_00ff;
					case 0:
						{
							return result;
						}
						IL_00dc:
						func4 = func5;
						array3 = array4;
						uRPLevelSetting3 = uRPLevelSetting4;
						num = 6;
						break;
						IL_00ff:
						func6 = func3;
						func2 = func;
						array2 = array;
						uRPLevelSetting2 = uRPLevelSetting;
						num = 3;
						break;
						IL_0112:
						result = dictionary;
						num = 0;
						break;
					}
				}
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			return (byte)(1) != 0;
		}

		public URPLevelSetting()
		{
			URPLevelSettingPair[] array = new URPLevelSettingPair[5];
			array[0] = new URPLevelSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				data = default
			};
			array[1] = new URPLevelSettingPair
			{
				level = (PerformanceLevel)3,
				data = default
			};
			array[2] = new URPLevelSettingPair
			{
				level = (PerformanceLevel)2,
				data = default
			};
			array[3] = new URPLevelSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Xor((-2097817526), (-2097817525)),
				data = default
			};
			array[4] = new URPLevelSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0)),
				data = default
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
