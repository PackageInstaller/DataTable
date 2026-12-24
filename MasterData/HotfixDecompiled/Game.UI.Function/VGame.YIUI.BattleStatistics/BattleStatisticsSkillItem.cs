namespace VGame.YIUI.BattleStatistics
{
	public sealed class BattleStatisticsSkillItem : BattleStatisticsSkillItemBase
	{
		private CNumericSkill _skillCfg;

		private int _state;

		protected override void Initialize()
		{
			int num = 1;
			Button button = default;
			while (true)
			{
				switch (num)
				{
				default:
					button = ((UnityEngine.Component)(((BattleStatisticsSkillItemBase)(this)).u_ComImageIconImage)).GetComponent<Button>();
					if ((UnityEngine.Object)(button) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((UnityEngine.Events.UnityEvent)(((Button)(button)).onClick)).AddListener((UnityAction)(new UnityAction(OnIconClicked)));
					return;
				}
				num = 0;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 0;
			Button button = default;
			while (true)
			{
				switch (num)
				{
				default:
					button = ((UnityEngine.Component)(((BattleStatisticsSkillItemBase)(this)).u_ComImageIconImage)).GetComponent<Button>();
					if ((UnityEngine.Object)(button) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((UnityEngine.Events.UnityEvent)(((Button)(button)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnIconClicked)));
					return;
				}
				num = 1;
			}
		}

		public void SetState(int state)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_state = state;
					((UIStateBinder)(((BattleStatisticsSkillItemBase)(this)).u_ComState)).ApplyState((state));
					if (state == 3)
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((BattleStatisticsSkillItemBase)(this)).u_ComPlus_IconRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void SetData(SkillCountInfo skillCountInfo)
		{
			int num = 0;
			CNumericSkill cNumericSkill = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					_skillCfg = cNumericSkill;
					((ETTask)(((Image)(((BattleStatisticsSkillItemBase)(this)).u_ComImageIconImage)).SetImageSpriteByIconStr((string)(((CNumericSkill)(cNumericSkill)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TMP_Text)(((BattleStatisticsSkillItemBase)(this)).u_ComTextNameTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(((CNumericSkill)(cNumericSkill)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((BattleStatisticsSkillItemBase)(this)).u_ComTextCountTextMeshProUGUI)).text = (string)(skillCountInfo.Count.ToString());
					((GameObject)(((UnityEngine.Component)(((BattleStatisticsSkillItemBase)(this)).u_ComPlus_IconRectTransform)).gameObject)).SetActive((((((CNumericSkill)(cNumericSkill)).PSkillLevel > ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
					return;
				default:
					Log.Info((string)(ZString.Format((string)("BattleStatisticsSkillItem  skillId:{0}       count:{1}"), (skillCountInfo.ID), (skillCountInfo.Count))));
					cNumericSkill = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((skillCountInfo.ID));
					num = ((cNumericSkill == null) ? 1 : 2);
					break;
				case 1:
					_skillCfg = null;
					((GameObject)(((UnityEngine.Component)(((BattleStatisticsSkillItemBase)(this)).u_ComPlus_IconRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		private void OnIconClicked()
		{
			int num = 3;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					if (_skillCfg == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					text2 = ((CNumericSkill)(_skillCfg)).Name;
					goto IL_0095;
				case 2:
					num = ((_state == (1)) ? 4 : 1);
					break;
				case 4:
					text2 = ZString.Format((string)("{0}（未触发）"), (string)(((CNumericSkill)(_skillCfg)).Name));
					goto IL_0095;
				case 0:
					{
						string text = (string)obj;
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_EXPTipsPanel, RectTransform, string, string>((RectTransform)(((Graphic)(((BattleStatisticsSkillItemBase)(this)).u_ComImageIconImage)).rectTransform), (string)(text), (string)(NumericSkillDescription.GetText((((CNumericSkill)(_skillCfg)).Id), (NumericSkillDescriptionKind)(2), (((byte)(0))) != 0)), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
						YIUIComponent instance = YIUIComponent.Instance;
						TraceRt.ViewEnter((243286386));
						YIUI_Popup_EXPTipsComponent yIUI_Popup_EXPTipsComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_Popup_EXPTipsComponent>();
						TraceRt.ViewExit();
						((BindableProperty<bool>)(yIUI_Popup_EXPTipsComponent.eventPenetration)).Value = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						return;
					}
					IL_0095:
					obj = text2;
					num = 0;
					break;
				}
			}
		}
	}
}
