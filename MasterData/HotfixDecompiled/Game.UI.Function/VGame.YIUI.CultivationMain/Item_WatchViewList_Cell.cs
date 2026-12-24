namespace VGame.YIUI.CultivationMain
{
	public sealed class Item_WatchViewList_Cell : Item_WatchViewList_CellBase
	{
		private Item_WatchViewList_CellData m_CellData;

		private const int InquiryTextNameID = 300539;

		private const int InquiryTimeLimitTextID = 300538;

		private Action<EItem_WatchViewList_CellType, cfg.ip_character.IPCharacterEnum> m_OnSelectCallback;

		private CultivationScriptComponent _scriptComp;

		protected override void Initialize()
		{
			((Item_WatchViewList_CellBase)(this)).u_ComNode_SelectWatchUIButton.btnAudioId = 30022;
		}

		public void SetData(Item_WatchViewList_CellData cellData)
		{
			int num = ((cellData != null) ? 0 : 5);
						goto __obf_state_794_1;
			__obf_state_794_4:
				if (cellData.CharacterData != null)
				{
					goto __obf_state_794_2;
				}
				goto IL_0182;
			__obf_state_794_3:
				if (cellData.CellType == (EItem_WatchViewList_CellType)2)
				{
					goto __obf_state_794_1;
				}
				return;
			__obf_state_794_default:
				((UIBase)(this)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_794_0:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					_scriptComp = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					m_CellData = cellData;
					((UIBase)(this)).SetActive(((((uint)m_CellData.CellType > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComNomalRectTransform)).gameObject)).SetActive((((m_CellData.CellType == (EItem_WatchViewList_CellType)(1)) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComSingleInquiryRectTransform)).gameObject)).SetActive((((m_CellData.CellType == (EItem_WatchViewList_CellType)2) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComMercenaryRectTransform)).gameObject)).SetActive((((m_CellData.CellType == (EItem_WatchViewList_CellType)3) ? ((byte)1) : ((byte)0))) != 0);
					if (cellData.CellType == (EItem_WatchViewList_CellType)(1))
					{
						goto __obf_state_794_4;
					}
					goto IL_0182;
				}
			__obf_state_794_2:
				((Item_WatchViewList_Cell)(this)).SetCharacterData((CultivationCharacterData)(m_CellData.CharacterData));
				return;
			__obf_state_794_1:
				{
					((Item_WatchViewList_Cell)(this)).SetInquiryData();
					return;
				}
			IL_0182:
				goto __obf_state_794_3;


		}

		public void UpdateSelect(EItem_WatchViewList_CellType cellType, cfg.ip_character.IPCharacterEnum IP)
		{
			int num = 4;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
					((Item_WatchViewList_Cell)(this)).SetGreyEnable((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComSelectRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 5:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021b;
				case 1:
					flag = (byte)num2 != 0;
					((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComBanRectTransform)).gameObject)).SetActive(((((((CultivationCharacterData)(m_CellData.CharacterData)).CanFollowSchedule(((((CultivationScriptComponent)(_scriptComp)).IsAllCharacterBanFollowSchedule() ? ((byte)1) : ((byte)0))) != 0) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComSelectRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_014a;
				case 3:
					num3 = ((m_CellData.CharacterData.IP == IP) ? 1 : 0);
					goto IL_021b;
				case 2:
					flag = cellType == m_CellData.CellType;
					((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComSelectRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComBanRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_014a;
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((m_CellData.CellType == (EItem_WatchViewList_CellType)(1)) ? 7 : 2);
					break;
				case 7:
					num = ((m_CellData.CharacterData != null) ? 3 : 5);
					break;
				case 0:
					{
						((Item_WatchViewList_Cell)(this)).SetGreyEnable(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_014a:
					num = ((cellType == EItem_WatchViewList_CellType.None) ? 6 : 0);
					break;
					IL_021b:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		private void SetGreyEnable(bool enable)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComBanRectTransform)).gameObject)).activeSelf & enable)
					{
						return;
					}
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComGreyRectTransform)).gameObject)).SetActive(((enable ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void SetOnSelectCallback(Action<EItem_WatchViewList_CellType, cfg.ip_character.IPCharacterEnum> callback)
		{
			m_OnSelectCallback = callback;
		}

		private void SetCharacterData(CultivationCharacterData characterData)
		{
			((TMP_Text)(((Item_WatchViewList_CellBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(characterData.Name);
			((ETTask)(((Image)(((Item_WatchViewList_CellBase)(this)).u_ComIconImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)characterData.IP), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(1)))).Coroutine();
			((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComBanRectTransform)).gameObject)).SetActive(((((((CultivationCharacterData)(characterData)).CanFollowSchedule(((((CultivationScriptComponent)(_scriptComp)).IsAllCharacterBanFollowSchedule() ? ((byte)1) : ((byte)0))) != 0) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComDateLogo_3RectTransform)).gameObject)).SetActive(((((CultivationCharacterData)(characterData)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(16)) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void SetInquiryData()
		{
			((GameObject)(((UnityEngine.Component)(((Item_WatchViewList_CellBase)(this)).u_ComTxt_InquiryTimeLimitTextMeshProUGUI)).gameObject)).SetActive((((((m_CellData.Days == -1) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((TMP_Text)(((Item_WatchViewList_CellBase)(this)).u_ComTxt_InquiryNameTextMeshProUGUI)).text = (string)(Lang.GetText((300539), (((byte)(0))) != 0));
			((TMP_Text)(((Item_WatchViewList_CellBase)(this)).u_ComTxt_InquiryTimeLimitTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((300538), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (m_CellData.Days)));
		}

		private void SetMercenaryData()
		{
			((TMP_Text)(((Item_WatchViewList_CellBase)(this)).u_ComTxt_MercenaryTextMeshProUGUI)).text = (string)(m_CellData.MercenaryName);
		}

		protected override void OnEventOnClickAction()
		{
			int num = 10;
			cfg.ip_character.IPCharacterEnum arg = default;
			int num5 = default;
			Action<EItem_WatchViewList_CellType, cfg.ip_character.IPCharacterEnum> action = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num2 = (int)m_CellData.CharacterData.IP;
					goto IL_028b;
				case 5:
					if (m_CellData.CharacterData != null)
					{
						num = 4;
						break;
					}
					goto IL_0074;
				case 12:
				{
					arg = (cfg.ip_character.IPCharacterEnum)num5;
					Action<EItem_WatchViewList_CellType, cfg.ip_character.IPCharacterEnum> onSelectCallback = m_OnSelectCallback;
					if (onSelectCallback == null)
					{
						action = onSelectCallback;
						num = 8;
					}
					else
					{
						action = onSelectCallback;
						num = 3;
					}
					break;
				}
				case 2:
					if (m_CellData != null)
					{
						num = 7;
						break;
					}
					return;
				case 11:
					num2 = 0;
					goto IL_028b;
				case 13:
					if (m_CellData.CellType == (EItem_WatchViewList_CellType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					return;
				case 9:
					num = ((m_CellData.CharacterData == null) ? 11 : 0);
					break;
				case 14:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "GuideCompleteKey_SelectWatchCharacter"
					}));
					return;
				case 7:
					num = ((m_CellData.CellType == (EItem_WatchViewList_CellType)2) ? 6 : 13);
					break;
				case 6:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "CultivationInquiryWatchTarget"
					}));
					return;
				case 1:
				{
					string text = Lang.GetText((311000), (((byte)(0))) != 0);
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					int num4 = 0;
					TraceRt.ViewEnter((71273877));
					UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					action(m_CellData.CellType, arg);
					goto case 8;
				default:
					if (m_CellData != null)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					if (!((CultivationCharacterData)(m_CellData.CharacterData)).CanFollowSchedule(((((CultivationScriptComponent)(_scriptComp)).IsAllCharacterBanFollowSchedule() ? ((byte)1) : ((byte)0))) != 0))
					{
						num = 1;
						break;
					}
					goto IL_0074;
				case 8:
					{
						num = 2;
						break;
					}
					IL_028b:
					num5 = num2;
					num = 12;
					break;
					IL_0074:
					num = 9;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
						goto __obf_state_795_default;
			__obf_state_795_default:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_795_0;
			__obf_state_795_1:
				if (m_CellData == null)
				{
					return;
				}
				goto __obf_state_795_2;
			__obf_state_795_2:
				if (m_CellData.CellType != (EItem_WatchViewList_CellType)2)
				{
					return;
				}
				goto __obf_state_795_3;
			__obf_state_795_0:
				if (evt.Type != (EGuideSpecialTargetType)(2006))
				{
					return;
				}
				goto __obf_state_795_1;
			__obf_state_795_3:
				evt.Result = OwnerRectTransform;
				return;


		}
	}
}
