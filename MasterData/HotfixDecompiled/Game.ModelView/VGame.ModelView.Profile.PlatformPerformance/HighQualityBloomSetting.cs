namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "HighQualityBloomSetting", menuName = "性能分级配置文件/HighQualityBloomSetting", order = 1)]
	public class HighQualityBloomSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<HighQualityBloomSettingPair, PerformanceLevel> <>9__4_0;

			public static Func<HighQualityBloomSettingPair, HighQualityBloomSettingData> <>9__4_1;

			internal PerformanceLevel <get_customSettingData>b__4_0(HighQualityBloomSettingPair p)
			{
				return p.level;
			}

			internal HighQualityBloomSettingData <get_customSettingData>b__4_1(HighQualityBloomSettingPair p)
			{
				return p.data;
			}
		}

		private Dictionary<PerformanceLevel, HighQualityBloomSettingData> _customSettingData;

		[SerializeField]
		private HighQualityBloomSettingPair[] _settingPairs;

		private const int LensFlareMaxQuality = 4;

		public override string showName => ((PerformanceType)ExprUtility.Xor((-2121671537), (-2121671549))/*cast due to constrained. prefix*/).ToString();

		public Dictionary<PerformanceLevel, HighQualityBloomSettingData> customSettingData
		{
			get
			{
				int num = 5;
				HighQualityBloomSetting highQualityBloomSetting2 = default;
				HighQualityBloomSettingPair[] array2 = default;
				Func<HighQualityBloomSettingPair, PerformanceLevel> func5 = default;
				Func<HighQualityBloomSettingPair, HighQualityBloomSettingData> func6 = default;
				Func<HighQualityBloomSettingPair, PerformanceLevel> func3 = default;
				HighQualityBloomSettingPair[] array4 = default;
				HighQualityBloomSetting highQualityBloomSetting4 = default;
				Dictionary<PerformanceLevel, HighQualityBloomSettingData> result = default;
				while (true)
				{
					HighQualityBloomSetting highQualityBloomSetting3;
					HighQualityBloomSettingPair[] array3;
					Func<HighQualityBloomSettingPair, PerformanceLevel> func2;
					Func<HighQualityBloomSettingPair, HighQualityBloomSettingData> func4;
					HighQualityBloomSetting highQualityBloomSetting;
					HighQualityBloomSettingPair[] array;
					Func<HighQualityBloomSettingPair, PerformanceLevel> func;
					Dictionary<PerformanceLevel, HighQualityBloomSettingData> dictionary;
					switch (num)
					{
					case 4:
						highQualityBloomSetting3 = highQualityBloomSetting2;
						array3 = array2;
						func2 = func5;
						func4 = <>c.<>9__4_1;
						if (func4 == null)
						{
							func6 = func4;
							func3 = func2;
							array4 = array3;
							highQualityBloomSetting4 = highQualityBloomSetting3;
							num = 1;
							break;
						}
						goto IL_0108;
					case 2:
						highQualityBloomSetting = this;
						array = _settingPairs;
						func = <>c.<>9__4_0;
						if (func == null)
						{
							func5 = func;
							array2 = array;
							highQualityBloomSetting2 = highQualityBloomSetting;
							num = 3;
							break;
						}
						goto IL_00e5;
					case 6:
						dictionary = (highQualityBloomSetting4._customSettingData = ((IEnumerable<HighQualityBloomSettingPair>)(array4)).ToDictionary((Func<HighQualityBloomSettingPair, PerformanceLevel>)(func3), (Func<HighQualityBloomSettingPair, HighQualityBloomSettingData>)(func6)));
						goto IL_011b;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 2;
							break;
						}
						goto IL_011b;
					case 1:
						highQualityBloomSetting3 = highQualityBloomSetting4;
						array3 = array4;
						func2 = func3;
						func4 = (<>c.<>9__4_1 = (HighQualityBloomSettingPair p) => p.data);
						goto IL_0108;
					case 3:
						highQualityBloomSetting = highQualityBloomSetting2;
						array = array2;
						func = (<>c.<>9__4_0 = (HighQualityBloomSettingPair p) => p.level);
						goto IL_00e5;
					case 0:
						{
							return result;
						}
						IL_011b:
						result = dictionary;
						num = 0;
						break;
						IL_0108:
						func6 = func4;
						func3 = func2;
						array4 = array3;
						highQualityBloomSetting4 = highQualityBloomSetting3;
						num = 6;
						break;
						IL_00e5:
						func5 = func;
						array2 = array;
						highQualityBloomSetting2 = highQualityBloomSetting;
						num = 4;
						break;
					}
				}
			}
		}

		public void Init()
		{
		}

		public unsafe override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			HighQualityBloomSettingData highQualityBloomSettingData = ((HighQualityBloomSetting)(this)).customSettingData[level];
			return HighQualityBloomSetting.ApplyData(in *(HighQualityBloomSettingData*)((UIntPtr)(&highQualityBloomSettingData)));
		}

		public unsafe override bool ApplyAdaptiveDownLevel(PerformanceLevel baseLevel, PerformanceLevel targetLevel)
		{
			int num = 1;
			int num2 = default;
			ref HighQualityBloomSettingData reference3 = default;
			HighQualityBloomSettingData highQualityBloomSettingData3 = default;
			ref HighQualityBloomSettingData reference = default;
			int enableSecondBloom = default;
			HighQualityBloomSettingData highQualityBloomSettingData2 = default;
			HighQualityBloomSettingData highQualityBloomSettingData = default;
			while (true)
			{
				ref HighQualityBloomSettingData reference2;
				int num3;
				switch (num)
				{
				case 4:
					num2 = Mathf.Min((num2), (4));
					goto IL_008e;
				case 0:
					reference2 = ref reference3;
					num3 = 0;
					goto IL_0104;
				case 2:
					reference2 = ref reference3;
					num3 = (highQualityBloomSettingData3.enableSecondBloom ? 1 : 0);
					goto IL_0104;
				case 3:
					reference.enableSecondBloom = (byte)enableSecondBloom != 0;
					num2 = Mathf.Max(((int)highQualityBloomSettingData2.quality), ((int)highQualityBloomSettingData3.quality));
					if ((int)highQualityBloomSettingData2.quality <= 4)
					{
						num = 4;
						continue;
					}
					goto IL_008e;
				case 5:
					{
						highQualityBloomSettingData.quality = (HighQualityBloom.Quality)num2;
						return HighQualityBloomSetting.ApplyData(in *(HighQualityBloomSettingData*)((UIntPtr)(&highQualityBloomSettingData)));
					}
					IL_0104:
					enableSecondBloom = num3;
					reference = ref reference2;
					num = 3;
					continue;
					IL_008e:
					num = 5;
					continue;
				}
				highQualityBloomSettingData2 = ((HighQualityBloomSetting)(this)).customSettingData[baseLevel];
				highQualityBloomSettingData3 = ((HighQualityBloomSetting)(this)).customSettingData[targetLevel];
				highQualityBloomSettingData = highQualityBloomSettingData2;
				if (highQualityBloomSettingData2.enableSecondBloom)
				{
					reference3 = ref highQualityBloomSettingData;
					num = 2;
				}
				else
				{
					reference3 = ref highQualityBloomSettingData;
					num = 0;
				}
			}
		}

		private static bool ApplyData(in HighQualityBloomSettingData data)
		{
			((VolumeParameter)(HighQualityBloom.quality)).overrideState = (((byte)(1))) != 0;
			((VolumeParameter<HighQualityBloom.Quality>)(HighQualityBloom.quality)).value = (HighQualityBloom.Quality)((int)data.quality);
			((VolumeParameter)(HighQualityBloom.renderPriority)).overrideState = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
			((VolumeParameter<HighQualityBloom.RenderPriority>)(HighQualityBloom.renderPriority)).value = (HighQualityBloom.RenderPriority)((int)data.renderPriority);
			((VolumeParameter)(SecondHighQualityBloom.enable)).overrideState = (((byte)(1))) != 0;
			((VolumeParameter<bool>)(SecondHighQualityBloom.enable)).value = ((data.enableSecondBloom ? ((byte)1) : ((byte)0))) != 0;
			((VolumeParameter)(SecondHighQualityBloom.quality)).overrideState = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
			((VolumeParameter<HighQualityBloom.Quality>)(SecondHighQualityBloom.quality)).value = (HighQualityBloom.Quality)((int)data.quality);
			((VolumeParameter)(SecondHighQualityBloom.renderPriority)).overrideState = (((byte)(1))) != 0;
			((VolumeParameter<HighQualityBloom.RenderPriority>)(SecondHighQualityBloom.renderPriority)).value = (HighQualityBloom.RenderPriority)((int)data.renderPriority);
			((VolumeParameter)(EffectHighQualityBloom.quality)).overrideState = (((byte)(1))) != 0;
			((VolumeParameter<HighQualityBloom.Quality>)(EffectHighQualityBloom.quality)).value = (HighQualityBloom.Quality)((int)data.quality);
			((VolumeParameter)(EffectHighQualityBloom.renderPriority)).overrideState = (((byte)(1))) != 0;
			((VolumeParameter<HighQualityBloom.RenderPriority>)(EffectHighQualityBloom.renderPriority)).value = (HighQualityBloom.RenderPriority)((int)data.renderPriority);
			return (byte)(1) != 0;
		}

		public HighQualityBloomSetting()
		{
			HighQualityBloomSettingPair[] array = new HighQualityBloomSettingPair[5];
			array[0] = new HighQualityBloomSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new HighQualityBloomSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[1] = new HighQualityBloomSettingPair
			{
				level = (PerformanceLevel)3,
				data = new HighQualityBloomSettingData((byte)(1) != 0)
			};
			array[2] = new HighQualityBloomSettingPair
			{
				level = (PerformanceLevel)2,
				data = new HighQualityBloomSettingData((byte)(1) != 0)
			};
			array[3] = new HighQualityBloomSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Xor((-2097817526), (-2097817525)),
				data = new HighQualityBloomSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[4] = new HighQualityBloomSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new HighQualityBloomSettingData((byte)(1) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
