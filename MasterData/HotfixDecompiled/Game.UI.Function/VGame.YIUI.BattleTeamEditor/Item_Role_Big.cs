namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class Item_Role_Big : Item_Role_BigBase
	{
		public Action<Item_Role_Big, DragItemSlot> OnSlotChanged;

		private int m_Team;

		private int m_HeadIndex;

		private bool m_IsInBattle;

		private static readonly string AnimHash_Switch = "UI_Item_Role_Big_Switch";

		protected override void Initialize()
		{
			((UnityEvent<DragItem>)(((DragItem)(((Item_Role_BigBase)(this)).u_ComFloatDragItem)).OnSlotChange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnDragItemSlotChange)));
			((GameObject)(((UnityEngine.Component)(((Item_Role_BigBase)(this)).u_ComBtn_InfoDetailRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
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
			((UnityEvent<DragItem>)(((DragItem)(((Item_Role_BigBase)(this)).u_ComFloatDragItem)).OnSlotChange)).RemoveListener((UnityAction<DragItem>)(new UnityAction<DragItem>(OnDragItemSlotChange)));
		}

		public void SetInBattle(bool inBattle)
		{
			m_IsInBattle = inBattle;
		}

		public void SetHeadIndex(int headIndex)
		{
			m_HeadIndex = headIndex;
		}

		public void SetData(int configId, float guardPercent, bool playAnim = false)
		{
			int num = 3;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 4:
					((Item_Role_Big)(this)).PlayAnime((string)(AnimHash_Switch));
					return;
				case 2:
					uIStateBinder2 = uIStateBinder3;
					num3 = 1;
					goto IL_00f8;
				case 0:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_00f8;
				case 1:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						((UnityEngine.UI.Slider)(((Item_Role_BigBase)(this)).u_ComSliderSlider)).value = (guardPercent);
						if (playAnim)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_00f8:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 1;
					continue;
				}
				((RawImage)(((Item_Role_BigBase)(this)).u_ComIconImage)).SetCharacterIllustrationByID((configId), (((byte)(0))) != 0, (System.Action)(null), (((byte)(0))) != 0, (ECharacterIllustrationType)(ExprUtility.Xor((-2097817526), (-2097817525))));
				UIStateBinder uIStateBinder4 = ((Item_Role_BigBase)(this)).u_ComSliderUIStateBinder;
				if (!(guardPercent > 1913848805))
				{
					uIStateBinder3 = uIStateBinder4;
					num = 0;
				}
				else
				{
					uIStateBinder3 = uIStateBinder4;
					num = 2;
				}
			}
		}

		public void SetNumText(string numText)
		{
			int num = 4;
			object obj = default;
			int result = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 0:
				{
					string text2 = (string)obj;
					((TMP_Text)(((Item_Role_BigBase)(this)).u_ComTxt_Num_RedTextMeshProUGUI)).SetText((string)(text2), (((byte)(1))) != 0);
					((TMP_Text)(((Item_Role_BigBase)(this)).u_ComTxt_Num_BlueTextMeshProUGUI)).SetText((string)(text2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_010c;
				}
				default:
				{
					bool flag = (string.IsNullOrEmpty(numText) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((Item_Role_BigBase)(this)).u_ComTxt_Num_RedTextMeshProUGUI)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Role_BigBase)(this)).u_ComTxt_Num_BlueTextMeshProUGUI)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 3;
						break;
					}
					goto IL_010c;
				}
				case 3:
					if (int.TryParse(numText, out result))
					{
						num = 2;
						break;
					}
					text = numText;
					goto IL_0117;
				case 2:
					text = result.ToString("D2");
					goto IL_0117;
				case 1:
					{
						((ETTask)(((Item_Role_Big)(this)).HideBubble())).Coroutine();
						return;
					}
					IL_010c:
					num = 1;
					break;
					IL_0117:
					obj = text;
					num = 0;
					break;
				}
			}
		}

		public ETTask ShowBubble(string text)
		{
			return ((Tips_dialogue)(((Item_Role_BigBase)(this)).u_UITips_dialogue)).Show((string)(text));
		}

		public ETTask HideBubble()
		{
			return ((Tips_dialogue)(((Item_Role_BigBase)(this)).u_UITips_dialogue)).Hide();
		}

		public void ResetVisualState()
		{
			int num2 = default;
						goto __obf_state_957_default;
			__obf_state_957_2:
				if (num2 < ((Item_Role_BigBase)(this)).Item_SliderList.Count)
				{
					goto __obf_state_957_0;
				}
				return;
			__obf_state_957_default:
				((Item_Role_BigBase)(this)).u_ComFloatDragItem.bCanDrag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((Item_Role_BigBase)(this)).u_ComFloatDragItem.curSlot = null;
				((Item_Role_Big)(this)).SetNumText((string)(string.Empty));
				((Item_Role_Big)(this)).SetInBattle((((byte)(0))) != 0);
				((Item_Role_Big)(this)).SetCampState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((Item_Role_Big)(this)).SetUnlockState((((byte)(0))) != 0);
				((Item_Role_Big)(this)).SetHideState((string)(string.Empty));
				num2 = 0;
				goto IL_0022;
			__obf_state_957_0:
				{
					((Item_Role_Big)(this)).HideSlider((num2));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_957_2;


		}

		public void SetCampState(bool isRed)
		{
			int num = 5;
			UIStateBinder uIStateBinder3 = default;
			Tips_dialogue tips_dialogue3 = default;
			Item_Role_Big item_Role_Big2 = default;
			Item_Role_Big item_Role_Big3 = default;
			int team = default;
			UIStateBinder uIStateBinder = default;
			int num3 = default;
			Tips_dialogue tips_dialogue = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num4;
				Tips_dialogue tips_dialogue4;
				int num6;
				Item_Role_Big item_Role_Big;
				int num5;
				switch (num)
				{
				case 0:
					uIStateBinder2 = uIStateBinder3;
					num4 = 0;
					goto IL_0143;
				case 1:
					tips_dialogue4 = tips_dialogue3;
					num6 = 1;
					goto IL_016c;
				default:
					if (!isRed)
					{
						item_Role_Big2 = this;
						num = 8;
					}
					else
					{
						item_Role_Big2 = this;
						num = 9;
					}
					break;
				case 8:
					item_Role_Big = item_Role_Big2;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_011c;
				case 4:
					tips_dialogue4 = tips_dialogue3;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_016c;
				case 6:
				{
					item_Role_Big3.m_Team = team;
					UIStateBinder uIStateBinder4 = ((Item_Role_BigBase)(this)).u_ComItem_Role_BigUIStateBinder;
					if (!isRed)
					{
						uIStateBinder3 = uIStateBinder4;
						num = 0;
					}
					else
					{
						uIStateBinder3 = uIStateBinder4;
						num = 7;
					}
					break;
				}
				case 7:
					uIStateBinder2 = uIStateBinder3;
					num4 = 1;
					goto IL_0143;
				case 9:
					item_Role_Big = item_Role_Big2;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_011c;
				case 2:
				{
					((UIStateBinder)(uIStateBinder)).ApplyState((num3));
					Tips_dialogue tips_dialogue2 = ((Item_Role_BigBase)(this)).u_UITips_dialogue;
					if (!isRed)
					{
						tips_dialogue3 = tips_dialogue2;
						num = 4;
					}
					else
					{
						tips_dialogue3 = tips_dialogue2;
						num = 1;
					}
					break;
				}
				case 3:
					{
						((Tips_dialogueBase)(tips_dialogue)).ApplyStateFlipState((Tips_dialogueBase.EFlipState)(num2));
						return;
					}
					IL_0143:
					num3 = num4;
					uIStateBinder = uIStateBinder2;
					num = 2;
					break;
					IL_016c:
					num2 = num6;
					tips_dialogue = tips_dialogue4;
					num = 3;
					break;
					IL_011c:
					team = num5;
					item_Role_Big3 = item_Role_Big;
					num = 6;
					break;
				}
			}
		}

		public void SetUnlockState(bool isUnlocked)
		{
			int num = 3;
			GameObject gameObject3 = default;
			UIStateBinder uIStateBinder2 = default;
			UIStateBinder uIStateBinder3 = default;
			int num4 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject4;
				int num5;
				UIStateBinder uIStateBinder;
				int num3;
				GameObject gameObject2;
				switch (num)
				{
				case 7:
					gameObject4 = gameObject3;
					num5 = ((m_Team == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					goto IL_012d;
				case 4:
					uIStateBinder = uIStateBinder2;
					num3 = 0;
					goto IL_00f9;
				case 6:
					gameObject4 = gameObject3;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012d;
				default:
				{
					UIStateBinder uIStateBinder4 = ((Item_Role_BigBase)(this)).u_ComItem_Role_BigUIStateBinder_1;
					if (!isUnlocked)
					{
						uIStateBinder2 = uIStateBinder4;
						num = 1;
					}
					else
					{
						uIStateBinder2 = uIStateBinder4;
						num = 4;
					}
					break;
				}
				case 2:
					((UIStateBinder)(uIStateBinder3)).ApplyState((num4));
					gameObject2 = ((UnityEngine.Component)(((Item_Role_BigBase)(this)).u_ComBtn_InfoDetailRectTransform)).gameObject;
					if (isUnlocked)
					{
						gameObject3 = gameObject2;
						num = 0;
						break;
					}
					goto IL_0120;
				case 1:
					uIStateBinder = uIStateBinder2;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f9;
				case 0:
					gameObject2 = gameObject3;
					if (m_IsInBattle)
					{
						gameObject3 = gameObject2;
						num = 7;
						break;
					}
					goto IL_0120;
				case 5:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_00f9:
					num4 = num3;
					uIStateBinder3 = uIStateBinder;
					num = 2;
					break;
					IL_0120:
					gameObject3 = gameObject2;
					num = 6;
					break;
					IL_012d:
					num2 = num5;
					gameObject = gameObject4;
					num = 5;
					break;
				}
			}
		}

		public void SetHideState(string numText)
		{
			((Item_Role_Big)(this)).SetNumText((string)(numText));
			((UIStateBinder)(((Item_Role_BigBase)(this)).u_ComItem_Role_BigUIStateBinder_1)).ApplyState((2));
		}

		public void PlayAnime(string stateName)
		{
			((ETTask)(((UIAnimationAdapter)(((Item_Role_BigBase)(this)).u_ComUIAnimationAdapter)).Play((string)(stateName), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
		}

		public void SetSliderData(int index, string attrName, string valueText, float fillAmount, bool isMax = false, cfg.numeric.ENumericId numericId = cfg.numeric.ENumericId.None)
		{
						goto __obf_state_958_default;
			__obf_state_958_default:
				if (index < 0)
				{
					return;
				}
				goto __obf_state_958_0;
			__obf_state_958_0:
				if (index >= ((Item_Role_BigBase)(this)).Item_SliderList.Count)
				{
					return;
				}
				goto __obf_state_958_1;
			__obf_state_958_1:
				((GameObject)(((Item_Role_BigBase)(this)).Item_SliderList[index].OwnerGameObject)).SetActive((((byte)(1))) != 0);
				((Item_Slider)(((Item_Role_BigBase)(this)).Item_SliderList[index])).SetData((string)(attrName), (string)(valueText), (fillAmount), ((isMax ? ((byte)1) : ((byte)0))) != 0, (cfg.numeric.ENumericId)((int)numericId));
				return;


		}

		public void HideSlider(int index)
		{
						goto __obf_state_959_default;
			__obf_state_959_0:
				if (index >= ((Item_Role_BigBase)(this)).Item_SliderList.Count)
				{
					return;
				}
				goto __obf_state_959_2;
			__obf_state_959_default:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_959_0;
				}
				return;
			__obf_state_959_2:
				((GameObject)(((Item_Role_BigBase)(this)).Item_SliderList[index].OwnerGameObject)).SetActive((((byte)(0))) != 0);
				return;


		}

		private void OnDragItemSlotChange(DragItem dragItem)
		{
			int num = 2;
			Action<Item_Role_Big, DragItemSlot> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(this, dragItem.curSlot);
					return;
				}
				Action<Item_Role_Big, DragItemSlot> onSlotChanged = OnSlotChanged;
				if (onSlotChanged == null)
				{
					action = onSlotChanged;
					num = 0;
				}
				else
				{
					action = onSlotChanged;
					num = 1;
				}
			}
		}

		protected override void OnEventBtn_InfoDetailAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TeamInfoDetailPanel, int, int, int>((m_Team), (1), (m_HeadIndex), (EWindowOpenOption)(0)))).Coroutine();
		}
	}
}
