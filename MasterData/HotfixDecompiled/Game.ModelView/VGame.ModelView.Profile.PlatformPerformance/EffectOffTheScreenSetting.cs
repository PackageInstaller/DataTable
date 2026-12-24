namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "EffectOffTheScreenFeatureSetting", menuName = "性能分级配置文件/EffectOffTheScreenFeatureSetting", order = 1)]
	public class EffectOffTheScreenSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<EffectOffTheScreenFeatureSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<EffectOffTheScreenFeatureSettingPair, EffectOffTheScreenFeatureSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(EffectOffTheScreenFeatureSettingPair p)
			{
				return p.level;
			}

			internal EffectOffTheScreenFeatureSettingData <get_customSettingData>b__5_1(EffectOffTheScreenFeatureSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private EffectOffTheScreenFeatureSettingPair[] _settingPairs;

		private Dictionary<PerformanceLevel, EffectOffTheScreenFeatureSettingData> _customSettingData;

		public override string showName => ((PerformanceType)ExprUtility.Xor((2145438344), (2145438343))/*cast due to constrained. prefix*/).ToString();

		public Dictionary<PerformanceLevel, EffectOffTheScreenFeatureSettingData> customSettingData
		{
			get
			{
				int num = 5;
				Func<EffectOffTheScreenFeatureSettingPair, PerformanceLevel> func2 = default;
				EffectOffTheScreenFeatureSettingPair[] array2 = default;
				EffectOffTheScreenSetting effectOffTheScreenSetting2 = default;
				Func<EffectOffTheScreenFeatureSettingPair, EffectOffTheScreenFeatureSettingData> func4 = default;
				Func<EffectOffTheScreenFeatureSettingPair, PerformanceLevel> func3 = default;
				EffectOffTheScreenFeatureSettingPair[] array3 = default;
				EffectOffTheScreenSetting effectOffTheScreenSetting3 = default;
				Dictionary<PerformanceLevel, EffectOffTheScreenFeatureSettingData> result = default;
				while (true)
				{
					EffectOffTheScreenSetting effectOffTheScreenSetting;
					EffectOffTheScreenFeatureSettingPair[] array;
					Func<EffectOffTheScreenFeatureSettingPair, PerformanceLevel> func;
					EffectOffTheScreenSetting effectOffTheScreenSetting4;
					EffectOffTheScreenFeatureSettingPair[] array4;
					Func<EffectOffTheScreenFeatureSettingPair, PerformanceLevel> func5;
					Func<EffectOffTheScreenFeatureSettingPair, EffectOffTheScreenFeatureSettingData> func6;
					Dictionary<PerformanceLevel, EffectOffTheScreenFeatureSettingData> dictionary;
					switch (num)
					{
					case 1:
						effectOffTheScreenSetting = this;
						array = _settingPairs;
						func = <>c.<>9__5_0;
						if (func == null)
						{
							func2 = func;
							array2 = array;
							effectOffTheScreenSetting2 = effectOffTheScreenSetting;
							num = 3;
							break;
						}
						goto IL_00eb;
					case 6:
						effectOffTheScreenSetting4 = effectOffTheScreenSetting2;
						array4 = array2;
						func5 = func2;
						func6 = <>c.<>9__5_1;
						if (func6 == null)
						{
							func4 = func6;
							func3 = func5;
							array3 = array4;
							effectOffTheScreenSetting3 = effectOffTheScreenSetting4;
							num = 0;
							break;
						}
						goto IL_010e;
					case 0:
						effectOffTheScreenSetting4 = effectOffTheScreenSetting3;
						array4 = array3;
						func5 = func3;
						func6 = (<>c.<>9__5_1 = (EffectOffTheScreenFeatureSettingPair p) => p.data);
						goto IL_010e;
					case 3:
						effectOffTheScreenSetting = effectOffTheScreenSetting2;
						array = array2;
						func = (<>c.<>9__5_0 = (EffectOffTheScreenFeatureSettingPair p) => p.level);
						goto IL_00eb;
					case 2:
						dictionary = (effectOffTheScreenSetting3._customSettingData = ((IEnumerable<EffectOffTheScreenFeatureSettingPair>)(array3)).ToDictionary((Func<EffectOffTheScreenFeatureSettingPair, PerformanceLevel>)(func3), (Func<EffectOffTheScreenFeatureSettingPair, EffectOffTheScreenFeatureSettingData>)(func4)));
						goto IL_0121;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 1;
							break;
						}
						goto IL_0121;
					case 4:
						{
							return result;
						}
						IL_0121:
						result = dictionary;
						num = 4;
						break;
						IL_00eb:
						func2 = func;
						array2 = array;
						effectOffTheScreenSetting2 = effectOffTheScreenSetting;
						num = 6;
						break;
						IL_010e:
						func4 = func6;
						func3 = func5;
						array3 = array4;
						effectOffTheScreenSetting3 = effectOffTheScreenSetting4;
						num = 2;
						break;
					}
				}
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 9;
			EffectOffTheScreenFeature effectOffTheScreenFeature = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			EffectOffTheScreenFeature.EffectOffTheScreenSetting effectOffTheScreenSetting5 = default;
			EffectOffTheScreenFeatureSettingData effectOffTheScreenFeatureSettingData = default;
			EffectOffTheScreenFeature.EffectOffTheScreenSetting effectOffTheScreenSetting3 = default;
			bool flag = default;
			EffectOffTheScreenFeature.EffectOffTheScreenSetting effectOffTheScreenSetting4 = default;
			float effectRTResolutionScale = default;
			EffectOffTheScreenFeature.EffectOffTheScreenSetting effectOffTheScreenSetting = default;
			float depthRTResolutionScale = default;
			while (true)
			{
				EffectOffTheScreenFeature.EffectOffTheScreenSetting effectOffTheScreenSetting6;
				float num3;
				EffectOffTheScreenFeature.EffectOffTheScreenSetting effectOffTheScreenSetting2;
				float num2;
				switch (num)
				{
				case 5:
					effectOffTheScreenFeature = ((IEnumerable<EffectOffTheScreenFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<EffectOffTheScreenFeature>())).FirstOrDefault();
					num = ((UnityEngine.Object)(effectOffTheScreenFeature) == (UnityEngine.Object)(null) ? 0 : 6);
					break;
				case 1:
					effectOffTheScreenSetting6 = effectOffTheScreenSetting5;
					num3 = effectOffTheScreenFeatureSettingData.depthRTResolutionScale;
					goto IL_01d4;
				case 4:
					effectOffTheScreenSetting6 = effectOffTheScreenSetting5;
					num3 = effectOffTheScreenFeatureSettingData.depthRTResolutionScaleWithSuperResolution;
					goto IL_01d4;
				case 8:
					effectOffTheScreenSetting2 = effectOffTheScreenSetting3;
					num2 = effectOffTheScreenFeatureSettingData.effectRTResolutionScale;
					goto IL_01a8;
				case 3:
					effectOffTheScreenSetting2 = effectOffTheScreenSetting3;
					num2 = effectOffTheScreenFeatureSettingData.effectRTResolutionScaleWithSuperResolution;
					goto IL_01a8;
				case 6:
				{
					effectOffTheScreenFeatureSettingData = ((EffectOffTheScreenSetting)(this)).customSettingData[level];
					effectOffTheScreenFeature._Setting.enable = effectOffTheScreenFeatureSettingData.enable;
					flag = SuperResolutionSetting.IsUpscalerActive;
					effectOffTheScreenFeature._Setting.enableDepthRTScale = effectOffTheScreenFeatureSettingData.enableDepthRTScale;
					EffectOffTheScreenFeature.EffectOffTheScreenSetting setting2 = effectOffTheScreenFeature._Setting;
					if (!flag)
					{
						effectOffTheScreenSetting3 = setting2;
						num = 8;
					}
					else
					{
						effectOffTheScreenSetting3 = setting2;
						num = 3;
					}
					break;
				}
				case 7:
				{
					effectOffTheScreenSetting4.effectRTResolutionScale = effectRTResolutionScale;
					EffectOffTheScreenFeature.EffectOffTheScreenSetting setting = effectOffTheScreenFeature._Setting;
					if (!flag)
					{
						effectOffTheScreenSetting5 = setting;
						num = 1;
					}
					else
					{
						effectOffTheScreenSetting5 = setting;
						num = 4;
					}
					break;
				}
				case 2:
					return (byte)(0) != 0;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset == null) ? 2 : 5);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					{
						effectOffTheScreenSetting.depthRTResolutionScale = depthRTResolutionScale;
						return (byte)(1) != 0;
					}
					IL_01a8:
					effectRTResolutionScale = num2;
					effectOffTheScreenSetting4 = effectOffTheScreenSetting2;
					num = 7;
					break;
					IL_01d4:
					depthRTResolutionScale = num3;
					effectOffTheScreenSetting = effectOffTheScreenSetting6;
					num = 10;
					break;
				}
			}
		}

		public EffectOffTheScreenSetting()
		{
			EffectOffTheScreenFeatureSettingPair[] array = new EffectOffTheScreenFeatureSettingPair[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = new EffectOffTheScreenFeatureSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				data = new EffectOffTheScreenFeatureSettingData((byte)(1) != 0)
			};
			array[1] = new EffectOffTheScreenFeatureSettingPair
			{
				level = (PerformanceLevel)3,
				data = new EffectOffTheScreenFeatureSettingData((byte)(1) != 0)
			};
			array[2] = new EffectOffTheScreenFeatureSettingPair
			{
				level = (PerformanceLevel)2,
				data = new EffectOffTheScreenFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[3] = new EffectOffTheScreenFeatureSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Xor((-2097817526), (-2097817525)),
				data = new EffectOffTheScreenFeatureSettingData((byte)(1) != 0)
			};
			array[4] = new EffectOffTheScreenFeatureSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new EffectOffTheScreenFeatureSettingData((byte)(1) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
