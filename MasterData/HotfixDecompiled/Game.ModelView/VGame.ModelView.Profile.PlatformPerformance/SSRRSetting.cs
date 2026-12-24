namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "SSRRSetting", menuName = "性能分级配置文件/SSRRSetting", order = 1)]
	public class SSRRSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<SSRRSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<SSRRSettingPair, SSRRSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(SSRRSettingPair p)
			{
				return p.level;
			}

			internal SSRRSettingData <get_customSettingData>b__5_1(SSRRSettingPair p)
			{
				return p.data;
			}
		}

		public SSRRSettingData data;

		private Dictionary<PerformanceLevel, SSRRSettingData> _customSettingData;

		[SerializeField]
		private SSRRSettingPair[] _settingPairs;

		public override string showName => ((PerformanceType)ExprUtility.Add((1343776737), (-1343776723))/*cast due to constrained. prefix*/).ToString();

		public Dictionary<PerformanceLevel, SSRRSettingData> customSettingData
		{
			get
			{
				int num = 0;
				SSRRSetting sSRRSetting2 = default;
				SSRRSettingPair[] array2 = default;
				Func<SSRRSettingPair, PerformanceLevel> func3 = default;
				Func<SSRRSettingPair, SSRRSettingData> func5 = default;
				Func<SSRRSettingPair, PerformanceLevel> func6 = default;
				SSRRSettingPair[] array4 = default;
				SSRRSetting sSRRSetting4 = default;
				Dictionary<PerformanceLevel, SSRRSettingData> result = default;
				while (true)
				{
					SSRRSetting sSRRSetting3;
					SSRRSettingPair[] array3;
					Func<SSRRSettingPair, PerformanceLevel> func2;
					Func<SSRRSettingPair, SSRRSettingData> func4;
					SSRRSetting sSRRSetting;
					SSRRSettingPair[] array;
					Func<SSRRSettingPair, PerformanceLevel> func;
					Dictionary<PerformanceLevel, SSRRSettingData> dictionary;
					switch (num)
					{
					case 1:
						sSRRSetting3 = sSRRSetting2;
						array3 = array2;
						func2 = func3;
						func4 = <>c.<>9__5_1;
						if (func4 == null)
						{
							func5 = func4;
							func6 = func2;
							array4 = array3;
							sSRRSetting4 = sSRRSetting3;
							num = 5;
							break;
						}
						goto IL_0105;
					case 2:
						sSRRSetting = this;
						array = _settingPairs;
						func = <>c.<>9__5_0;
						if (func == null)
						{
							func3 = func;
							array2 = array;
							sSRRSetting2 = sSRRSetting;
							num = 6;
							break;
						}
						goto IL_00e2;
					case 3:
						dictionary = (sSRRSetting4._customSettingData = ((IEnumerable<SSRRSettingPair>)(array4)).ToDictionary((Func<SSRRSettingPair, PerformanceLevel>)(func6), (Func<SSRRSettingPair, SSRRSettingData>)(func5)));
						goto IL_0118;
					case 5:
						sSRRSetting3 = sSRRSetting4;
						array3 = array4;
						func2 = func6;
						func4 = (<>c.<>9__5_1 = (SSRRSettingPair p) => p.data);
						goto IL_0105;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 2;
							break;
						}
						goto IL_0118;
					case 6:
						sSRRSetting = sSRRSetting2;
						array = array2;
						func = (<>c.<>9__5_0 = (SSRRSettingPair p) => p.level);
						goto IL_00e2;
					case 4:
						{
							return result;
						}
						IL_0118:
						result = dictionary;
						num = 4;
						break;
						IL_0105:
						func5 = func4;
						func6 = func2;
						array4 = array3;
						sSRRSetting4 = sSRRSetting3;
						num = 3;
						break;
						IL_00e2:
						func3 = func;
						array2 = array;
						sSRRSetting2 = sSRRSetting;
						num = 1;
						break;
					}
				}
			}
		}

		public void Init()
		{
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 1;
			global::ShinySSRR.ShinySSRR shinySSRR = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					shinySSRR = ((IEnumerable<global::ShinySSRR.ShinySSRR>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<global::ShinySSRR.ShinySSRR>())).FirstOrDefault();
					num = ((!(UnityEngine.Object)(shinySSRR) == (UnityEngine.Object)(null)) ? 2 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset != null) ? 0 : 4);
					break;
				case 2:
				{
					SSRRSettingData sSRRSettingData = ((SSRRSetting)(this)).customSettingData[level];
					((ScriptableRendererFeature)(shinySSRR)).SetActive(((sSRRSettingData.enable ? ((byte)1) : ((byte)0))) != 0);
					shinySSRR.raytracingPreset = sSRRSettingData.quality;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				}
			}
		}

		public SSRRSetting()
		{
			SSRRSettingPair[] array = new SSRRSettingPair[5];
			array[0] = new SSRRSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				data = new SSRRSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = new SSRRSettingPair
			{
				level = (PerformanceLevel)3,
				data = new SSRRSettingData((byte)(1) != 0)
			};
			array[2] = new SSRRSettingPair
			{
				level = (PerformanceLevel)2,
				data = new SSRRSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[3] = new SSRRSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new SSRRSettingData((byte)(1) != 0)
			};
			array[4] = new SSRRSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new SSRRSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
