namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class LodFeaturePerObjectShadow : LodFeatureBase
	{
		private PerformanceLevel originLevel = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411));

		public override void AutoDown()
		{
			int num = 1;
			CustomSetting customSetting = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					((LodFeatureBase)(this)).AutoDown();
					PerformanceType performanceType = (PerformanceType)2;
					customSetting = PerformanceManager.GetCustomSetting((string)(performanceType.ToString()));
					if ((UnityEngine.Object)(customSetting) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				}
				case 0:
					originLevel = ((CustomSetting)(customSetting)).level;
					((CustomSetting)(customSetting)).ApplyCustomSettingLevel((PerformanceLevel)(0));
					return;
				}
				num = 0;
			}
		}

		public override void AutoUp()
		{
			int num = 0;
			CustomSetting customSetting = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CustomSetting)(customSetting)).ApplyCustomSettingLevel((PerformanceLevel)((int)originLevel));
					return;
				}
				((LodFeatureBase)(this)).AutoUp();
				PerformanceType performanceType = (PerformanceType)2;
				customSetting = PerformanceManager.GetCustomSetting((string)(performanceType.ToString()));
				if ((UnityEngine.Object)(customSetting) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
