namespace VGame.ModelView.Profile.PlatformPerformance
{
	[CreateAssetMenu(fileName = "DynamicSmearSetting", menuName = "性能分级配置文件/DynamicSmearSetting", order = 1)]
	public sealed class DynamicSmearSetting : CustomSetting
	{
		private enum Quality
		{
			[InspectorName("关闭")]
			Off,
			[InspectorName("低")]
			Low,
			[InspectorName("高")]
			High
		}

		[Serializable]
		private struct SettingPair
		{
			public PerformanceLevel level;

			public Quality data;
		}

		[SerializeField]
		private SettingPair[] _settingPairs;

		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)23;
				return performanceType.ToString();
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 0;
			DynamicSmearRenderFeature dynamicSmearRenderFeature = default;
			SettingPair settingPair = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			SettingPair[] settingPairs = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DynamicSmearRenderFeature)(dynamicSmearRenderFeature)).SetQuality(((((uint)settingPair.data > (uint)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (((settingPair.data == (Quality)2) ? ((byte)1) : ((byte)0))) != 0);
					return (byte)(1) != 0;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset == null) ? 9 : 7);
					break;
				case 3:
					settingPair = settingPairs[num2];
					num = ((settingPair.level != level) ? 6 : 1);
					break;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012f;
				case 4:
					num = ((num2 >= settingPairs.Length) ? 5 : 3);
					break;
				case 7:
					dynamicSmearRenderFeature = ((IEnumerable<DynamicSmearRenderFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<DynamicSmearRenderFeature>())).FirstOrDefault();
					num = ((!(UnityEngine.Object)(dynamicSmearRenderFeature) == (UnityEngine.Object)(null)) ? 2 : 8);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					settingPairs = _settingPairs;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012f;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_012f:
					num = 4;
					break;
				}
			}
		}

		public DynamicSmearSetting()
		{
			SettingPair[] array = new SettingPair[3];
			array[0] = new SettingPair
			{
				level = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0)),
				data = (Quality)(0)
			};
			array[1] = new SettingPair
			{
				level = (PerformanceLevel)ExprUtility.Xor((-2097817526), (-2097817525)),
				data = (Quality)(1)
			};
			array[2] = new SettingPair
			{
				level = (PerformanceLevel)2,
				data = (Quality)2
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
