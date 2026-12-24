namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_SubTrainingOptionReward : Item_SubTrainingOptionRewardBase
	{
		public void UpdateReward(CultivationScheduleRewardData rewardData, int rewardAmount, bool isHighestReward)
		{
			int num = ((rewardData == null) ? 2 : 3);
			Item_SubTrainingOptionReward item_SubTrainingOptionReward3 = default;
			Item_SubTrainingOptionReward item_SubTrainingOptionReward = default;
			int num2 = default;
			while (true)
			{
				Item_SubTrainingOptionReward item_SubTrainingOptionReward2;
				int num3;
				switch (num)
				{
				case 4:
					item_SubTrainingOptionReward2 = item_SubTrainingOptionReward3;
					num3 = 0;
					goto IL_0102;
				default:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
				{
					int num4 = (int)(rewardData.RewardType - 2);
					((UIStateBinder)(((Item_SubTrainingOptionRewardBase)(this)).u_ComRewardTypeBinder)).ApplyState((num4));
					((TMP_Text)(((Item_SubTrainingOptionRewardBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (rewardAmount)));
					((UIStateBinder)(((Item_SubTrainingOptionRewardBase)(this)).u_ComColor)).ApplyState(((int)rewardData.RarityType));
					if (!isHighestReward)
					{
						item_SubTrainingOptionReward3 = this;
						num = 0;
					}
					else
					{
						item_SubTrainingOptionReward3 = this;
						num = 4;
					}
					break;
				}
				case 0:
					item_SubTrainingOptionReward2 = item_SubTrainingOptionReward3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0102;
				case 1:
					{
						((Item_SubTrainingOptionRewardBase)(item_SubTrainingOptionReward)).ApplyStateAccentColor((Item_SubTrainingOptionRewardBase.EAccentColor)(num2));
						return;
					}
					IL_0102:
					num2 = num3;
					item_SubTrainingOptionReward = item_SubTrainingOptionReward2;
					num = 1;
					break;
				}
			}
		}
	}
}
