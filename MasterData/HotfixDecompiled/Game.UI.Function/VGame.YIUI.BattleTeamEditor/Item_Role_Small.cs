namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class Item_Role_Small : Item_Role_SmallBase
	{
		public Action<Item_Role_Small, DragItemSlot> OnSlotChanged;

		private int m_Team;

		private int m_HeadIndex;

		private bool m_IsInBattle;

		private long _unitId;

		private bool _sealed;

		protected override void Initialize()
		{
			((UnityEvent<DragItem>)(((DragItem)(((Item_Role_SmallBase)(this)).u_ComFloatDragItem)).OnSlotChange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnDragItemSlotChange)));
			((UnityEvent<DragItem>)(((DragItem)(((Item_Role_SmallBase)(this)).u_ComFloatDragItem)).OnCopyDragStart)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnCopyDragStart)));
			((UnityEvent<DragItem>)(((DragItem)(((Item_Role_SmallBase)(this)).u_ComFloatDragItem)).OnCopyDragEnd)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnCopyDragEnd)));
			((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComBtn_InfoDetailRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((Item_Role_Small)(this)).SetSeal((((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UnitForceBackStageChange>)(new Action<Evt_UnitForceBackStageChange>(OnUnitForceBackStageChange)), (((byte)(0))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComImg_MaskRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((Item_Role_Small)(this)).SetSeal(((_sealed ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UnitForceBackStageChange>)(new Action<Evt_UnitForceBackStageChange>(OnUnitForceBackStageChange)));
					return;
				}
				((UnityEvent<DragItem>)(((DragItem)(((Item_Role_SmallBase)(this)).u_ComFloatDragItem)).OnSlotChange)).RemoveListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnDragItemSlotChange)));
				((UnityEvent<DragItem>)(((DragItem)(((Item_Role_SmallBase)(this)).u_ComFloatDragItem)).OnCopyDragStart)).RemoveListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnCopyDragStart)));
				((UnityEvent<DragItem>)(((DragItem)(((Item_Role_SmallBase)(this)).u_ComFloatDragItem)).OnCopyDragEnd)).RemoveListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnCopyDragEnd)));
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		public void SetHeadIndex(int headIndex)
		{
			m_HeadIndex = headIndex;
		}

		public void SetInBattle(bool inBattle)
		{
			m_IsInBattle = inBattle;
		}

		public void SetData(int configId, float guardPercent, int manaValue)
		{
			int num = 2;
			string text = default;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComBottm_TxtRectTransform)).gameObject)).SetActive((((manaValue > 0) ? ((byte)1) : ((byte)0))) != 0);
					text = ZString.Concat((manaValue), (string)("%"));
					if (configId > 0)
					{
						num = 1;
						break;
					}
					goto IL_00b6;
				case 1:
					((RawImage)(((Item_Role_SmallBase)(this)).u_ComIconImage)).SetCharacterIllustrationByID((configId), (((byte)(0))) != 0, (System.Action)(null), (((byte)(0))) != 0, (ECharacterIllustrationType)(1));
					goto IL_00b6;
				case 0:
					uIStateBinder2 = uIStateBinder3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_011e;
				case 4:
				{
					UIStateBinder uIStateBinder4 = ((Item_Role_SmallBase)(this)).u_ComSliderUIStateBinder;
					if (!(guardPercent > 1913848805))
					{
						uIStateBinder3 = uIStateBinder4;
						num = 0;
					}
					else
					{
						uIStateBinder3 = uIStateBinder4;
						num = 5;
					}
					break;
				}
				case 5:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_011e;
				case 3:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						((UnityEngine.UI.Slider)(((Item_Role_SmallBase)(this)).u_ComSliderSlider)).value = (guardPercent);
						((TMP_Text)(((Item_Role_SmallBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComImg_MaskRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_00b6:
					num = 4;
					break;
					IL_011e:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 3;
					break;
				}
			}
		}

		public void SetNumText(string numText)
		{
			int num = 3;
			GameObject gameObject5 = default;
			GameObject gameObject2 = default;
			bool flag = default;
			GameObject gameObject7 = default;
			int num5 = default;
			int result = default;
			object obj = default;
			GameObject gameObject3 = default;
			int num3 = default;
			while (true)
			{
				GameObject gameObject6;
				int num4;
				GameObject gameObject;
				int num2;
				string text;
				switch (num)
				{
				case 4:
					gameObject6 = gameObject5;
					num4 = ((m_Team == (1)) ? 1 : 0);
					goto IL_01b1;
				case 6:
					gameObject = gameObject2;
					num2 = 0;
					goto IL_01da;
				default:
				{
					flag = (string.IsNullOrEmpty(numText) ? 1 : 0) == 0;
					GameObject gameObject4 = ((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComTxt_Num_RedTextMeshProUGUI)).gameObject;
					if (flag)
					{
						gameObject5 = gameObject4;
						num = 4;
					}
					else
					{
						gameObject5 = gameObject4;
						num = 5;
					}
					break;
				}
				case 5:
					gameObject6 = gameObject5;
					num4 = 0;
					goto IL_01b1;
				case 0:
				{
					((GameObject)(gameObject7)).SetActive((((byte)num5)) != 0);
					GameObject gameObject8 = ((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComTxt_Num_BuleTextMeshProUGUI)).gameObject;
					if (flag)
					{
						gameObject2 = gameObject8;
						num = 2;
					}
					else
					{
						gameObject2 = gameObject8;
						num = 6;
					}
					break;
				}
				case 7:
					if (!int.TryParse(numText, out result))
					{
						text = numText;
						goto IL_01e9;
					}
					num = 9;
					break;
				case 10:
				{
					string text2 = (string)obj;
					((TMP_Text)(((Item_Role_SmallBase)(this)).u_ComTxt_Num_RedTextMeshProUGUI)).SetText((string)(text2), (((byte)(1))) != 0);
					((TMP_Text)(((Item_Role_SmallBase)(this)).u_ComTxt_Num_BuleTextMeshProUGUI)).SetText((string)(text2), (((byte)(1))) != 0);
					goto IL_013b;
				}
				case 1:
					((GameObject)(gameObject3)).SetActive((((byte)num3)) != 0);
					if (flag)
					{
						num = 7;
						break;
					}
					goto IL_013b;
				case 9:
					text = result.ToString("D2");
					goto IL_01e9;
				case 2:
					gameObject = gameObject2;
					num2 = ((m_Team == 0) ? 1 : 0);
					goto IL_01da;
				case 8:
					{
						((ETTask)(((Item_Role_Small)(this)).HideBubble())).Coroutine();
						return;
					}
					IL_013b:
					num = 8;
					break;
					IL_01e9:
					obj = text;
					num = 10;
					break;
					IL_01b1:
					num5 = num4;
					gameObject7 = gameObject6;
					num = 0;
					break;
					IL_01da:
					num3 = num2;
					gameObject3 = gameObject;
					num = 1;
					break;
				}
			}
		}

		public ETTask ShowBubble(string text)
		{
			return ((Tips_dialogue)(((Item_Role_SmallBase)(this)).u_UITips_dialogue)).Show((string)(text));
		}

		public ETTask HideBubble()
		{
			return ((Tips_dialogue)(((Item_Role_SmallBase)(this)).u_UITips_dialogue)).Hide();
		}

		public void ResetVisualState()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= ((Item_Role_SmallBase)(this)).Item_SliderList.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					((GameObject)(((Item_Role_SmallBase)(this)).Item_SliderList[num2].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					num2 += 1;
					break;
				default:
					((Item_Role_SmallBase)(this)).u_ComFloatDragItem.bCanDrag = (byte)(0) != 0;
					((Item_Role_SmallBase)(this)).u_ComFloatDragItem.curSlot = null;
					((Item_Role_Small)(this)).SetInBattle((((byte)(0))) != 0);
					((Item_Role_Small)(this)).SetCampState((((byte)(0))) != 0);
					((Item_Role_Small)(this)).SetNumText((string)(string.Empty));
					((Item_Role_Small)(this)).SetUnlockState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Item_Role_Small)(this)).SetHideState((string)(string.Empty));
					((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComBottm_TxtRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComImg_MaskRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Item_Role_Small)(this)).BindBattleUnit((0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num2 = 0;
					break;
				}
				num = 0;
			}
		}

		public void BindBattleUnit(long unitId, bool forbidOnStage)
		{
			_unitId = unitId;
			((Item_Role_Small)(this)).SetSeal(((forbidOnStage ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetSeal(bool sealedOn)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComNode_SealRectTransform)).gameObject)).SetActive(((sealedOn ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				_sealed = sealedOn;
				if ((UnityEngine.Object)(((Item_Role_SmallBase)(this)).u_ComNode_SealRectTransform) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnUnitForceBackStageChange(Evt_UnitForceBackStageChange argv)
		{
						goto __obf_state_960_default;
			__obf_state_960_1:
				if (argv.UnitId != _unitId)
				{
					return;
				}
				goto __obf_state_960_2;
			__obf_state_960_default:
				if (argv.UnitId != 0)
				{
					goto __obf_state_960_1;
				}
				return;
			__obf_state_960_2:
				((Item_Role_Small)(this)).SetSeal((((argv.NewValue > 0) ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		public void SetCampState(bool isRed)
		{
			int num = 8;
			Item_Role_Small item_Role_Small = default;
			Item_Role_Small item_Role_Small3 = default;
			int team = default;
			UIStateBinder uIStateBinder2 = default;
			UIStateBinder uIStateBinder4 = default;
			int num6 = default;
			Tips_dialogue tips_dialogue3 = default;
			Tips_dialogue tips_dialogue = default;
			int num2 = default;
			while (true)
			{
				Item_Role_Small item_Role_Small2;
				int num5;
				UIStateBinder uIStateBinder;
				int num4;
				Tips_dialogue tips_dialogue2;
				int num3;
				switch (num)
				{
				case 0:
					item_Role_Small2 = item_Role_Small;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_015d;
				case 3:
				{
					item_Role_Small3.m_Team = team;
					UIStateBinder uIStateBinder3 = ((Item_Role_SmallBase)(this)).u_ComItem_Role_SmallUIStateBinder;
					if (!isRed)
					{
						uIStateBinder2 = uIStateBinder3;
						num = 7;
					}
					else
					{
						uIStateBinder2 = uIStateBinder3;
						num = 9;
					}
					break;
				}
				case 2:
					item_Role_Small2 = item_Role_Small;
					num5 = 0;
					goto IL_015d;
				case 7:
					uIStateBinder = uIStateBinder2;
					num4 = 0;
					goto IL_0184;
				case 5:
				{
					((UIStateBinder)(uIStateBinder4)).ApplyState((num6));
					((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComTxt_Num_BuleTextMeshProUGUI)).gameObject)).SetActive(((((isRed ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComTxt_Num_RedTextMeshProUGUI)).gameObject)).SetActive(((isRed ? ((byte)1) : ((byte)0))) != 0);
					Tips_dialogue tips_dialogue4 = ((Item_Role_SmallBase)(this)).u_UITips_dialogue;
					if (!isRed)
					{
						tips_dialogue3 = tips_dialogue4;
						num = 1;
					}
					else
					{
						tips_dialogue3 = tips_dialogue4;
						num = 4;
					}
					break;
				}
				default:
					if (!isRed)
					{
						item_Role_Small = this;
						num = 2;
					}
					else
					{
						item_Role_Small = this;
						num = 0;
					}
					break;
				case 9:
					uIStateBinder = uIStateBinder2;
					num4 = 1;
					goto IL_0184;
				case 4:
					tips_dialogue2 = tips_dialogue3;
					num3 = 1;
					goto IL_01ad;
				case 1:
					tips_dialogue2 = tips_dialogue3;
					num3 = 0;
					goto IL_01ad;
				case 6:
					{
						((Tips_dialogueBase)(tips_dialogue)).ApplyStateFlipState((Tips_dialogueBase.EFlipState)(num2));
						return;
					}
					IL_01ad:
					num2 = num3;
					tips_dialogue = tips_dialogue2;
					num = 6;
					break;
					IL_015d:
					team = num5;
					item_Role_Small3 = item_Role_Small2;
					num = 3;
					break;
					IL_0184:
					num6 = num4;
					uIStateBinder4 = uIStateBinder;
					num = 5;
					break;
				}
			}
		}

		public void SetUnlockState(bool isUnlocked)
		{
			int num = 5;
			UIStateBinder uIStateBinder2 = default;
			GameObject gameObject3 = default;
			UIStateBinder uIStateBinder3 = default;
			int num5 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject4;
				int num3;
				GameObject gameObject2;
				UIStateBinder uIStateBinder;
				int num4;
				switch (num)
				{
				default:
				{
					UIStateBinder uIStateBinder4 = ((Item_Role_SmallBase)(this)).u_ComItem_Role_SmallUIStateBinder_1;
					if (!isUnlocked)
					{
						uIStateBinder2 = uIStateBinder4;
						num = 0;
					}
					else
					{
						uIStateBinder2 = uIStateBinder4;
						num = 7;
					}
					break;
				}
				case 2:
					gameObject4 = gameObject3;
					num3 = 0;
					goto IL_0115;
				case 3:
					((UIStateBinder)(uIStateBinder3)).ApplyState((num5));
					gameObject2 = ((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComBtn_InfoDetailRectTransform)).gameObject;
					if (isUnlocked)
					{
						gameObject3 = gameObject2;
						num = 4;
						break;
					}
					goto IL_0108;
				case 6:
					gameObject4 = gameObject3;
					num3 = ((m_Team == (1)) ? 1 : 0);
					goto IL_0115;
				case 7:
					uIStateBinder = uIStateBinder2;
					num4 = 0;
					goto IL_00e1;
				case 0:
					uIStateBinder = uIStateBinder2;
					num4 = 1;
					goto IL_00e1;
				case 4:
					gameObject2 = gameObject3;
					if (m_IsInBattle)
					{
						gameObject3 = gameObject2;
						num = 6;
						break;
					}
					goto IL_0108;
				case 1:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_0115:
					num2 = num3;
					gameObject = gameObject4;
					num = 1;
					break;
					IL_00e1:
					num5 = num4;
					uIStateBinder3 = uIStateBinder;
					num = 3;
					break;
					IL_0108:
					gameObject3 = gameObject2;
					num = 2;
					break;
				}
			}
		}

		public void SetHideState(string numText)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Item_Role_Small)(this)).SetNumText((string)(numText));
					((UIStateBinder)(((Item_Role_SmallBase)(this)).u_ComItem_Role_SmallUIStateBinder_1)).ApplyState((2));
					((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((Item_Role_SmallBase)(this)).u_ComFloatDragItem.bCanDrag = (byte)(0) != 0;
					if ((UnityEngine.Object)(((Item_Role_SmallBase)(this)).u_ComFloatDragItem.curSlot) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((Item_Role_SmallBase)(this)).u_ComFloatDragItem.curSlot.bCanReleaseItem = (byte)(0) != 0;
					return;
				}
				num = 1;
			}
		}

		public void PlayAnime(string stateName)
		{
			((UIAnimationAdapter)(((Item_Role_SmallBase)(this)).u_ComUIAnimationAdapter)).Play((string)(stateName), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void OnDragItemSlotChange(DragItem dragItem)
		{
			int num = 0;
			Action<Item_Role_Small, DragItemSlot> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action(this, dragItem.curSlot);
					return;
				}
				Action<Item_Role_Small, DragItemSlot> onSlotChanged = OnSlotChanged;
				if (onSlotChanged == null)
				{
					action = onSlotChanged;
					num = 1;
				}
				else
				{
					action = onSlotChanged;
					num = 2;
				}
			}
		}

		private void OnCopyDragStart(DragItem dragItem)
		{
			((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComImg_MaskRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
		}

		private void OnCopyDragEnd(DragItem dragItem)
		{
			((GameObject)(((UnityEngine.Component)(((Item_Role_SmallBase)(this)).u_ComImg_MaskRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnEventBtn_InfoDetailAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int, int>((m_Team), (ExprUtility.Xor((-2097817526), (-2097817525))), (m_HeadIndex), (EWindowOpenOption)(0)))).Coroutine();
		}
	}
}
