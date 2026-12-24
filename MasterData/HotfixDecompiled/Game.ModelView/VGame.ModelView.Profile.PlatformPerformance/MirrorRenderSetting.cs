namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "MirrorRenderSetting", menuName = "性能分级配置文件/MirrorRenderSetting", order = 1)]
	public class MirrorRenderSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<MirrorRenderSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<MirrorRenderSettingPair, MirrorRenderSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(MirrorRenderSettingPair p)
			{
				return p.level;
			}

			internal MirrorRenderSettingData <get_customSettingData>b__5_1(MirrorRenderSettingPair p)
			{
				return p.data;
			}
		}

		public MirrorRenderSettingData data;

		private Dictionary<PerformanceLevel, MirrorRenderSettingData> _customSettingData;

		[SerializeField]
		private MirrorRenderSettingPair[] _settingPairs;

		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)13;
				return performanceType.ToString();
			}
		}

		public Dictionary<PerformanceLevel, MirrorRenderSettingData> customSettingData
		{
			get
			{
				int num = 4;
				MirrorRenderSetting mirrorRenderSetting4 = default;
				MirrorRenderSettingPair[] array4 = default;
				Func<MirrorRenderSettingPair, PerformanceLevel> func6 = default;
				Func<MirrorRenderSettingPair, MirrorRenderSettingData> func5 = default;
				Dictionary<PerformanceLevel, MirrorRenderSettingData> result = default;
				Func<MirrorRenderSettingPair, PerformanceLevel> func3 = default;
				MirrorRenderSettingPair[] array2 = default;
				MirrorRenderSetting mirrorRenderSetting2 = default;
				while (true)
				{
					Dictionary<PerformanceLevel, MirrorRenderSettingData> dictionary;
					MirrorRenderSetting mirrorRenderSetting;
					MirrorRenderSettingPair[] array;
					Func<MirrorRenderSettingPair, PerformanceLevel> func;
					MirrorRenderSetting mirrorRenderSetting3;
					MirrorRenderSettingPair[] array3;
					Func<MirrorRenderSettingPair, PerformanceLevel> func2;
					Func<MirrorRenderSettingPair, MirrorRenderSettingData> func4;
					switch (num)
					{
					case 6:
						dictionary = (mirrorRenderSetting4._customSettingData = ((IEnumerable<MirrorRenderSettingPair>)(array4)).ToDictionary((Func<MirrorRenderSettingPair, PerformanceLevel>)(func6), (Func<MirrorRenderSettingPair, MirrorRenderSettingData>)(func5)));
						goto IL_0112;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 0;
							break;
						}
						goto IL_0112;
					case 0:
						mirrorRenderSetting = this;
						array = _settingPairs;
						func = <>c.<>9__5_0;
						if (func == null)
						{
							func3 = func;
							array2 = array;
							mirrorRenderSetting2 = mirrorRenderSetting;
							num = 1;
							break;
						}
						goto IL_00dc;
					case 2:
						mirrorRenderSetting3 = mirrorRenderSetting4;
						array3 = array4;
						func2 = func6;
						func4 = (<>c.<>9__5_1 = (MirrorRenderSettingPair p) => p.data);
						goto IL_00ff;
					case 3:
						mirrorRenderSetting3 = mirrorRenderSetting2;
						array3 = array2;
						func2 = func3;
						func4 = <>c.<>9__5_1;
						if (func4 == null)
						{
							func5 = func4;
							func6 = func2;
							array4 = array3;
							mirrorRenderSetting4 = mirrorRenderSetting3;
							num = 2;
							break;
						}
						goto IL_00ff;
					case 1:
						mirrorRenderSetting = mirrorRenderSetting2;
						array = array2;
						func = (<>c.<>9__5_0 = (MirrorRenderSettingPair p) => p.level);
						goto IL_00dc;
					case 5:
						{
							return result;
						}
						IL_0112:
						result = dictionary;
						num = 5;
						break;
						IL_00ff:
						func5 = func4;
						func6 = func2;
						array4 = array3;
						mirrorRenderSetting4 = mirrorRenderSetting3;
						num = 6;
						break;
						IL_00dc:
						func3 = func;
						array2 = array;
						mirrorRenderSetting2 = mirrorRenderSetting;
						num = 3;
						break;
					}
				}
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 3;
			MirrorReflectionManager mirrorReflectionManager = default;
			MirrorRenderSettingData mirrorRenderSettingData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					((MirrorReflectionManager)(mirrorReflectionManager)).ChangeQuality((MirrorReflectionConfig)(mirrorRenderSettingData.sceneConfig), (MirrorReflectionConfig)(mirrorRenderSettingData.characterConfig));
					goto case 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				mirrorRenderSettingData = ((CustomSetting)(this)).ResolvePlatformData<MirrorRenderSettingData>((PerformanceLevel)((int)level), (MirrorRenderSettingData)(((MirrorRenderSetting)(this)).customSettingData[level]));
				MirrorReflectionManager instance = MirrorReflectionManager.Instance;
				if (instance == null)
				{
					mirrorReflectionManager = instance;
					num = 0;
				}
				else
				{
					mirrorReflectionManager = instance;
					num = 1;
				}
			}
		}

		public MirrorRenderSetting()
		{
			MirrorRenderSettingPair[] array = new MirrorRenderSettingPair[5];
			array[0] = new MirrorRenderSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				data = new MirrorRenderSettingData(new MirrorReflectionConfig(), new MirrorReflectionConfig(), (byte)(1) != 0)
			};
			array[1] = new MirrorRenderSettingPair
			{
				level = (PerformanceLevel)3,
				data = new MirrorRenderSettingData(new MirrorReflectionConfig(), new MirrorReflectionConfig(), (byte)(1) != 0)
			};
			array[2] = new MirrorRenderSettingPair
			{
				level = (PerformanceLevel)2,
				data = new MirrorRenderSettingData(new MirrorReflectionConfig(), new MirrorReflectionConfig(), (byte)(1) != 0)
			};
			array[3] = new MirrorRenderSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Xor((-2097817526), (-2097817525)),
				data = new MirrorRenderSettingData(new MirrorReflectionConfig(), new MirrorReflectionConfig(), (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[4] = new MirrorRenderSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new MirrorRenderSettingData(new MirrorReflectionConfig(), new MirrorReflectionConfig(), (byte)(1) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
