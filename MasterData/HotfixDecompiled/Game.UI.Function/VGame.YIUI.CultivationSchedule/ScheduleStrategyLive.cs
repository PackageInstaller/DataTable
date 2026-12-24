namespace VGame.YIUI.CultivationSchedule
{
	public class ScheduleStrategyLive : ScheduleStrategyBase
	{
		private const int LiveRewardPreviewTextID = 300925;

		private const int NoLiveRequiredTextID = 300161;

		public ScheduleStrategyLive(Item_ScheduleTopOption owner, IScheduleDetailData data, Action<IScheduleDetailData, RectTransform> clickTopOptionCallback)
			: base(owner, data, clickTopOptionCallback)
		{
		}

		public override void Update()
		{
			((ScheduleStrategyLive)(this)).CheckLiveAssistCardTrigger();
			((TMP_Text)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetScheduleCategoryName((cfg.Cultivation.ECharacterScheduleType)((int)((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).ScheduleType)));
			((ScheduleStrategyLive)(this)).UpdateLiveLimitCount();
			((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).UpdateEntryEnable();
			((Tips_NotAchieved)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_UITips_NotAchieved)).SetData((string)(Lang.GetText((300161), (((byte)(0))) != 0)), (System.Action)(null));
			((TMP_Text)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComTxt_RewardPreview)).text = (string)(Lang.GetText((300925), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
		}

		public override void UpdateEntryState()
		{
			((ScheduleStrategyBase)(this)).UpdateEntryState();
			((ScheduleStrategyLive)(this)).UpdateLiveLimitCount();
			((ScheduleStrategyLive)(this)).UpdateLiveNoRequiredTip();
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
					int num3 = 0;
					TraceRt.ViewEnter((156094110));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					num = (((CultivationCharacterData)(cultivationCharacterData)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(2), out cultivationCharacterScheduleLockData) ? 1 : 2);
					break;
				default:
					cultivationCharacterData = ((ScheduleStrategyBase)(this)).GetEditingCharacter();
					if (cultivationCharacterData != null)
					{
						num = 3;
						break;
					}
					return;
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
					bool flag = ((CultivationCharacterData)(cultivationCharacterData)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(2), out cultivationCharacterScheduleLockData);
					bool flag2 = ((CultivationCharacterData)(cultivationCharacterData)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8));
					((GameObject)(((UnityEngine.Component)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComImg_DisableMaskRectTransform)).gameObject)).SetActive((((((flag ? 1 : 0) == 0) | flag2) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
			}
		}

		public override void OnAssistCardChange()
		{
			((ScheduleStrategyLive)(this)).CheckLiveAssistCardTrigger();
		}

		public void CheckLiveAssistCardTrigger()
		{
			int num = 0;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			while (true)
			{
				switch (num)
				{
				default:
					iPCharacterEnum = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetLiveGuestCharacterIP();
					num = ((iPCharacterEnum != cfg.ip_character.IPCharacterEnum.None) ? 1 : 2);
					break;
				case 1:
					((UIStateBinder)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComScheduleTypeStateBinder)).ApplyState((4));
					((ETTask)(((UIAnimationAdapter)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_ScheduleTopOption_Loop"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					((ETTask)(((Image)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComImg_LiveSupport)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
					return;
				case 2:
					((ScheduleStrategyBase)(this)).ApplyState();
					return;
				}
			}
		}

		private void UpdateLiveLimitCount()
		{
			CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
			((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComTxt_LivePersonCount)).transform)).parent)).gameObject)).SetActive((((((CultivationScheduleComponent)(cultivationScheduleComponent)).GetLiveCountLimit() < ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).MaxLiveCharacterCount) ? ((byte)1) : ((byte)0))) != 0);
			((TMP_Text)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComTxt_LivePersonCount)).text = (string)(((CultivationScheduleComponent)(cultivationScheduleComponent)).GetLiveCountLimit().ToString());
		}

		private void UpdateLiveNoRequiredTip()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).HasLiveCharacterNoRequired() ? 1 : 2);
					continue;
				case 1:
					((Tips_NotAchieved)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_UITips_NotAchieved)).PlayShow();
					return;
				case 2:
					((ETTask)(((Tips_NotAchieved)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_UITips_NotAchieved)).PlayHide())).Coroutine();
					return;
				}
				if (!((GameObject)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner.OwnerGameObject)).activeInHierarchy)
				{
					return;
				}
				num = 0;
			}
		}
	}
}
