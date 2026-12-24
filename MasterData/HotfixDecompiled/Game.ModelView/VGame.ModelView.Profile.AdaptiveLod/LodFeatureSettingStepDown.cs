namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class LodFeatureSettingStepDown : LodFeatureBase
	{
		private PerformanceType[] targets;

		private int downSteps = 1;

		private bool isDown;

		public void Setup(PerformanceType[] settingTargets, int steps)
		{
			int num = 3;
			LodFeatureSettingStepDown lodFeatureSettingStepDown3 = default;
			LodFeatureSettingStepDown lodFeatureSettingStepDown = default;
			int num2 = default;
			while (true)
			{
				LodFeatureSettingStepDown lodFeatureSettingStepDown2;
				int num3;
				switch (num)
				{
				case 1:
					lodFeatureSettingStepDown2 = lodFeatureSettingStepDown3;
					num3 = 1;
					goto IL_0062;
				case 2:
					lodFeatureSettingStepDown2 = lodFeatureSettingStepDown3;
					num3 = steps;
					goto IL_0062;
				case 0:
					{
						lodFeatureSettingStepDown.downSteps = num2;
						return;
					}
					IL_0062:
					num2 = num3;
					lodFeatureSettingStepDown = lodFeatureSettingStepDown2;
					num = 0;
					continue;
				}
				targets = settingTargets;
				if (steps >= (1))
				{
					lodFeatureSettingStepDown3 = this;
					num = 2;
				}
				else
				{
					lodFeatureSettingStepDown3 = this;
					num = 1;
				}
			}
		}

		public override void AutoDown()
		{
			int num = 0;
			PerformanceType[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					AdaptiveSettingStepRegistry.SetRequest((PerformanceType)((int)array[num2]), (this), (downSteps));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_005c;
				case 2:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					{
						isDown = (byte)(1) != 0;
						array = targets;
						num2 = 0;
						goto IL_005c;
					}
					IL_005c:
					num = 2;
					continue;
				}
				((LodFeatureBase)(this)).AutoDown();
				if (targets == null)
				{
					return;
				}
				num = 1;
			}
		}

		public override void AutoUp()
		{
			int num = 2;
			PerformanceType[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					isDown = (byte)(0) != 0;
					array = targets;
					num2 = 0;
					goto IL_005d;
				case 1:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					AdaptiveSettingStepRegistry.SetRequest((PerformanceType)((int)array[num2]), (this), (0));
					num2 += 1;
					goto IL_005d;
				case 3:
					{
						if (targets == null)
						{
							return;
						}
						num = 4;
						continue;
					}
					IL_005d:
					num = 1;
					continue;
				}
				((LodFeatureBase)(this)).AutoUp();
				if (!isDown)
				{
					return;
				}
				num = 3;
			}
		}
	}
}
