namespace VGame.YIUI.AssistCard
{
	public sealed class Item_AssistCardSelect : Item_AssistCardSelectBase
	{
		private class SkillData
		{
			public int effectId;

			public int effectLv;

			public bool isLocked;
		}

		private readonly List<SkillData> _skillDatas = new List<SkillData>();

		private readonly List<CommonEffectHelper.CardEffectEntry> _effectBuffer = new List<CommonEffectHelper.CardEffectEntry>();

		private PooledUIElementCollection<Item_AssCardSkill> _skillItems;

		private Item_AssistCardData _item_AssistCardData;

		private Action<Item_AssistCardData> _onDetailCallback;

		private Action<Item_AssistCardData> _onCardClickCallback;

		private bool _useSelectState = (byte)(1) != 0;

		public int GuideIndex { get; private set; }

		public void SetGuideIndex(int index)
		{
			((Item_AssistCardSelect)(this)).GuideIndex = (index);
		}

		protected override void Initialize()
		{
			_skillItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_AssCardSkill>((UIBase)(this));
			((Item_AssistCard_Big)(((Item_AssistCardSelectBase)(this)).u_UIItem_AssistCard_Big)).PlayStarAnimOnShowHide = (((byte)(0))) != 0;
		}

		protected override void Start()
		{
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int result = default;
						goto __obf_state_1084_default;
			__obf_state_1084_default:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1084_1;
			__obf_state_1084_0:
				if (result <= 0)
				{
					return;
				}
				goto __obf_state_1084_3;
			__obf_state_1084_1:
				if (evt.Type != (EGuideSpecialTargetType)8)
				{
					return;
				}
				goto __obf_state_1084_4;
			__obf_state_1084_4:
				if (!int.TryParse(evt.Param, out result))
				{
					return;
				}
				goto __obf_state_1084_0;
			__obf_state_1084_3:
				if (result == ((Item_AssistCardSelect)(this)).GuideIndex)
				{
					goto __obf_state_1084_2;
				}
				return;
			__obf_state_1084_2:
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
			_onDetailCallback = null;
			_onCardClickCallback = null;
		}

