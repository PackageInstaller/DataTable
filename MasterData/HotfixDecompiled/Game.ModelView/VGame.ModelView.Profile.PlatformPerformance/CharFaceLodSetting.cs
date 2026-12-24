namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "CharFaceLodSetting", menuName = "性能分级配置文件/CharFaceLodSetting", order = 1)]
	public class CharFaceLodSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CharFaceLodSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<CharFaceLodSettingPair, CharFaceLodSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(CharFaceLodSettingPair p)
			{
				return p.level;
			}

			internal CharFaceLodSettingData <get_customSettingData>b__5_1(CharFaceLodSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private CharFaceLodSettingPair[] _settingPairs;

		private Dictionary<PerformanceLevel, CharFaceLodSettingData> _customSettingData;

		public override string showName => ((PerformanceType)(21)/*cast due to constrained. prefix*/).ToString();

		public Dictionary<PerformanceLevel, CharFaceLodSettingData> customSettingData
		{
			get
			{
				int num = 1;
				CharFaceLodSetting charFaceLodSetting = default;
				CharFaceLodSettingPair[] array = default;
				Func<CharFaceLodSettingPair, PerformanceLevel> func = default;
				CharFaceLodSetting charFaceLodSetting4 = default;
				CharFaceLodSettingPair[] array4 = default;
				Func<CharFaceLodSettingPair, PerformanceLevel> func6 = default;
				Func<CharFaceLodSettingPair, CharFaceLodSettingData> func5 = default;
				Dictionary<PerformanceLevel, CharFaceLodSettingData> result = default;
				while (true)
				{
					CharFaceLodSetting charFaceLodSetting2;
					CharFaceLodSettingPair[] array2;
					Func<CharFaceLodSettingPair, PerformanceLevel> func2;
					Dictionary<PerformanceLevel, CharFaceLodSettingData> dictionary;
					CharFaceLodSetting charFaceLodSetting3;
					CharFaceLodSettingPair[] array3;
					Func<CharFaceLodSettingPair, PerformanceLevel> func3;
					Func<CharFaceLodSettingPair, CharFaceLodSettingData> func4;
					switch (num)
					{
					case 0:
						charFaceLodSetting2 = charFaceLodSetting;
						array2 = array;
						func2 = (<>c.<>9__5_0 = (CharFaceLodSettingPair p) => p.level);
						goto IL_00e5;
					case 5:
						charFaceLodSetting2 = this;
						array2 = _settingPairs;
						func2 = <>c.<>9__5_0;
						if (func2 == null)
						{
							func = func2;
							array = array2;
							charFaceLodSetting = charFaceLodSetting2;
							num = 0;
							break;
						}
						goto IL_00e5;
					case 4:
						dictionary = (charFaceLodSetting4._customSettingData = ((IEnumerable<CharFaceLodSettingPair>)(array4)).ToDictionary((Func<CharFaceLodSettingPair, PerformanceLevel>)(func6), (Func<CharFaceLodSettingPair, CharFaceLodSettingData>)(func5)));
						goto IL_011b;
					case 6:
						charFaceLodSetting3 = charFaceLodSetting4;
						array3 = array4;
						func3 = func6;
						func4 = (<>c.<>9__5_1 = (CharFaceLodSettingPair p) => p.data);
						goto IL_0108;
					case 2:
						charFaceLodSetting3 = charFaceLodSetting;
						array3 = array;
						func3 = func;
						func4 = <>c.<>9__5_1;
						if (func4 == null)
						{
							func5 = func4;
							func6 = func3;
							array4 = array3;
							charFaceLodSetting4 = charFaceLodSetting3;
							num = 6;
							break;
						}
						goto IL_0108;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 5;
							break;
						}
						goto IL_011b;
					case 3:
						{
							return result;
						}
						IL_00e5:
						func = func2;
						array = array2;
						charFaceLodSetting = charFaceLodSetting2;
						num = 2;
						break;
						IL_0108:
						func5 = func4;
						func6 = func3;
						array4 = array3;
						charFaceLodSetting4 = charFaceLodSetting3;
						num = 4;
						break;
						IL_011b:
						result = dictionary;
						num = 3;
						break;
					}
				}
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 0;
			CharFaceLodSettingData value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					num = ((!((CharFaceLodSetting)(this)).customSettingData.TryGetValue(level, out value)) ? 2 : 1);
					break;
				case 1:
					CharLodController.SetUseManualLodModel(((value.enable ? ((byte)1) : ((byte)0))) != 0);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public override void RefreshSetting(bool b)
		{
			switch ((!b) ? 0 : 1)
			{
			default:
				CharLodController.SetUseManualLodModel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				break;
			case 1:
				((CustomSetting)(this)).ForceRefreshSetting();
				break;
			}
		}

		public override string GetPerformanceShowTips(PerformanceLevel lv)
		{
			int num = 3;
			CharFaceLodSettingData value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (value.enable ? 2 : 0);
					break;
				default:
					num = (((CharFaceLodSetting)(this)).customSettingData.TryGetValue(lv, out value) ? 4 : 1);
					break;
				case 2:
					return $"{lv}（开启脸部LOD）";
				case 0:
					return $"{lv}（关闭脸部LOD）";
				case 1:
					return ((CustomSetting)(this)).GetPerformanceShowTips((PerformanceLevel)((int)lv));
				}
			}
		}

		public CharFaceLodSetting()
		{
			CharFaceLodSettingPair[] array = new CharFaceLodSettingPair[2];
			array[0] = new CharFaceLodSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new CharFaceLodSettingData((byte)(1) != 0)
			};
			array[1] = new CharFaceLodSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new CharFaceLodSettingData((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
