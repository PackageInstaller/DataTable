namespace VGame.YIUI.CultivationSchedule
{
	public sealed class CultivationScheduleReward : CultivationScheduleRewardBase
	{
		private CultivationScheduleRewardData _data;

		protected override void Initialize()
		{
		}

		public void Update(CultivationScheduleRewardData data, bool isActive)
		{
			switch ((data != null) ? 0 : 1)
			{
			default:
				((UIBase)(this)).SetActive((((byte)(0))) != 0);
				break;
			case 0:
				_data = data;
				((UIBase)(this)).SetActive((((byte)(1))) != 0);
				((CultivationScheduleReward)(this)).UpdateReward();
				((CultivationScheduleReward)(this)).UpdateActiveState(((isActive ? ((byte)1) : ((byte)0))) != 0);
				break;
			}
		}

		private void UpdateReward()
		{
			((TMP_Text)(((CultivationScheduleRewardBase)(this)).u_ComText_RewardTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetLeftTipRewardName((cfg.Cultivation.ERewardType)((int)_data.RewardType)));
		}

		public void UpdateActiveState(bool isActive)
		{
			int num = 2;
			CultivationScheduleReward cultivationScheduleReward3 = default;
			CultivationScheduleReward cultivationScheduleReward = default;
			int num2 = default;
			while (true)
			{
				CultivationScheduleReward cultivationScheduleReward2;
				int num3;
				switch (num)
				{
				case 3:
					cultivationScheduleReward2 = cultivationScheduleReward3;
					num3 = 1;
					goto IL_0079;
				case 1:
					cultivationScheduleReward2 = cultivationScheduleReward3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0079;
				case 0:
					{
						((CultivationScheduleRewardBase)(cultivationScheduleReward)).ApplyStatestates((CultivationScheduleRewardBase.Estates)(num2));
						return;
					}
					IL_0079:
					num2 = num3;
					cultivationScheduleReward = cultivationScheduleReward2;
					num = 0;
					continue;
				}
				((CultivationScheduleRewardBase)(this)).ApplyStatecolor((CultivationScheduleRewardBase.Ecolor)((int)_data.RarityType));
				if (!isActive)
				{
					cultivationScheduleReward3 = this;
					num = 3;
				}
				else
				{
					cultivationScheduleReward3 = this;
					num = 1;
				}
			}
		}
	}
}
