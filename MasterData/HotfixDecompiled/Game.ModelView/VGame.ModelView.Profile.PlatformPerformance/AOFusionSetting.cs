namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "AOFusionFeatureSetting", menuName = "性能分级配置文件/AOFusionFeatureSetting", order = 1)]
	public class AOFusionSetting : BattleCustomSetting<AOFusionFeatureSettingPair, AOFusionFeatureSettingData>
	{
		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)17;
				return performanceType.ToString();
			}
		}

		public AOFusionSetting()
		{
			AOFusionFeatureSettingPair[] array = new AOFusionFeatureSettingPair[5];
			array[0] = new AOFusionFeatureSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				data = new AOFusionFeatureSettingData((byte)(1) != 0)
			};
			array[1] = new AOFusionFeatureSettingPair
			{
				level = (PerformanceLevel)3,
				data = new AOFusionFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[2] = new AOFusionFeatureSettingPair
			{
				level = (PerformanceLevel)2,
				data = new AOFusionFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[3] = new AOFusionFeatureSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new AOFusionFeatureSettingData((byte)(1) != 0)
			};
			array[ExprUtility.Add((2018297415), (-2018297411))] = new AOFusionFeatureSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new AOFusionFeatureSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			_settingPairs = array;
		}

		public unsafe override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 6;
			AOFusionFeatureSettingData aOFusionFeatureSettingData = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			AOFusionRendererFeature aOFusionRendererFeature = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((CustomSetting<AOFusionFeatureSettingPair, AOFusionFeatureSettingData>)(this)).TryGetData((PerformanceLevel)((int)level), out *(AOFusionFeatureSettingData*)((UIntPtr)(&aOFusionFeatureSettingData))) ? 4 : 3);
					break;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = (((object)universalRenderPipelineAsset == null) ? 5 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					aOFusionRendererFeature = ((IEnumerable<AOFusionRendererFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<AOFusionRendererFeature>())).FirstOrDefault();
					num = ((UnityEngine.Object)(aOFusionRendererFeature) == (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 4:
					aOFusionRendererFeature.settings.enable = aOFusionFeatureSettingData.enable;
					aOFusionRendererFeature.settings.donwsample = aOFusionFeatureSettingData.donwsample;
					aOFusionRendererFeature.settings.gtaoUseTemporalFilter = aOFusionFeatureSettingData.gtaoUseTemporalFilter;
					aOFusionRendererFeature.settings.gtaoQuality = aOFusionFeatureSettingData.gtaoQuality;
					return (byte)(1) != 0;
				}
			}
		}
	}
}
