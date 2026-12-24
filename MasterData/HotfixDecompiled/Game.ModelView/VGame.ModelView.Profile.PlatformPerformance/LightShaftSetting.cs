namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "LightShaftSetting", menuName = "性能分级配置文件/LightShaftSetting", order = 1)]
	public class LightShaftSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<LightShaftSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<LightShaftSettingPair, LightShaftSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(LightShaftSettingPair p)
			{
				return p.level;
			}

			internal LightShaftSettingData <get_customSettingData>b__5_1(LightShaftSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private LightShaftSettingPair[] _settingPairs;

		private Dictionary<PerformanceLevel, LightShaftSettingData> _customSettingData;

		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)18;
				return performanceType.ToString();
			}
		}

		public Dictionary<PerformanceLevel, LightShaftSettingData> customSettingData
		{
			get
			{
				int num = 4;
				Func<LightShaftSettingPair, PerformanceLevel> func2 = default;
				LightShaftSettingPair[] array2 = default;
				LightShaftSetting lightShaftSetting2 = default;
				LightShaftSetting lightShaftSetting3 = default;
				LightShaftSettingPair[] array3 = default;
				Func<LightShaftSettingPair, PerformanceLevel> func5 = default;
				Func<LightShaftSettingPair, LightShaftSettingData> func4 = default;
				Dictionary<PerformanceLevel, LightShaftSettingData> result = default;
				while (true)
				{
					LightShaftSetting lightShaftSetting4;
					LightShaftSettingPair[] array4;
					Func<LightShaftSettingPair, PerformanceLevel> func6;
					Dictionary<PerformanceLevel, LightShaftSettingData> dictionary;
					LightShaftSetting lightShaftSetting;
					LightShaftSettingPair[] array;
					Func<LightShaftSettingPair, PerformanceLevel> func;
					Func<LightShaftSettingPair, LightShaftSettingData> func3;
					switch (num)
					{
					case 1:
						lightShaftSetting4 = this;
						array4 = _settingPairs;
						func6 = <>c.<>9__5_0;
						if (func6 == null)
						{
							func2 = func6;
							array2 = array4;
							lightShaftSetting2 = lightShaftSetting4;
							num = 5;
							break;
						}
						goto IL_00e2;
					case 5:
						lightShaftSetting4 = lightShaftSetting2;
						array4 = array2;
						func6 = (<>c.<>9__5_0 = (LightShaftSettingPair p) => p.level);
						goto IL_00e2;
					case 6:
						dictionary = (lightShaftSetting3._customSettingData = ((IEnumerable<LightShaftSettingPair>)(array3)).ToDictionary((Func<LightShaftSettingPair, PerformanceLevel>)(func5), (Func<LightShaftSettingPair, LightShaftSettingData>)(func4)));
						goto IL_0118;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 1;
							break;
						}
						goto IL_0118;
					case 3:
						lightShaftSetting = lightShaftSetting3;
						array = array3;
						func = func5;
						func3 = (<>c.<>9__5_1 = (LightShaftSettingPair p) => p.data);
						goto IL_0105;
					case 0:
						lightShaftSetting = lightShaftSetting2;
						array = array2;
						func = func2;
						func3 = <>c.<>9__5_1;
						if (func3 == null)
						{
							func4 = func3;
							func5 = func;
							array3 = array;
							lightShaftSetting3 = lightShaftSetting;
							num = 3;
							break;
						}
						goto IL_0105;
					case 2:
						{
							return result;
						}
						IL_0105:
						func4 = func3;
						func5 = func;
						array3 = array;
						lightShaftSetting3 = lightShaftSetting;
						num = 6;
						break;
						IL_00e2:
						func2 = func6;
						array2 = array4;
						lightShaftSetting2 = lightShaftSetting4;
						num = 0;
						break;
						IL_0118:
						result = dictionary;
						num = 2;
						break;
					}
				}
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 1;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			LightShaftRendererFeature lightShaftRendererFeature = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset != null) ? 2 : 3);
					break;
				case 2:
					lightShaftRendererFeature = ((IEnumerable<LightShaftRendererFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<LightShaftRendererFeature>())).FirstOrDefault();
					num = ((UnityEngine.Object)(lightShaftRendererFeature) == (UnityEngine.Object)(null) ? 4 : 0);
					break;
				case 0:
				{
					LightShaftSettingData lightShaftSettingData = ((LightShaftSetting)(this)).customSettingData[level];
					((ScriptableRendererFeature)(lightShaftRendererFeature)).SetActive(((lightShaftSettingData.enable ? ((byte)1) : ((byte)0))) != 0);
					lightShaftRendererFeature.settings.enable = lightShaftSettingData.enable;
					lightShaftRendererFeature.settings.sampleQuality = lightShaftSettingData.sampleQuality;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				}
			}
		}

		public LightShaftSetting()
		{
			LightShaftSettingPair[] array = new LightShaftSettingPair[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = new LightShaftSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new LightShaftSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[1] = new LightShaftSettingPair
			{
				level = (PerformanceLevel)3,
				data = new LightShaftSettingData((byte)(1) != 0)
			};
			array[2] = new LightShaftSettingPair
			{
				level = (PerformanceLevel)2,
				data = new LightShaftSettingData((byte)(1) != 0)
			};
			array[3] = new LightShaftSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new LightShaftSettingData((byte)(1) != 0)
			};
			array[4] = new LightShaftSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0)),
				data = new LightShaftSettingData((byte)(1) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
