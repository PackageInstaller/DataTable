namespace VGame.ModelView.Profile.PlatformPerformance
{
	[CreateAssetMenu(fileName = "AdditionalLightSetting", menuName = "性能分级配置文件/AdditionalLightSetting", order = 1)]
	public class AdditionalLightSetting : CustomSetting
	{
		[SerializeField]
		private AdditionalLightSettingPair[] _settingPairs;

		public override string showName => ((PerformanceType)(24)/*cast due to constrained. prefix*/).ToString();

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 1;
			int num2 = default;
			AdditionalLightSettingPair additionalLightSettingPair = default;
			AdditionalLightSettingPair[] settingPairs = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0099;
				case 5:
					AdditionalLightBudget.SetParams((additionalLightSettingPair.data.overdrawBudget), (additionalLightSettingPair.data.maxShadowLights));
					return (byte)(1) != 0;
				case 4:
					additionalLightSettingPair = settingPairs[num2];
					num = ((additionalLightSettingPair.level == level) ? 5 : 0);
					break;
				default:
					settingPairs = _settingPairs;
					num2 = 0;
					goto IL_0099;
				case 2:
					num = ((num2 >= settingPairs.Length) ? 3 : 4);
					break;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0099:
					num = 2;
					break;
				}
			}
		}

		public AdditionalLightSetting()
		{
			AdditionalLightSettingPair[] array = new AdditionalLightSettingPair[5];
			array[0] = new AdditionalLightSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new AdditionalLightSettingData
				{
					overdrawBudget = 943836882,
					maxShadowLights = -1
				}
			};
			array[1] = new AdditionalLightSettingPair
			{
				level = (PerformanceLevel)3,
				data = new AdditionalLightSettingData
				{
					overdrawBudget = -875652431,
					maxShadowLights = 6
				}
			};
			array[2] = new AdditionalLightSettingPair
			{
				level = (PerformanceLevel)2,
				data = new AdditionalLightSettingData
				{
					overdrawBudget = -1492999995,
					maxShadowLights = ExprUtility.Add((2018297415), (-2018297411))
				}
			};
			array[3] = new AdditionalLightSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new AdditionalLightSettingData
				{
					overdrawBudget = -1719887780,
					maxShadowLights = 2
				}
			};
			array[4] = new AdditionalLightSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0)),
				data = new AdditionalLightSettingData
				{
					overdrawBudget = 1908845755,
					maxShadowLights = (1)
				}
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
