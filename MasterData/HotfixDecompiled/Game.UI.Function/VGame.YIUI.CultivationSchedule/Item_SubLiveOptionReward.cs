namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_SubLiveOptionReward : Item_SubLiveOptionRewardBase
	{
		private Item_SubLiveOptionRewardData _rewardData;

		private const int HostRewardTextID = 300624;

		private const int GlobalRewardTextID = 300625;

		public void UpdateReward(Item_SubLiveOptionRewardData rewardData)
		{
			int num = ((rewardData != null) ? 9 : 0);
			GameObject gameObject3 = default;
			Item_SubLiveOptionReward item_SubLiveOptionReward = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num4 = default;
			string text = default;
			Item_SubLiveOptionReward item_SubLiveOptionReward3 = default;
			int num6 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject4;
				int num7;
				Item_SubLiveOptionReward item_SubLiveOptionReward2;
				int num5;
				TextMeshProUGUI textMeshProUGUI;
				int num3;
				switch (num)
				{
				case 6:
					gameObject4 = gameObject3;
					num7 = (((_rewardData.IsGlobal ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0338;
				case 14:
					item_SubLiveOptionReward2 = item_SubLiveOptionReward;
					num5 = 1;
					goto IL_0361;
				case 1:
					textMeshProUGUI = textMeshProUGUI2;
					num3 = 300625;
					goto IL_038a;
				case 12:
					((TMP_Text)(((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(string.Empty);
					((TMP_Text)(((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetRewardName((cfg.Cultivation.ERewardType)((int)_rewardData.RewardType)));
					return;
				case 3:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(ZString.Format((string)(Lang.GetText((num4), (((byte)(0))) != 0)), (string)(text)));
					return;
				case 7:
				{
					text = CultivationViewUtil.GetRewardName((cfg.Cultivation.ERewardType)((int)_rewardData.RewardType));
					((TMP_Text)(((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (_rewardData.Number)));
					TextMeshProUGUI textMeshProUGUI4 = ((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (!_rewardData.IsGlobal)
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 13;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 1;
					}
					break;
				}
				case 2:
					gameObject4 = gameObject3;
					num7 = 0;
					goto IL_0338;
				case 5:
				{
					((Item_SubLiveOptionRewardBase)(item_SubLiveOptionReward3)).ApplyStateisActive((Item_SubLiveOptionRewardBase.EisActive)(num6));
					cfg.Cultivation.ERewardType rewardType = _rewardData.RewardType;
					switch (rewardType - 2)
					{
					case cfg.Cultivation.ERewardType.Fans:
					case cfg.Cultivation.ERewardType.Points:
					case cfg.Cultivation.ERewardType.Willpower:
						num = 7;
						break;
					default:
						num = 8;
						break;
					case cfg.Cultivation.ERewardType.Special:
						num = 11;
						break;
					case cfg.Cultivation.ERewardType.Perception:
						num = 12;
						break;
					}
					break;
				}
				case 9:
				{
					_rewardData = rewardData;
					CultivationUtil.IsSpecialReward((cfg.Cultivation.ERewardType)((int)_rewardData.RewardType));
					bool flag = CultivationUtil.IsAttributeReward((cfg.Cultivation.ERewardType)((int)_rewardData.RewardType));
					CultivationUtil.IsExperienceCardReward((cfg.Cultivation.ERewardType)((int)_rewardData.RewardType));
					GameObject gameObject2 = ((UnityEngine.Component)(((Item_SubLiveOptionRewardBase)(this)).u_ComIconRectTransform)).gameObject;
					if (flag)
					{
						gameObject3 = gameObject2;
						num = 6;
					}
					else
					{
						gameObject3 = gameObject2;
						num = 2;
					}
					break;
				}
				default:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 13:
					textMeshProUGUI = textMeshProUGUI2;
					num3 = 300624;
					goto IL_038a;
				case 11:
					((TMP_Text)(((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(string.Empty);
					((TMP_Text)(((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(_rewardData.CardName);
					return;
				case 10:
					item_SubLiveOptionReward2 = item_SubLiveOptionReward;
					num5 = 0;
					goto IL_0361;
				case 4:
					((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
					((UIStateBinder)(((Item_SubLiveOptionRewardBase)(this)).u_ComColor)).ApplyState(((int)_rewardData.RarityType));
					if (!rewardData.Required)
					{
						item_SubLiveOptionReward = this;
						num = 14;
					}
					else
					{
						item_SubLiveOptionReward = this;
						num = 10;
					}
					break;
				case 8:
					{
						((TMP_Text)(((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (_rewardData.Number)));
						((TMP_Text)(((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetRewardName((cfg.Cultivation.ERewardType)((int)_rewardData.RewardType)));
						return;
					}
					IL_038a:
					num4 = num3;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 3;
					break;
					IL_0361:
					num6 = num5;
					item_SubLiveOptionReward3 = item_SubLiveOptionReward2;
					num = 5;
					break;
					IL_0338:
					num2 = num7;
					gameObject = gameObject4;
					num = 4;
					break;
				}
			}
		}

		public void UpdateRewardBonus(int bonus)
		{
						goto __obf_state_760_default;
			__obf_state_760_default:
				if (!CultivationUtil.IsAttributeReward((cfg.Cultivation.ERewardType)((int)_rewardData.RewardType)))
				{
					goto __obf_state_760_0;
				}
				goto IL_001a;
			__obf_state_760_0:
				if (CultivationUtil.IsTeamReward((cfg.Cultivation.ERewardType)((int)_rewardData.RewardType)))
				{
					goto IL_001a;
				}
				return;
			__obf_state_760_1:
				{
					((TMP_Text)(((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (bonus)));
					return;
				}
			IL_001a:
				goto __obf_state_760_1;


		}
	}
}
