namespace VGame.YIUI.CultivationNightHealing
{
	public class NightScheduleStrategyParty : NightScheduleStrategyBase
	{
		public NightScheduleStrategyParty(Item_NightScheduleTopOption owner, INightScheduleDetailData data, Action<INightScheduleDetailData, RectTransform> clickNightTopOptionCallback)
			: base(owner, data, clickNightTopOptionCallback)
		{
		}

		public override void UpdateEntryState()
		{
			int num = 1;
			string text = default;
			NightSchedulePartyData nightSchedulePartyData = default;
			while (true)
			{
				switch (num)
				{
				default:
					((NightScheduleStrategyBase)(this)).UpdateEntryState();
					text = ((TMP_Text)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComTxt_Desc)).text;
					nightSchedulePartyData = ((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Data as NightSchedulePartyData;
					if (nightSchedulePartyData != null)
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComTxt_Desc)).text = (string)(ZString.Format((string)(text), (((NightSchedulePartyData)(nightSchedulePartyData)).Pressure)));
					return;
				}
				num = 0;
			}
		}

		public override void OnClickAction()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_CultivationNightScheduleSelected evt_CultivationNightScheduleSelected2 = new Evt_CultivationNightScheduleSelected
					{
						ScheduleType = ExprUtility.Multiply((-1691519837), (0)),
						ScheduleID = 0
					};
					TraceRt.ViewEnter((ExprUtility.Add((-1528869040), (1936732199))));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CultivationNightScheduleSelected2));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					if (((CultivationScheduleComponent)(((NightScheduleStrategyBase)(this)).ScheduleComponent)).HasSelectedNightArrange())
					{
						num = 0;
						break;
					}
					goto IL_01ab;
				default:
					((NightScheduleStrategyBase)(this)).InvokeClickNightTopOption();
					num = (((CultivationScheduleComponent)(((NightScheduleStrategyBase)(this)).ScheduleComponent)).IsNightArrangeTargetSelected((ENightScheduleType)(3), (((INightScheduleDetailData)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Data)).ID)) ? 4 : 1);
					break;
				case 0:
				{
					string text = ZString.Format((string)(Lang.GetText((ExprUtility.Multiply((-324120849), (-208725164))), (((byte)(0))) != 0)), (string)(CultivationViewUtil.GetNightScheduleInfo((ENightScheduleType)((int)((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).ScheduleType)).Item1));
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((300271453));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					goto IL_01ab;
				}
				case 2:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_CultivationNightScheduleSelected evt_CultivationNightScheduleSelected = new Evt_CultivationNightScheduleSelected
						{
							ScheduleType = (int)((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).ScheduleType,
							ScheduleID = ((INightScheduleDetailData)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Data)).ID
						};
						TraceRt.ViewEnter((221581466));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CultivationNightScheduleSelected));
						TraceRt.ViewExit();
						return;
					}
					IL_01ab:
					num = 2;
					break;
				}
			}
		}
	}
}
