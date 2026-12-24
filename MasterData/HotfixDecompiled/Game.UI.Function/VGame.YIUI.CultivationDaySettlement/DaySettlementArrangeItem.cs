namespace VGame.YIUI.CultivationDaySettlement
{
	public sealed class DaySettlementArrangeItem : DaySettlementArrangeItemBase
	{
		private DaySettlementArrangeItemData data;

		public void UpdateData(DaySettlementArrangeItemData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					((DaySettlementArrangeItem)(this)).RefreshTraining();
					return;
				case 0:
					((DaySettlementArrangeItem)(this)).RefreshRest();
					return;
				case 6:
					((DaySettlementArrangeItem)(this)).RefreshStatus();
					return;
				case 2:
					((DaySettlementArrangeItem)(this)).RefreshDate();
					return;
				case 1:
					((DaySettlementArrangeItem)(this)).RefreshLive();
					return;
				case 5:
					((DaySettlementArrangeItem)(this)).RefreshSkill();
					return;
				}
				this.data = data;
				((DaySettlementArrangeItem)(this)).RefreshNodeActive((EDaySettlementArrange)((int)data.type));
				switch (data.type)
				{
				case EDaySettlementArrange.Rest:
					num = 0;
					break;
				case EDaySettlementArrange.Live:
					num = 1;
					break;
				case EDaySettlementArrange.Skill:
					num = 5;
					break;
				case EDaySettlementArrange.Status:
					num = 6;
					break;
				default:
					return;
				case EDaySettlementArrange.Date:
					num = 2;
					break;
				case EDaySettlementArrange.Training:
					num = 4;
					break;
				}
			}
		}

		private unsafe void RefreshNodeActive(EDaySettlementArrange type)
		{
			int num = 0;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((DaySettlementArrangeItemBase)(this)).u_ComLiveRectTransform)).gameObject)).SetActive((((type == (EDaySettlementArrange)(0)) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((DaySettlementArrangeItemBase)(this)).u_ComTrainingRectTransform)).gameObject)).SetActive((((type == (EDaySettlementArrange)(1)) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((DaySettlementArrangeItemBase)(this)).u_ComRestRectTransform)).gameObject)).SetActive((((type == (EDaySettlementArrange)2) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((DaySettlementArrangeItemBase)(this)).u_ComDateRectTransform)).gameObject)).SetActive((((type == (EDaySettlementArrange)3) ? ((byte)1) : ((byte)0))) != 0);
					((UIBase)(((DaySettlementArrangeItemBase)(this)).u_UIDaySettlementStatusItem)).SetActive((((type == (EDaySettlementArrange)ExprUtility.Add((2018297415), (-2018297411))) ? ((byte)1) : ((byte)0))) != 0);
					((UIBase)(((DaySettlementArrangeItemBase)(this)).u_UIDaySettlementSkillItem)).SetActive((((type == (EDaySettlementArrange)5) ? ((byte)1) : ((byte)0))) != 0);
					rectTransform = ((DaySettlementArrangeItem)(this)).GetNodeRect((EDaySettlementArrange)((int)type));
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
				{
					RectTransform ownerRectTransform = OwnerRectTransform;
					int num2 = 1;
					Rect rect = ((RectTransform)(rectTransform)).rect;
					((RectTransform)(ownerRectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(num2), (((Rect*)((nint)(&rect)))->height));
					return;
				}
				}
				num = 1;
			}
		}

		public unsafe float GetNodeHeight(EDaySettlementArrange type)
		{
			int num = 0;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					rectTransform = ((DaySettlementArrangeItem)(this)).GetNodeRect((EDaySettlementArrange)((int)type));
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return 1913848805;
					}
					break;
				case 1:
				{
					Rect rect = ((RectTransform)(rectTransform)).rect;
					return ((Rect*)((nint)(&rect)))->height;
				}
				}
				num = 1;
			}
		}

		private RectTransform GetNodeRect(EDaySettlementArrange type)
		{
			switch (type switch
			{
				EDaySettlementArrange.Skill => 0, 
				EDaySettlementArrange.Rest => 4, 
				EDaySettlementArrange.Status => 2, 
				EDaySettlementArrange.Date => 5, 
				EDaySettlementArrange.Training => 6, 
				EDaySettlementArrange.Live => 3, 
				_ => 1, 
			})
			{
			case 5:
				return ((DaySettlementArrangeItemBase)(this)).u_ComDateRectTransform;
			case 2:
				return ((DaySettlementArrangeItemBase)(this)).u_UIDaySettlementStatusItem.OwnerRectTransform;
			case 0:
				return ((DaySettlementArrangeItemBase)(this)).u_UIDaySettlementSkillItem.OwnerRectTransform;
			case 4:
				return ((DaySettlementArrangeItemBase)(this)).u_ComRestRectTransform;
			case 6:
				return ((DaySettlementArrangeItemBase)(this)).u_ComTrainingRectTransform;
			default:
				return ((DaySettlementArrangeItemBase)(this)).u_ComLiveRectTransform;
			case 1:
				Log.Error((string)(ZString.Format((string)("[CultivationDaySettlement][ArrangeItem] 未支持的条目类型 {0}"), (EDaySettlementArrange)((int)type))));
				return null;
			}
		}

		private void RefreshLive()
		{
			int num = 1;
			CultivationLiveData cultivationLiveData = default;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((DaySettlementArrangeItemBase)(this)).u_ComLiveGreatSuccessRectTransform)).gameObject)).SetActive(((data.greatSuccess ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((DaySettlementArrangeItemBase)(this)).u_ComLiveNormalSuccessRectTransform)).gameObject)).SetActive(((((data.greatSuccess ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					cultivationLiveData = ((CultivationScheduleComponent)(((DaySettlementArrangeItem)(this)).GetScheduleComp())).GetSchedule<CultivationLiveData>((data.scheduleId));
					if (cultivationLiveData != null)
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(((DaySettlementArrangeItemBase)(this)).u_ComLiveNameTextMeshProUGUI)).text = (string)(cultivationLiveData.Name);
					return;
				}
				num = 0;
			}
		}

		private void RefreshTraining()
		{
			int num = 1;
			CultivationTrainingData cultivationTrainingData = default;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((DaySettlementArrangeItemBase)(this)).u_ComTrainingGreatSuccessRectTransform)).gameObject)).SetActive(((data.greatSuccess ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((DaySettlementArrangeItemBase)(this)).u_ComTrainingNormalSuccessRectTransform)).gameObject)).SetActive(((((data.greatSuccess ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					cultivationTrainingData = ((CultivationScheduleComponent)(((DaySettlementArrangeItem)(this)).GetScheduleComp())).GetSchedule<CultivationTrainingData>((data.scheduleId));
					if (cultivationTrainingData != null)
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(((DaySettlementArrangeItemBase)(this)).u_ComTrainingNameTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetTrainingName((cfg.Cultivation.ETrainingType)(((CultivationTrainingData)(cultivationTrainingData)).ScheduleSubType)));
					return;
				}
				num = 0;
			}
		}

		private void RefreshRest()
		{
			int num = 1;
			CultivationRestData cultivationRestData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationRestData = ((CultivationScheduleComponent)(((DaySettlementArrangeItem)(this)).GetScheduleComp())).GetSchedule<CultivationRestData>((data.scheduleId));
					if (cultivationRestData != null)
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(((DaySettlementArrangeItemBase)(this)).u_ComRestTextTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetRestName((cfg.Cultivation.ERestType)(((CultivationRestData)(cultivationRestData)).ScheduleSubType)));
					return;
				}
				num = 0;
			}
		}

		private void RefreshDate()
		{
			int num = 1;
			CultivationDateData cultivationDateData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(((DaySettlementArrangeItemBase)(this)).u_ComDateTextTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetDateName((cfg.Cultivation.EDateType)(((CultivationDateData)(cultivationDateData)).ScheduleSubType)));
					return;
				}
				cultivationDateData = ((CultivationScheduleComponent)(((DaySettlementArrangeItem)(this)).GetScheduleComp())).GetSchedule<CultivationDateData>((data.scheduleId));
				if (cultivationDateData != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void RefreshStatus()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((DaySettlementStatusItem)(((DaySettlementArrangeItemBase)(this)).u_UIDaySettlementStatusItem)).UpdateData((CultivationCharacterStatusData)(data.statusData));
					return;
				}
				if (data.statusData != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void RefreshSkill()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (data.skillData != null)
					{
						break;
					}
					return;
				case 1:
					((DaySettlementSkillItem)(((DaySettlementArrangeItemBase)(this)).u_UIDaySettlementSkillItem)).UpdateData((CNumericSkill)(data.skillData), (data.willpower));
					return;
				}
				num = 1;
			}
		}

		private CultivationScheduleComponent GetScheduleComp()
		{
			return ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
		}
	}
}
