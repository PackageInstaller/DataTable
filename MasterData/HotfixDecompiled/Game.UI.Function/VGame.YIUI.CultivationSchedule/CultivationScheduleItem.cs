namespace VGame.YIUI.CultivationSchedule
{
	public sealed class CultivationScheduleItem : CultivationScheduleItemBase
	{
		private List<CultivationScheduleReward> _rewardComponents = new List<CultivationScheduleReward>();

		protected override void Initialize()
		{
			((CultivationScheduleItem)(this)).InitRewardComponents();
		}

		private void InitRewardComponents()
		{
			_rewardComponents = new List<CultivationScheduleReward>
			{
				((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_1,
				((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_2,
				((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_3
			};
			((CultivationScheduleItem)(this)).SetRewardComponentActive((((byte)(0))) != 0);
		}

		private void SetRewardComponentActive(bool active)
		{
			int num2 = default;
						goto __obf_state_731_default;
			__obf_state_731_0:
				if (num2 < _rewardComponents.Count)
				{
					goto __obf_state_731_2;
				}
				return;
			__obf_state_731_2:
				((CultivationScheduleItem)(this)).SetRewardComponentActive((num2), ((active ? ((byte)1) : ((byte)0))) != 0);
				num2 += 1;
				goto IL_001a;
			__obf_state_731_default:
				{
					num2 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_731_0;


		}

		private void SetRewardComponentActive(int index, bool active)
		{
						goto __obf_state_732_default;
			__obf_state_732_default:
				if (index < 0)
				{
					return;
				}
				goto __obf_state_732_1;
			__obf_state_732_1:
				if (index < _rewardComponents.Count)
				{
					goto __obf_state_732_0;
				}
				return;
			__obf_state_732_0:
				((UIBase)(_rewardComponents[index])).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private void UpdateLive(int liveID)
		{
			int num = 1;
			CultivationLiveData cultivationLiveData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationLiveData = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetSchedule<CultivationLiveData>((liveID));
					num = ((cultivationLiveData == null) ? 0 : 2);
					break;
				case 0:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 2:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CultivationScheduleItem)(this)).UpdateScheduleName((string)(cultivationLiveData.Name));
					((CultivationScheduleItem)(this)).UpdateLiveRewards((liveID));
					return;
				}
			}
		}

		private void UpdateScheduleName(string name)
		{
			((TMP_Text)(((CultivationScheduleItemBase)(this)).u_ComText_NameTextMeshProUGUI)).text = (string)(name);
		}

		private void UpdateLiveRewards(int liveID)
		{
			int num2 = default;
			List<(CultivationScheduleRewardData, bool)> list = default;
						goto __obf_state_733_default;
			__obf_state_733_3:
				((CultivationScheduleItem)(this)).SetRewardComponentActive((num2), (((byte)(1))) != 0);
				((CultivationScheduleReward)(_rewardComponents[num2])).Update((CultivationScheduleRewardData)(list[num2].Item1), ((list[num2].Item2 ? ((byte)1) : ((byte)0))) != 0);
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00b6;
			__obf_state_733_2:
				if (num2 < _rewardComponents.Count)
				{
					goto __obf_state_733_3;
				}
				return;
			__obf_state_733_0:
				if (num2 < list.Count)
				{
					goto __obf_state_733_2;
				}
				return;
			__obf_state_733_default:
				{
					((CultivationScheduleItem)(this)).SetRewardComponentActive((((byte)(0))) != 0);
					list = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetVisibleLiveRewardsForSchedule((liveID));
					num2 = 0;
					goto IL_00b6;
				}
			IL_00b6:
				goto __obf_state_733_0;


		}

		private void UpdateTraining(int trainingID)
		{
			int num = 1;
			CultivationTrainingData cultivationTrainingData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				default:
					cultivationTrainingData = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetSchedule<CultivationTrainingData>((trainingID));
					num = ((cultivationTrainingData == null) ? 0 : 2);
					break;
				case 2:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CultivationScheduleItem)(this)).UpdateScheduleName((string)(CultivationViewUtil.GetTrainingName((cfg.Cultivation.ETrainingType)(((CultivationTrainingData)(cultivationTrainingData)).ScheduleSubType))));
					((CultivationScheduleItem)(this)).UpdateTrainingRewards((List<CultivationScheduleRewardData>)(((CultivationTrainingData)(cultivationTrainingData)).RewardList));
					return;
				}
			}
		}

		private void UpdateTrainingRewards(List<CultivationScheduleRewardData> rewards)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 < _rewardComponents.Count)
					{
						num = 4;
						continue;
					}
					return;
				default:
					((CultivationScheduleItem)(this)).SetRewardComponentActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (rewards != null)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					if (num2 < rewards.Count)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					((CultivationScheduleItem)(this)).SetRewardComponentActive((num2), (((byte)(1))) != 0);
					((CultivationScheduleReward)(_rewardComponents[num2])).Update((CultivationScheduleRewardData)(rewards[num2]), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 += 1;
					break;
				case 3:
					num2 = 0;
					break;
				}
				num = 0;
			}
		}

		public void UpdateSchedule(IScheduleDetailData data)
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				default:
					if (((IScheduleDetailData)(data)).ScheduleType != (cfg.Cultivation.ECharacterScheduleType)2)
					{
						num = 5;
						break;
					}
					goto IL_01dd;
				case 0:
					((CultivationScheduleItem)(this)).UpdateLive((((IScheduleDetailData)(data)).ScheduleID));
					return;
				case 7:
					((CultivationScheduleItem)(this)).UpdateScheduleName((string)(CultivationViewUtil.GetDateName((cfg.Cultivation.EDateType)(((IScheduleDetailData)(data)).ScheduleSubType))));
					goto IL_00a0;
				case 6:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleItemBase)(this)).u_ComContainer_PressureRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CultivationScheduleItem)(this)).SetRewardComponentActive((((byte)(0))) != 0);
					num = ((((IScheduleDetailData)(data)).ScheduleType == (cfg.Cultivation.ECharacterScheduleType)16) ? 7 : 3);
					break;
				case 2:
					((CultivationScheduleItem)(this)).UpdateTraining((((IScheduleDetailData)(data)).ScheduleID));
					return;
				case 5:
					if (((IScheduleDetailData)(data)).ScheduleType == (cfg.Cultivation.ECharacterScheduleType)(4))
					{
						goto IL_01dd;
					}
					num = 6;
					break;
				case 4:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleItemBase)(this)).u_ComContainer_PressureRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((((IScheduleDetailData)(data)).ScheduleType == (cfg.Cultivation.ECharacterScheduleType)2) ? 0 : 2);
					break;
				case 3:
					((CultivationScheduleItem)(this)).UpdateScheduleName((string)(CultivationViewUtil.GetRestName((cfg.Cultivation.ERestType)(((IScheduleDetailData)(data)).ScheduleSubType))));
					goto IL_00a0;
				case 1:
					{
						((CultivationScheduleItem)(this)).UpdatePressure((IScheduleDetailData)(data));
						return;
					}
					IL_00a0:
					num = 1;
					break;
					IL_01dd:
					num = 4;
					break;
				}
			}
		}

		private void UpdatePressure(IScheduleDetailData dateData)
		{
			CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
			CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetEditingCharacter();
			int num = ((CultivationSnapshotComponent)(((CultivationComponent)(cultivationComponent)).SnapshotComp())).GetPressureBonus((IScheduleDetailData)(dateData), (CultivationCharacterData)(cultivationCharacterData));
			((TMP_Text)(((CultivationScheduleItemBase)(this)).u_ComText_ValueTextMeshProUGUI)).text = (string)(num.ToString());
		}
	}
}
