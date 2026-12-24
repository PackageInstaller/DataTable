namespace VGame.YIUI.RubbingAssist
{
	public sealed class Itme_RubbAssist : Itme_RubbAssistBase
	{
		private EEmpty _pendingEmptyState;

		public RubbingAssistCardData cardData { get; private set; }

		public int GuideEquipOrder { get; private set; }

		public void SetGuideEquipOrder(int order)
		{
			((Itme_RubbAssist)(this)).GuideEquipOrder = (order);
		}

		protected override void Initialize()
		{
			((Item_LayoutStar)(((Itme_RubbAssistBase)(this)).u_UIItem_LayoutStar)).PlayAnimOnShowHide = (((byte)(0))) != 0;
		}

		public void SetData(RubbingAssistCardData data)
		{
			CAssistConf cAssistConf = default;
						goto __obf_state_262_default;
			__obf_state_262_0:
				_pendingEmptyState = (EEmpty)AssistCardHelper.GetEmptyState((CAssistConf)(cAssistConf));
				VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(((Itme_RubbAssistBase)(this)).u_ComImg_CardImage), (string)(((CAssistConf)(cAssistConf)).CardArtwork), (string)("Itme_RubbAssist"), (((byte)(0))) != 0, (System.Action)(new System.Action(ApplyPendingEmptyState)));
				goto IL_0071;
			__obf_state_262_default:
				((Itme_RubbAssist)(this)).cardData = (RubbingAssistCardData)(data);
				cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((data.Id));
				if (cAssistConf != null)
				{
					goto __obf_state_262_0;
				}
				goto IL_0071;
			__obf_state_262_2:
				{
					((TMP_Text)(((Itme_RubbAssistBase)(this)).u_ComLevelTextMeshProUGUI)).text = (string)(((Itme_RubbAssist)(this)).cardData.Expend.ToString());
					((TMP_Text)(((Itme_RubbAssistBase)(this)).u_ComRubbNameTextMeshProUGUI)).text = (string)(((Itme_RubbAssist)(this)).cardData.CardName);
					((GameObject)(((UnityEngine.Component)(((Itme_RubbAssistBase)(this)).u_ComBg_2RectTransform)).gameObject)).SetActive((((((Itme_RubbAssist)(this)).cardData.EquipState == (EEquipState)ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
					((UIStateBinder)(((Itme_RubbAssistBase)(this)).u_ComCardRarity)).ApplyState((ExprUtility.Subtract(((int)data.Rarity), (1))));
					((Item_LayoutStar)(((Itme_RubbAssistBase)(this)).u_UIItem_LayoutStar)).SetStarCount((((Itme_RubbAssist)(this)).cardData.StarLevel));
					((UIStateBinder)(((Itme_RubbAssistBase)(this)).u_ComIsOn)).ApplyState((((((Itme_RubbAssist)(this)).cardData.EquipState == (EEquipState)(1)) ? ((byte)1) : ((byte)0))) != 0);
					((Itme_RubbAssist)(this)).SetNew(((((Itme_RubbAssist)(this)).cardData.IsNew ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0071:
				goto __obf_state_262_2;


		}

		public void SetNew(bool isNew)
		{
			int num = 2;
			Itme_RubbAssist itme_RubbAssist3 = default;
			Itme_RubbAssist itme_RubbAssist = default;
			int num2 = default;
			while (true)
			{
				Itme_RubbAssist itme_RubbAssist2;
				int num3;
				switch (num)
				{
				case 3:
					itme_RubbAssist2 = itme_RubbAssist3;
					num3 = 1;
					goto IL_005a;
				case 1:
					itme_RubbAssist2 = itme_RubbAssist3;
					num3 = 0;
					goto IL_005a;
				case 0:
					{
						((Itme_RubbAssistBase)(itme_RubbAssist)).ApplyStateIsNew((Itme_RubbAssistBase.EIsNew)(num2));
						return;
					}
					IL_005a:
					num2 = num3;
					itme_RubbAssist = itme_RubbAssist2;
					num = 0;
					continue;
				}
				if (!isNew)
				{
					itme_RubbAssist3 = this;
					num = 1;
				}
				else
				{
					itme_RubbAssist3 = this;
					num = 3;
				}
			}
		}

		public void SetSelect(bool isSelect)
		{
			((UIStateBinder)(((Itme_RubbAssistBase)(this)).u_ComSelect)).ApplyState(((isSelect ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ApplyPendingEmptyState()
		{
			((Itme_RubbAssistBase)(this)).ApplyStateEmpty((Itme_RubbAssistBase.EEmpty)((int)_pendingEmptyState));
		}

		public void SetOverLoad(int cardId)
		{
			int num = 5;
			UIStateBinder uIStateBinder3 = default;
			int num6 = default;
			int num4 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num5;
				int num3;
				switch (num)
				{
				case 4:
					uIStateBinder2 = uIStateBinder3;
					num5 = 2;
					goto IL_00d3;
				case 3:
					num3 = 0;
					goto IL_00af;
				case 6:
				{
					num6 = num4;
					UIStateBinder uIStateBinder4 = ((Itme_RubbAssistBase)(this)).u_ComIsOn;
					if (((Itme_RubbAssist)(this)).cardData.Id != cardId)
					{
						uIStateBinder3 = uIStateBinder4;
						num = 2;
					}
					else
					{
						uIStateBinder3 = uIStateBinder4;
						num = 4;
					}
					break;
				}
				case 2:
					uIStateBinder2 = uIStateBinder3;
					num5 = num6;
					goto IL_00d3;
				case 1:
					num3 = 1;
					goto IL_00af;
				default:
					num = ((((Itme_RubbAssist)(this)).cardData.EquipState == (EEquipState)(1)) ? 1 : 3);
					break;
				case 0:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_00af:
					num4 = num3;
					num = 6;
					break;
					IL_00d3:
					num2 = num5;
					uIStateBinder = uIStateBinder2;
					num = 0;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int result = default;
						goto __obf_state_263_default;
			__obf_state_263_2:
				if (result != ((Itme_RubbAssist)(this)).GuideEquipOrder)
				{
					return;
				}
				goto __obf_state_263_3;
			__obf_state_263_1:
				if (evt.Type == (EGuideSpecialTargetType)7)
				{
					goto __obf_state_263_4;
				}
				return;
			__obf_state_263_4:
				if (!int.TryParse(evt.Param, out result))
				{
					return;
				}
				goto __obf_state_263_0;
			__obf_state_263_0:
				if (result <= 0)
				{
					return;
				}
				goto __obf_state_263_2;
			__obf_state_263_default:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_263_1;
			__obf_state_263_3:
				evt.Result = OwnerRectTransform;
				return;


		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventSelectAction()
		{
		}
	}
}