		protected override void OnEventBtnDetailAction()
		{
			int num = 0;
			Action<Item_AssistCardData> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_item_AssistCardData == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					return;
				case 1:
				{
					Action<Item_AssistCardData> onDetailCallback = _onDetailCallback;
					if (onDetailCallback == null)
					{
						action = onDetailCallback;
						num = 2;
					}
					else
					{
						action = onDetailCallback;
						num = 3;
					}
					break;
				}
				case 3:
					action(_item_AssistCardData);
					return;
				}
			}
		}

		protected override void OnEventSelectAction()
		{
			int num = 1;
			Action<Item_AssistCardData> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Action<Item_AssistCardData> onCardClickCallback = _onCardClickCallback;
					if (onCardClickCallback == null)
					{
						action = onCardClickCallback;
						num = 3;
					}
					else
					{
						action = onCardClickCallback;
						num = 0;
					}
					break;
				}
				case 3:
					return;
				default:
					if (_item_AssistCardData != null)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					action(_item_AssistCardData);
					return;
				}
			}
		}

		public void SetCardClickAction(Action<Item_AssistCardData> action)
		{
			_onCardClickCallback = action;
		}

		public void UpdateData(Item_AssistCardData item_AssistCardData)
		{
			int num = 5;
			Item_AssistCard_Big item_AssistCard_Big2 = default;
			CAssistConf cAssistConf = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 2;
					break;
				case 4:
					((Item_AssistCard_Big)(item_AssistCard_Big2)).UpdateData((Item_AssistCardData)(item_AssistCardData));
					goto case 1;
				default:
					_item_AssistCardData = item_AssistCardData;
					if (item_AssistCardData != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((item_AssistCardData.id));
					if (cAssistConf != null)
					{
						num = 3;
						break;
					}
					return;
				case 3:
				{
					Item_AssistCard_Big item_AssistCard_Big = ((Item_AssistCardSelectBase)(this)).u_UIItem_AssistCard_Big;
					if (item_AssistCard_Big == null)
					{
						item_AssistCard_Big2 = item_AssistCard_Big;
						num = 1;
					}
					else
					{
						item_AssistCard_Big2 = item_AssistCard_Big;
						num = 4;
					}
					break;
				}
				case 2:
					((Item_AssistCardSelect)(this)).ApplyCardStatus((Item_AssistCardData)(item_AssistCardData));
					((Item_AssistCardSelect)(this)).RefreshCommissionOccupy(((item_AssistCardData.isOccupied ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((Item_AssistCardSelectBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).text = (string)(AssistCardCfgHelper.GetMainEffectDescription((CAssistConf)(cAssistConf), (item_AssistCardData.level)));
					((Item_AssistCardSelect)(this)).RefreshSkills((CAssistConf)(cAssistConf), (Item_AssistCardData)(item_AssistCardData));
					return;
				}
			}
		}

		public void SetZoomOutVisible(bool visible)
		{
			int num = 0;
			Item_AssistCard_Big item_AssistCard_Big = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((Item_AssistCard_Big)(item_AssistCard_Big)).SetZoomOutVisible(((visible ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				Item_AssistCard_Big item_AssistCard_Big2 = ((Item_AssistCardSelectBase)(this)).u_UIItem_AssistCard_Big;
				if (item_AssistCard_Big2 == null)
				{
					item_AssistCard_Big = item_AssistCard_Big2;
					num = 2;
				}
				else
				{
					item_AssistCard_Big = item_AssistCard_Big2;
					num = 1;
				}
			}
		}

		public void SetBadge(bool isNew, bool canStarUp)
		{
			int num = 3;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				default:
				{
					RectTransform rectTransform4 = ((Item_AssistCardSelectBase)(this)).u_ComNode_NewBadge;
					if ((object)rectTransform4 == null)
					{
						rectTransform2 = rectTransform4;
						num = 2;
					}
					else
					{
						rectTransform2 = rectTransform4;
						num = 4;
					}
					break;
				}
				case 5:
				{
					RectTransform rectTransform3 = ((Item_AssistCardSelectBase)(this)).u_ComNode_StarUpRed;
					if ((object)rectTransform3 == null)
					{
						rectTransform = rectTransform3;
						num = 1;
					}
					else
					{
						rectTransform = rectTransform3;
						num = 0;
					}
					break;
				}
				case 2:
					num = 5;
					break;
				case 4:
					((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).SetActive(((isNew ? ((byte)1) : ((byte)0))) != 0);
					goto case 2;
				case 0:
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((((isNew ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) & canStarUp) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		public void Select(bool isSelected)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_item_AssistCardData == null)
					{
						return;
					}
					break;
				case 0:
					_item_AssistCardData.isSelected = isSelected;
					((Item_AssistCardSelect)(this)).ApplyCardStatus((Item_AssistCardData)(_item_AssistCardData));
					return;
				}
				num = 0;
			}
		}

		public void SetUseSelectState(bool use)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_useSelectState = use;
					if (_item_AssistCardData != null)
					{
						break;
					}
					return;
				case 0:
					((Item_AssistCardSelect)(this)).ApplyCardStatus((Item_AssistCardData)(_item_AssistCardData));
					return;
				}
				num = 0;
			}
		}

		public int GetAssistCardID()
		{
			int num = 1;
			Item_AssistCardData item_AssistCardData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 0:
					return item_AssistCardData.id;
				}
				Item_AssistCardData item_AssistCardData2 = _item_AssistCardData;
				if (item_AssistCardData2 == null)
				{
					item_AssistCardData = item_AssistCardData2;
					num = 2;
				}
				else
				{
					item_AssistCardData = item_AssistCardData2;
					num = 0;
				}
			}
		}

		public void SetDetailCallback(Action<Item_AssistCardData> onDetailCallback)
		{
			_onDetailCallback = onDetailCallback;
		}

		public void SetDetailAudio(int soundId)
		{
			int num = 0;
			int num2 = default;
			UIButton[] array = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					array[num2].btnAudioId = soundId;
					return;
				default:
					if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_003a;
				case 5:
					array = ((GameObject)(OwnerGameObject)).GetComponentsInChildren<UIButton>((((byte)(1))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003a;
				case 1:
					{
						num = ((!(((UnityEngine.Object)(((UnityEngine.Component)(array[num2])).gameObject)).name == "Btn_Detail")) ? 4 : 2);
						break;
					}
					IL_003a:
					num = 3;
					break;
				}
			}
		}

		private void RefreshCommissionOccupy(bool occupied)
		{
			((GameObject)(((UnityEngine.Component)(((Item_AssistCardSelectBase)(this)).u_ComNode_CommissionTipsRectTransform)).gameObject)).SetActive(((occupied ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ApplyCardStatus(Item_AssistCardData data)
		{
			int num = 4;
			Item_AssistCardSelect item_AssistCardSelect3 = default;
			Item_AssistCardSelect item_AssistCardSelect = default;
			int num2 = default;
			EAssistCardStatus eAssistCardStatus = default;
			while (true)
			{
				Item_AssistCardSelect item_AssistCardSelect2;
				int num3;
				switch (num)
				{
				case 2:
					item_AssistCardSelect2 = item_AssistCardSelect3;
					num3 = 0;
					goto IL_00af;
				case 1:
					item_AssistCardSelect2 = item_AssistCardSelect3;
					num3 = (data.isOccupied ? 1 : 0);
					goto IL_00af;
				case 0:
					((Item_AssistCardSelectBase)(this)).ApplyStateGrayStatus((Item_AssistCardSelectBase.EGrayStatus)((int)Item_AssistCardSelect.GetGrayStatus((Item_AssistCardData)(data))));
					return;
				case 3:
					{
						((Item_AssistCardSelect)(item_AssistCardSelect)).RefreshCommissionOccupy((((byte)num2)) != 0);
						if (eAssistCardStatus == (EAssistCardStatus)2)
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_00af:
					num2 = num3;
					item_AssistCardSelect = item_AssistCardSelect2;
					num = 3;
					continue;
				}
				eAssistCardStatus = ((Item_AssistCardSelect)(this)).GetCardStatus((Item_AssistCardData)(data));
				((Item_AssistCardSelectBase)(this)).ApplyStateAssistCardStatus((Item_AssistCardSelectBase.EAssistCardStatus)((int)eAssistCardStatus));
				if (data != null)
				{
					item_AssistCardSelect3 = this;
					num = 1;
				}
				else
				{
					item_AssistCardSelect3 = this;
					num = 2;
				}
			}
		}

		private EAssistCardStatus GetCardStatus(Item_AssistCardData data)
		{
						goto __obf_state_1085_default;
			__obf_state_1085_default:
				if (data.isHave)
				{
					goto __obf_state_1085_5;
				}
				goto IL_0066;
			__obf_state_1085_1:
				if (_useSelectState)
				{
					goto __obf_state_1085_2;
				}
				goto IL_008b;
			__obf_state_1085_4:
				return (EAssistCardStatus)(0);
			__obf_state_1085_2:
				if (data.isSelected)
				{
					goto __obf_state_1085_0;
				}
				goto IL_008b;
			__obf_state_1085_5:
				if (!data.isOccupied)
				{
					goto __obf_state_1085_1;
				}
				goto IL_0066;
			__obf_state_1085_0:
				{
					return (EAssistCardStatus)ExprUtility.Xor((-2097817526), (-2097817525));
				}
			IL_008b:
				goto __obf_state_1085_4;
			IL_0066:
				return (EAssistCardStatus)2;


		}

		private static EGrayStatus GetGrayStatus(Item_AssistCardData data)
		{
						goto __obf_state_1086_default;
			__obf_state_1086_3:
				if (!data.isOccupied)
				{
					goto IL_0032;
				}
				goto __obf_state_1086_0;
			__obf_state_1086_default:
				if (data.isHave)
				{
					goto __obf_state_1086_3;
				}
				goto IL_0032;
			__obf_state_1086_2:
				return (EGrayStatus)(1);
			__obf_state_1086_0:
				{
					return (EGrayStatus)(0);
				}
			IL_0032:
				goto __obf_state_1086_2;


		}

		private void RefreshSkills(CAssistConf cfg, Item_AssistCardData data)
		{
			switch (0)
			{
			}
			_skillDatas.Clear();
			CommonEffectHelper.CollectCardEffects((CAssistConf)(cfg), (List<CommonEffectHelper.CardEffectEntry>)(_effectBuffer));
			List<CommonEffectHelper.CardEffectEntry>.Enumerator enumerator = _effectBuffer.GetEnumerator();
			try
			{
				CommonEffectHelper.CardEffectEntry current = default;
				List<SkillData> list2 = default;
				SkillData skillData2 = default;
				SkillData skillData4 = default;
				List<SkillData> list4 = default;
				SkillData skillData6 = default;
				SkillData skillData7 = default;
				int isLocked = default;
				while (true)
				{
					IL_00c2:
					int num = 2;
					while (true)
					{
						List<SkillData> list;
						SkillData skillData;
						SkillData skillData3;
						int num2;
						switch (num)
						{
						case 2:
							if (enumerator.MoveNext())
							{
								num = 4;
								continue;
							}
							goto end_IL_004a;
						default:
							current = enumerator.Current;
							if (AssistCardCfgHelper.HasEffectAtLevel((current.EffectId), (data.level)))
							{
								num = 3;
								continue;
							}
							break;
						case 0:
							list = list2;
							skillData = skillData2;
							skillData3 = skillData4;
							num2 = 1;
							goto IL_0144;
						case 1:
						{
							List<SkillData> list3 = list4;
							SkillData item = skillData6;
							skillData7.isLocked = (byte)isLocked != 0;
							list3.Add(item);
							break;
						}
						case 3:
						{
							List<SkillData> skillDatas = _skillDatas;
							SkillData skillData5 = new SkillData
							{
								effectId = current.EffectId,
								effectLv = data.level
							};
							if (data.isHave)
							{
								skillData4 = skillData5;
								skillData2 = skillData5;
								list2 = skillDatas;
								num = 5;
							}
							else
							{
								skillData4 = skillData5;
								skillData2 = skillData5;
								list2 = skillDatas;
								num = 0;
							}
							continue;
						}
						case 5:
							{
								list = list2;
								skillData = skillData2;
								skillData3 = skillData4;
								num2 = ((data.star < current.UnlockStar) ? 1 : 0);
								goto IL_0144;
							}
							IL_0144:
							isLocked = num2;
							skillData7 = skillData3;
							skillData6 = skillData;
							list4 = list;
							num = 1;
							continue;
						}
						goto IL_00c2;
						continue;
						end_IL_004a:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_AssistCardSelect.SkillData>)(_skillDatas), (PooledUIElementCollection<Item_AssCardSkill>)(_skillItems), (Action<Item_AssistCardSelect.SkillData, Item_AssCardSkill, int>)(new Action<SkillData, Item_AssCardSkill, int>(SetSkillData)), (RectTransform)(((Item_AssistCardSelectBase)(this)).u_ComSlot_SkillsYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
		}

		private void SetSkillData(SkillData data, Item_AssCardSkill item, int idx)
		{
			((Item_AssCardSkill)(item)).SetData((data.effectId), (data.effectLv), ((data.isLocked ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
