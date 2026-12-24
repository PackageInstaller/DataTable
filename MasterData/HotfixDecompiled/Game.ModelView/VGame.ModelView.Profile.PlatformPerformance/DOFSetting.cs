namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "DOFSetting", menuName = "性能分级配置文件/DOFSetting", order = 1)]
	public class DOFSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<DOFSettingPair, PerformanceLevel> <>9__4_0;

			public static Func<DOFSettingPair, DOFSettingData> <>9__4_1;

			internal PerformanceLevel <get_customSettingData>b__4_0(DOFSettingPair p)
			{
				return p.level;
			}

			internal DOFSettingData <get_customSettingData>b__4_1(DOFSettingPair p)
			{
				return p.data;
			}
		}

		private Dictionary<PerformanceLevel, DOFSettingData> _customSettingData;

		[SerializeField]
		private DOFSettingPair[] _settingPairs;

		public override string showName => ((PerformanceType)(20)/*cast due to constrained. prefix*/).ToString();

		public Dictionary<PerformanceLevel, DOFSettingData> customSettingData
		{
			get
			{
				int num = 5;
				DOFSetting dOFSetting4 = default;
				DOFSettingPair[] array4 = default;
				Func<DOFSettingPair, PerformanceLevel> func5 = default;
				Func<DOFSettingPair, DOFSettingData> func6 = default;
				Func<DOFSettingPair, PerformanceLevel> func2 = default;
				DOFSettingPair[] array2 = default;
				DOFSetting dOFSetting2 = default;
				Dictionary<PerformanceLevel, DOFSettingData> result = default;
				while (true)
				{
					DOFSetting dOFSetting3;
					DOFSettingPair[] array3;
					Func<DOFSettingPair, PerformanceLevel> func4;
					DOFSetting dOFSetting;
					DOFSettingPair[] array;
					Func<DOFSettingPair, PerformanceLevel> func;
					Func<DOFSettingPair, DOFSettingData> func3;
					Dictionary<PerformanceLevel, DOFSettingData> dictionary;
					switch (num)
					{
					case 2:
						dOFSetting3 = dOFSetting4;
						array3 = array4;
						func4 = (<>c.<>9__4_0 = (DOFSettingPair p) => p.level);
						goto IL_00e8;
					case 0:
						dOFSetting = dOFSetting4;
						array = array4;
						func = func5;
						func3 = <>c.<>9__4_1;
						if (func3 == null)
						{
							func6 = func3;
							func2 = func;
							array2 = array;
							dOFSetting2 = dOFSetting;
							num = 1;
							break;
						}
						goto IL_010b;
					case 3:
						dictionary = (dOFSetting2._customSettingData = ((IEnumerable<DOFSettingPair>)(array2)).ToDictionary((Func<DOFSettingPair, PerformanceLevel>)(func2), (Func<DOFSettingPair, DOFSettingData>)(func6)));
						goto IL_011e;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 6;
							break;
						}
						goto IL_011e;
					case 6:
						dOFSetting3 = this;
						array3 = _settingPairs;
						func4 = <>c.<>9__4_0;
						if (func4 == null)
						{
							func5 = func4;
							array4 = array3;
							dOFSetting4 = dOFSetting3;
							num = 2;
							break;
						}
						goto IL_00e8;
					case 1:
						dOFSetting = dOFSetting2;
						array = array2;
						func = func2;
						func3 = (<>c.<>9__4_1 = (DOFSettingPair p) => p.data);
						goto IL_010b;
					case 4:
						{
							return result;
						}
						IL_010b:
						func6 = func3;
						func2 = func;
						array2 = array;
						dOFSetting2 = dOFSetting;
						num = 3;
						break;
						IL_011e:
						result = dictionary;
						num = 4;
						break;
						IL_00e8:
						func5 = func4;
						array4 = array3;
						dOFSetting4 = dOFSetting3;
						num = 0;
						break;
					}
				}
			}
		}

		public override void RefreshSetting(bool b)
		{
			switch ((!b) ? 0 : 1)
			{
			default:
				((CustomSetting)(this)).ApplyCustomSettingLevel((PerformanceLevel)((int)((CustomSetting)(this)).level));
				break;
			case 0:
				URPPostProcessRuntimeSwitches.DepthOfFieldEnabled = (byte)(0) != 0;
				break;
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 2;
			DOFSettingData value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					URPPostProcessRuntimeSwitches.DepthOfFieldEnabled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = (((DOFSetting)(this)).customSettingData.TryGetValue(level, out value) ? 1 : 0);
					break;
				case 1:
					URPPostProcessRuntimeSwitches.DepthOfFieldEnabled = value.enable;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public override string GetPerformanceShowTips(PerformanceLevel lv)
		{
			int num = 1;
			DOFSettingData value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return $"{lv}（关闭景深）";
				case 4:
					num = (value.enable ? 0 : 2);
					break;
				default:
					num = (((DOFSetting)(this)).customSettingData.TryGetValue(lv, out value) ? 4 : 3);
					break;
				case 0:
					return $"{lv}（开启景深）";
				case 3:
					return ((CustomSetting)(this)).GetPerformanceShowTips((PerformanceLevel)((int)lv));
				}
			}
		}

		public DOFSetting()
		{
			DOFSettingPair[] array = new DOFSettingPair[5];
			array[0] = new DOFSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new DOFSettingData((byte)(1) != 0)
			};
			array[1] = new DOFSettingPair
			{
				level = (PerformanceLevel)3,
				data = new DOFSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[2] = new DOFSettingPair
			{
				level = (PerformanceLevel)2,
				data = new DOFSettingData((byte)(1) != 0)
			};
			array[3] = new DOFSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new DOFSettingData((byte)(0) != 0)
			};
			array[4] = new DOFSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new DOFSettingData((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
