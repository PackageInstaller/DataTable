namespace VGame.YIUI.CultivationSchedule
{
	public class ScheduleStrategyTraining : ScheduleStrategyBase
	{
		public ScheduleStrategyTraining(Item_ScheduleTopOption owner, IScheduleDetailData data, Action<IScheduleDetailData, RectTransform> clickTopOptionCallback)
			: base(owner, data, clickTopOptionCallback)
		{
		}

		public override void Update()
		{
			((ScheduleStrategyBase)(this)).ApplyState();
			((TMP_Text)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetScheduleCategoryName((cfg.Cultivation.ECharacterScheduleType)((int)((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).ScheduleType)));
			((TMP_Text)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComTxt_RewardPreview)).text = (string)(Lang.GetText((300924), (((byte)(0))) != 0));
			((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).UpdateEntryEnable();
		}

		public unsafe override void OnClickAction()
		{
			int num = 0;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					string text = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData), (CultivationCharacterData)(cultivationCharacterData), (0));
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((80563593));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					num = ((!((CultivationCharacterData)(cultivationCharacterData)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(4), out cultivationCharacterScheduleLockData)) ? 2 : 1);
					break;
				default:
					cultivationCharacterData = ((ScheduleStrategyBase)(this)).GetEditingCharacter();
					if (cultivationCharacterData == null)
					{
						return;
					}
					num = 3;
					break;
				case 1:
					((ScheduleStrategyBase)(this)).InvokeClickTopOption();
					return;
				}
			}
		}

		public unsafe override void UpdateEntryEnable()
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationCharacterData = ((ScheduleStrategyBase)(this)).GetEditingCharacter();
					num = ((cultivationCharacterData != null) ? 1 : 0);
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner.OwnerRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 1:
				{
					bool flag = ((CultivationCharacterData)(cultivationCharacterData)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(4), out cultivationCharacterScheduleLockData);
					bool flag2 = ((CultivationCharacterData)(cultivationCharacterData)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8));
					((GameObject)(((UnityEngine.Component)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComImg_DisableMaskRectTransform)).gameObject)).SetActive((((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) | flag2) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
			}
		}
	}
}
