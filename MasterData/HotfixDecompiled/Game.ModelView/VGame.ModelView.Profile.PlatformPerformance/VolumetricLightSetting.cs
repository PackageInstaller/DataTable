namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "VolumetricLightFeatureSetting", menuName = "性能分级配置文件/VolumetricLightFeatureSetting", order = 1)]
	public class VolumetricLightSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<VolumetricLightFeatureSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<VolumetricLightFeatureSettingPair, VolumetricLightFeatureSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(VolumetricLightFeatureSettingPair p)
			{
				return p.level;
			}

			internal VolumetricLightFeatureSettingData <get_customSettingData>b__5_1(VolumetricLightFeatureSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private VolumetricLightFeatureSettingPair[] _settingPairs;

		private Dictionary<PerformanceLevel, VolumetricLightFeatureSettingData> _customSettingData;

		public override string showName => ((PerformanceType)(4)/*cast due to constrained. prefix*/).ToString();

		public Dictionary<PerformanceLevel, VolumetricLightFeatureSettingData> customSettingData
		{
			get
			{
				int num = 1;
				VolumetricLightSetting volumetricLightSetting3 = default;
				VolumetricLightFeatureSettingPair[] array3 = default;
				Dictionary<PerformanceLevel, VolumetricLightFeatureSettingData> result = default;
				Func<VolumetricLightFeatureSettingPair, PerformanceLevel> func4 = default;
				Func<VolumetricLightFeatureSettingPair, VolumetricLightFeatureSettingData> func2 = default;
				Func<VolumetricLightFeatureSettingPair, PerformanceLevel> func = default;
				VolumetricLightFeatureSettingPair[] array = default;
				VolumetricLightSetting volumetricLightSetting = default;
				while (true)
				{
					VolumetricLightSetting volumetricLightSetting2;
					VolumetricLightFeatureSettingPair[] array2;
					Func<VolumetricLightFeatureSettingPair, PerformanceLevel> func3;
					Dictionary<PerformanceLevel, VolumetricLightFeatureSettingData> dictionary;
					VolumetricLightSetting volumetricLightSetting4;
					VolumetricLightFeatureSettingPair[] array4;
					Func<VolumetricLightFeatureSettingPair, PerformanceLevel> func5;
					Func<VolumetricLightFeatureSettingPair, VolumetricLightFeatureSettingData> func6;
					switch (num)
					{
					case 6:
						volumetricLightSetting2 = volumetricLightSetting3;
						array2 = array3;
						func3 = (<>c.<>9__5_0 = (VolumetricLightFeatureSettingPair p) => p.level);
						goto IL_00e5;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 4;
							break;
						}
						goto IL_011b;
					case 5:
						volumetricLightSetting4 = volumetricLightSetting3;
						array4 = array3;
						func5 = func4;
						func6 = <>c.<>9__5_1;
						if (func6 == null)
						{
							func2 = func6;
							func = func5;
							array = array4;
							volumetricLightSetting = volumetricLightSetting4;
							num = 0;
							break;
						}
						goto IL_0108;
					case 0:
						volumetricLightSetting4 = volumetricLightSetting;
						array4 = array;
						func5 = func;
						func6 = (<>c.<>9__5_1 = (VolumetricLightFeatureSettingPair p) => p.data);
						goto IL_0108;
					case 4:
						volumetricLightSetting2 = this;
						array2 = _settingPairs;
						func3 = <>c.<>9__5_0;
						if (func3 == null)
						{
							func4 = func3;
							array3 = array2;
							volumetricLightSetting3 = volumetricLightSetting2;
							num = 6;
							break;
						}
						goto IL_00e5;
					case 3:
						dictionary = (volumetricLightSetting._customSettingData = ((IEnumerable<VolumetricLightFeatureSettingPair>)(array)).ToDictionary((Func<VolumetricLightFeatureSettingPair, PerformanceLevel>)(func), (Func<VolumetricLightFeatureSettingPair, VolumetricLightFeatureSettingData>)(func2)));
						goto IL_011b;
					case 2:
						{
							return result;
						}
						IL_011b:
						result = dictionary;
						num = 2;
						break;
						IL_0108:
						func2 = func6;
						func = func5;
						array = array4;
						volumetricLightSetting = volumetricLightSetting4;
						num = 3;
						break;
						IL_00e5:
						func4 = func3;
						array3 = array2;
						volumetricLightSetting3 = volumetricLightSetting2;
						num = 5;
						break;
					}
				}
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 1;
			VolumetricLightFeature volumetricLightFeature = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					volumetricLightFeature = ((IEnumerable<VolumetricLightFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<VolumetricLightFeature>())).FirstOrDefault();
					num = ((UnityEngine.Object)(volumetricLightFeature) == (UnityEngine.Object)(null) ? 0 : 2);
					break;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset != null) ? 4 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 2:
				{
					VolumetricLightFeatureSettingData volumetricLightFeatureSettingData = ((VolumetricLightSetting)(this)).customSettingData[level];
					((ScriptableRendererFeature)(volumetricLightFeature)).SetActive(((volumetricLightFeatureSettingData.enable ? ((byte)1) : ((byte)0))) != 0);
					volumetricLightFeature._Setting.enable = volumetricLightFeatureSettingData.enable;
					volumetricLightFeature._Setting._Scale = volumetricLightFeatureSettingData.scale;
					volumetricLightFeature._Setting.StepCount = volumetricLightFeatureSettingData.stepCount;
					volumetricLightFeature._Setting.enableDepthTex = volumetricLightFeatureSettingData.enableDepthTex;
					volumetricLightFeature._Setting.quality = volumetricLightFeatureSettingData.quality;
					volumetricLightFeature._Setting.enableNoise = volumetricLightFeatureSettingData.enableNoise;
					volumetricLightFeature._Setting.enableBlur = volumetricLightFeatureSettingData.enableBlur;
					volumetricLightFeature._Setting.enableTime = volumetricLightFeatureSettingData.enableTime;
					volumetricLightFeature._Setting.forceRGBA32 = volumetricLightFeatureSettingData.forceRGBA32;
					return (byte)(1) != 0;
				}
				}
			}
		}

		public VolumetricLightSetting()
		{
			VolumetricLightFeatureSettingPair[] array = new VolumetricLightFeatureSettingPair[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = new VolumetricLightFeatureSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new VolumetricLightFeatureSettingData((byte)(1) != 0)
			};
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = new VolumetricLightFeatureSettingPair
			{
				level = (PerformanceLevel)3,
				data = new VolumetricLightFeatureSettingData((byte)(1) != 0)
			};
			array[2] = new VolumetricLightFeatureSettingPair
			{
				level = (PerformanceLevel)2,
				data = new VolumetricLightFeatureSettingData((byte)(1) != 0)
			};
			array[3] = new VolumetricLightFeatureSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new VolumetricLightFeatureSettingData((byte)(1) != 0)
			};
			array[4] = new VolumetricLightFeatureSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0)),
				data = new VolumetricLightFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
