namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "GTAOSetting", menuName = "性能分级配置文件/GTAOSetting", order = 1)]
	public class GTAOSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<GTAOSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<GTAOSettingPair, GTAOSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(GTAOSettingPair p)
			{
				return p.level;
			}

			internal GTAOSettingData <get_customSettingData>b__5_1(GTAOSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private GTAOSettingPair[] _settingPairs;

		private Dictionary<PerformanceLevel, GTAOSettingData> _customSettingData;

		public override string showName => ((PerformanceType)(0)/*cast due to constrained. prefix*/).ToString();

		public Dictionary<PerformanceLevel, GTAOSettingData> customSettingData
		{
			get
			{
				int num = 1;
				Dictionary<PerformanceLevel, GTAOSettingData> result = default;
				GTAOSetting gTAOSetting2 = default;
				GTAOSettingPair[] array2 = default;
				GTAOSetting gTAOSetting3 = default;
				GTAOSettingPair[] array3 = default;
				Func<GTAOSettingPair, PerformanceLevel> func5 = default;
				Func<GTAOSettingPair, PerformanceLevel> func2 = default;
				Func<GTAOSettingPair, GTAOSettingData> func4 = default;
				while (true)
				{
					Dictionary<PerformanceLevel, GTAOSettingData> dictionary;
					GTAOSetting gTAOSetting4;
					GTAOSettingPair[] array4;
					Func<GTAOSettingPair, PerformanceLevel> func6;
					GTAOSetting gTAOSetting;
					GTAOSettingPair[] array;
					Func<GTAOSettingPair, PerformanceLevel> func;
					Func<GTAOSettingPair, GTAOSettingData> func3;
					switch (num)
					{
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 6;
							break;
						}
						goto IL_010f;
					case 2:
						gTAOSetting4 = gTAOSetting2;
						array4 = array2;
						func6 = (<>c.<>9__5_0 = (GTAOSettingPair p) => p.level);
						goto IL_00d9;
					case 0:
						gTAOSetting = gTAOSetting3;
						array = array3;
						func = func5;
						func3 = (<>c.<>9__5_1 = (GTAOSettingPair p) => p.data);
						goto IL_00fc;
					case 6:
						gTAOSetting4 = this;
						array4 = _settingPairs;
						func6 = <>c.<>9__5_0;
						if (func6 == null)
						{
							func2 = func6;
							array2 = array4;
							gTAOSetting2 = gTAOSetting4;
							num = 2;
							break;
						}
						goto IL_00d9;
					case 4:
						dictionary = (gTAOSetting3._customSettingData = ((IEnumerable<GTAOSettingPair>)(array3)).ToDictionary((Func<GTAOSettingPair, PerformanceLevel>)(func5), (Func<GTAOSettingPair, GTAOSettingData>)(func4)));
						goto IL_010f;
					case 3:
						gTAOSetting = gTAOSetting2;
						array = array2;
						func = func2;
						func3 = <>c.<>9__5_1;
						if (func3 == null)
						{
							func4 = func3;
							func5 = func;
							array3 = array;
							gTAOSetting3 = gTAOSetting;
							num = 0;
							break;
						}
						goto IL_00fc;
					case 5:
						{
							return result;
						}
						IL_010f:
						result = dictionary;
						num = 5;
						break;
						IL_00fc:
						func4 = func3;
						func5 = func;
						array3 = array;
						gTAOSetting3 = gTAOSetting;
						num = 4;
						break;
						IL_00d9:
						func2 = func6;
						array2 = array4;
						gTAOSetting2 = gTAOSetting4;
						num = 3;
						break;
					}
				}
			}
		}

		public unsafe override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 7;
			GlobalVolumeController globalVolumeController = default;
			GTAOSettingData gTAOSettingData = default;
			Volume volume = default;
			GTAO gTAO = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					globalVolumeController.gtaoEnable = gTAOSettingData.enable;
					globalVolumeController.viewRadiusEnable = (byte)(1) != 0;
					globalVolumeController.viewRadius = gTAOSettingData.viewRadius;
					globalVolumeController.useTemporalFilterEnable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					globalVolumeController.useTemporalFilter = gTAOSettingData.useTemporalFilter;
					globalVolumeController.downsampleEnable = (byte)(1) != 0;
					globalVolumeController.downsample = gTAOSettingData.downsample;
					globalVolumeController.qualityEnable = (byte)(1) != 0;
					globalVolumeController.quality = gTAOSettingData.qualityLevel;
					goto IL_0294;
				case 4:
					return (byte)(0) != 0;
				case 3:
					if (((Behaviour)(globalVolumeController)).enabled)
					{
						num = 2;
						break;
					}
					goto IL_0157;
				case 6:
					volume = UnityEngine.Object.FindObjectOfType<Volume>();
					num = ((!(UnityEngine.Object)(volume) == (UnityEngine.Object)(null)) ? 1 : 4);
					break;
				default:
					gTAOSettingData = ((GTAOSetting)(this)).customSettingData[level];
					globalVolumeController = GlobalVolumeController.Instance;
					if ((UnityEngine.Object)(globalVolumeController) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0157;
				case 0:
					gTAO.active = gTAOSettingData.enable;
					((VolumeParameter)(gTAO.ViewRadius)).overrideState = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((VolumeParameter<float>)(gTAO.ViewRadius)).value = (gTAOSettingData.viewRadius);
					((VolumeParameter)(gTAO.UseTemporalFilter)).overrideState = (((byte)(1))) != 0;
					((VolumeParameter<bool>)(gTAO.UseTemporalFilter)).value = ((gTAOSettingData.useTemporalFilter ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter)(gTAO.Downsample)).overrideState = (((byte)(1))) != 0;
					((VolumeParameter<bool>)(gTAO.Downsample)).value = ((gTAOSettingData.downsample ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter)(gTAO.Quality)).overrideState = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((VolumeParameter<GroundTruthAmbientOcclusionSettings.QualityLevel>)(gTAO.Quality)).value = (GroundTruthAmbientOcclusionSettings.QualityLevel)((int)gTAOSettingData.qualityLevel);
					goto IL_0294;
				case 1:
					((VolumeProfile)(((Volume)(volume)).profile)).TryAddOrGet((System.Type)(typeof(GTAO)), out *(GTAO*)((UIntPtr)(&gTAO)));
					if ((UnityEngine.Object)(gTAO) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0294;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_0294:
					num = 5;
					break;
					IL_0157:
					num = 6;
					break;
				}
			}
		}

		public GTAOSetting()
		{
			GTAOSettingPair[] array = new GTAOSettingPair[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = new GTAOSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new GTAOSettingData((byte)(1) != 0)
			};
			array[1] = new GTAOSettingPair
			{
				level = (PerformanceLevel)3,
				data = new GTAOSettingData((byte)(1) != 0)
			};
			array[2] = new GTAOSettingPair
			{
				level = (PerformanceLevel)2,
				data = new GTAOSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[3] = new GTAOSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new GTAOSettingData((byte)(1) != 0)
			};
			array[4] = new GTAOSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new GTAOSettingData((byte)(1) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
