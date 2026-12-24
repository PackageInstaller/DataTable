namespace VGame.YIUI.CultivationSchedule
{
	public class ScheduleStrategyDate : ScheduleStrategyBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public CultivationCharacterData character;

			internal bool <OnClickAction>b__0(CultivationCharacterData x)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(16));
					case 0:
						return (byte)(0) != 0;
					}
					num = ((x.IP != character.IP) ? 1 : 0);
				}
			}
		}

		public ScheduleStrategyDate(Item_ScheduleTopOption owner, IScheduleDetailData data, Action<IScheduleDetailData, RectTransform> clickTopOptionCallback)
			: base(owner, data, clickTopOptionCallback)
		{
		}

		public override void Update()
		{
			((ScheduleStrategyBase)(this)).ApplyState();
			((TMP_Text)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetScheduleCategoryName((cfg.Cultivation.ECharacterScheduleType)((int)((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).ScheduleType)));
			((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).UpdatePressure();
			((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).UpdateEntryEnable();
		}

		public unsafe override void OnClickAction()
		{
			int num = 10;
			<>c__DisplayClass2_0 obj = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData2 = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((!((CultivationCharacterData)(obj.character)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleType), (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleSubType), out cultivationCharacterScheduleLockData2)) ? 6 : 4);
					break;
				case 6:
				{
					string text3 = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData2), (CultivationCharacterData)(obj.character), (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleID));
					int num7 = 0;
					int num8 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((392083847));
					UIHelper.ShowTips((string)(text3), (TipsMode)(num7), (num8));
					TraceRt.ViewExit();
					return;
				}
				case 9:
				{
					string text2 = Lang.GetText((300675), (((byte)(0))) != 0);
					int num5 = 0;
					int num6 = 0;
					TraceRt.ViewEnter((274500195));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num5), (num6));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					if (!((CultivationCharacterData)(obj.character)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleType), (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleSubType), out cultivationCharacterScheduleLockData))
					{
						num = 7;
						break;
					}
					goto IL_0310;
				case 8:
					if (((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data != null)
					{
						num = 5;
						break;
					}
					goto IL_0055;
				case 4:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_CultivationSelectDate evt_CultivationSelectDate2 = new Evt_CultivationSelectDate
					{
						CharacterIP = obj.character.IP,
						DateID = 0
					};
					TraceRt.ViewEnter((ExprUtility.Xor((-464875324), (-271803089))));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CultivationSelectDate2));
					TraceRt.ViewExit();
					return;
				}
				default:
					obj = new <>c__DisplayClass2_0();
					cultivationScriptComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
					obj.character = ((CultivationScriptComponent)(cultivationScriptComponent)).GetEditingCharacter();
					if (obj.character != null)
					{
						num = 1;
						break;
					}
					return;
				case 7:
				{
					string text = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData), (CultivationCharacterData)(obj.character), (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleID));
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					int num4 = 0;
					TraceRt.ViewEnter((341398723));
					UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					num = ((((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByCondition((Func<CultivationCharacterData, bool>)(new Func<CultivationCharacterData, bool>(obj.<OnClickAction>b__0))) != null) ? 9 : 0);
					break;
				case 5:
					if (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleID == num2)
					{
						num = 11;
						break;
					}
					goto IL_0055;
				case 0:
					((ScheduleStrategyBase)(this)).InvokeClickTopOption();
					num2 = ((CultivationCharacterData)(obj.character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(16));
					if (((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data != null)
					{
						num = 2;
						break;
					}
					goto IL_0310;
				case 3:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_CultivationSelectDate evt_CultivationSelectDate = new Evt_CultivationSelectDate
						{
							CharacterIP = obj.character.IP,
							DateID = ((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleID
						};
						TraceRt.ViewEnter((102424851));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CultivationSelectDate));
						TraceRt.ViewExit();
						return;
					}
					IL_0055:
					num = 3;
					break;
					IL_0310:
					num = 8;
					break;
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
				case 0:
					((GameObject)(((UnityEngine.Component)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner.OwnerRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				default:
					cultivationCharacterData = ((ScheduleStrategyBase)(this)).GetEditingCharacter();
					num = ((cultivationCharacterData == null) ? 0 : 1);
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComImg_DisableMaskRectTransform)).gameObject)).SetActive(((((((CultivationCharacterData)(cultivationCharacterData)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(16), out cultivationCharacterScheduleLockData) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}
	}
}
