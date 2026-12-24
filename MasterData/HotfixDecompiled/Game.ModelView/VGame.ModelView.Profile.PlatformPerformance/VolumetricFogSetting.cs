namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "VolumetricFogFeatureSetting", menuName = "性能分级配置文件/VolumetricFogFeatureSetting", order = 1)]
	public class VolumetricFogSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<VolumetricFogFeatureSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<VolumetricFogFeatureSettingPair, VolumetricFogFeatureSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(VolumetricFogFeatureSettingPair p)
			{
				return p.level;
			}

			internal VolumetricFogFeatureSettingData <get_customSettingData>b__5_1(VolumetricFogFeatureSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private VolumetricFogFeatureSettingPair[] _settingPairs;

		private Dictionary<PerformanceLevel, VolumetricFogFeatureSettingData> _customSettingData;

		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)5;
				return performanceType.ToString();
			}
		}

		public Dictionary<PerformanceLevel, VolumetricFogFeatureSettingData> customSettingData
		{
			get
			{
				int num = 6;
				VolumetricFogSetting volumetricFogSetting2 = default;
				VolumetricFogFeatureSettingPair[] array2 = default;
				Func<VolumetricFogFeatureSettingPair, PerformanceLevel> func2 = default;
				Func<VolumetricFogFeatureSettingPair, VolumetricFogFeatureSettingData> func5 = default;
				Func<VolumetricFogFeatureSettingPair, PerformanceLevel> func6 = default;
				VolumetricFogFeatureSettingPair[] array4 = default;
				VolumetricFogSetting volumetricFogSetting4 = default;
				Dictionary<PerformanceLevel, VolumetricFogFeatureSettingData> result = default;
				while (true)
				{
					VolumetricFogSetting volumetricFogSetting3;
					VolumetricFogFeatureSettingPair[] array3;
					Func<VolumetricFogFeatureSettingPair, PerformanceLevel> func3;
					Func<VolumetricFogFeatureSettingPair, VolumetricFogFeatureSettingData> func4;
					Dictionary<PerformanceLevel, VolumetricFogFeatureSettingData> dictionary;
					VolumetricFogSetting volumetricFogSetting;
					VolumetricFogFeatureSettingPair[] array;
					Func<VolumetricFogFeatureSettingPair, PerformanceLevel> func;
					switch (num)
					{
					case 0:
						volumetricFogSetting3 = volumetricFogSetting2;
						array3 = array2;
						func3 = func2;
						func4 = <>c.<>9__5_1;
						if (func4 == null)
						{
							func5 = func4;
							func6 = func3;
							array4 = array3;
							volumetricFogSetting4 = volumetricFogSetting3;
							num = 3;
							break;
						}
						goto IL_0102;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 4;
							break;
						}
						goto IL_0115;
					case 1:
						volumetricFogSetting = volumetricFogSetting2;
						array = array2;
						func = (<>c.<>9__5_0 = (VolumetricFogFeatureSettingPair p) => p.level);
						goto IL_00df;
					case 3:
						volumetricFogSetting3 = volumetricFogSetting4;
						array3 = array4;
						func3 = func6;
						func4 = (<>c.<>9__5_1 = (VolumetricFogFeatureSettingPair p) => p.data);
						goto IL_0102;
					case 5:
						dictionary = (volumetricFogSetting4._customSettingData = ((IEnumerable<VolumetricFogFeatureSettingPair>)(array4)).ToDictionary((Func<VolumetricFogFeatureSettingPair, PerformanceLevel>)(func6), (Func<VolumetricFogFeatureSettingPair, VolumetricFogFeatureSettingData>)(func5)));
						goto IL_0115;
					case 4:
						volumetricFogSetting = this;
						array = _settingPairs;
						func = <>c.<>9__5_0;
						if (func == null)
						{
							func2 = func;
							array2 = array;
							volumetricFogSetting2 = volumetricFogSetting;
							num = 1;
							break;
						}
						goto IL_00df;
					case 2:
						{
							return result;
						}
						IL_00df:
						func2 = func;
						array2 = array;
						volumetricFogSetting2 = volumetricFogSetting;
						num = 0;
						break;
						IL_0102:
						func5 = func4;
						func6 = func3;
						array4 = array3;
						volumetricFogSetting4 = volumetricFogSetting3;
						num = 5;
						break;
						IL_0115:
						result = dictionary;
						num = 2;
						break;
					}
				}
			}
		}

		public unsafe override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			VolumetricFogFeatureSettingData volumetricFogFeatureSettingData = ((VolumetricFogSetting)(this)).customSettingData[level];
			return VolumetricFogSetting.ApplyData(in *(VolumetricFogFeatureSettingData*)((UIntPtr)(&volumetricFogFeatureSettingData)));
		}

		public unsafe override bool ApplyAdaptiveDownLevel(PerformanceLevel baseLevel, PerformanceLevel targetLevel)
		{
			VolumetricFogFeatureSettingData volumetricFogFeatureSettingData = ((VolumetricFogSetting)(this)).customSettingData[baseLevel];
			VolumetricFogFeatureSettingData volumetricFogFeatureSettingData2 = ((VolumetricFogSetting)(this)).customSettingData[targetLevel];
			volumetricFogFeatureSettingData2.spatialFilter = volumetricFogFeatureSettingData.spatialFilter;
			volumetricFogFeatureSettingData2.temporalFilter = volumetricFogFeatureSettingData.temporalFilter;
			volumetricFogFeatureSettingData2.supportAdditionalLights = volumetricFogFeatureSettingData.supportAdditionalLights;
			return VolumetricFogSetting.ApplyData(in *(VolumetricFogFeatureSettingData*)((UIntPtr)(&volumetricFogFeatureSettingData2)));
		}

		private static bool ApplyData(in VolumetricFogFeatureSettingData data)
		{
			int num = 0;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			VolumetricFogFeature volumetricFogFeature = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset != null) ? 3 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					volumetricFogFeature = ((IEnumerable<VolumetricFogFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<VolumetricFogFeature>())).FirstOrDefault();
					num = ((UnityEngine.Object)(volumetricFogFeature) == (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 1:
					((ScriptableRendererFeature)(volumetricFogFeature)).SetActive(((data.enable ? ((byte)1) : ((byte)0))) != 0);
					((ScriptableRendererFeature)(volumetricFogFeature)).SetActive(((data.enable ? ((byte)1) : ((byte)0))) != 0);
					volumetricFogFeature.settings.enable = data.enable;
					volumetricFogFeature.settings.scale = data.scale;
					volumetricFogFeature.settings.stepCount = data.stepCount;
					volumetricFogFeature.settings.spatialFilter = data.spatialFilter;
					volumetricFogFeature.settings.temporalFilter = data.temporalFilter;
					volumetricFogFeature.settings.forceRGBA32 = data.forceRGBA32;
					volumetricFogFeature.settings.supportAdditionalLights = data.supportAdditionalLights;
					volumetricFogFeature.settings.maxAdditionalLights = data.maxAdditionalLights;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public VolumetricFogSetting()
		{
			VolumetricFogFeatureSettingPair[] array = new VolumetricFogFeatureSettingPair[5];
			array[0] = new VolumetricFogFeatureSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new VolumetricFogFeatureSettingData((byte)(1) != 0)
			};
			array[1] = new VolumetricFogFeatureSettingPair
			{
				level = (PerformanceLevel)3,
				data = new VolumetricFogFeatureSettingData((byte)(1) != 0)
			};
			array[2] = new VolumetricFogFeatureSettingPair
			{
				level = (PerformanceLevel)2,
				data = new VolumetricFogFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[3] = new VolumetricFogFeatureSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Xor((-2097817526), (-2097817525)),
				data = new VolumetricFogFeatureSettingData((byte)(1) != 0)
			};
			array[ExprUtility.Add((2018297415), (-2018297411))] = new VolumetricFogFeatureSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new VolumetricFogFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
