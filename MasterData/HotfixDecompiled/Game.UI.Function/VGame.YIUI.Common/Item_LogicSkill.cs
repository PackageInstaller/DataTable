namespace VGame.YIUI.Common
{
	public sealed class Item_LogicSkill : Item_LogicSkillBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0
		{
			public Item_LogicSkill <>4__this;

			public UnityAction<bool> onValueChange;

			internal void <SetClickState>b__0(bool isOn)
			{
				int num = 1;
				UnityAction<bool> unityAction = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						unityAction(isOn);
						return;
					}
					((Item_LogicSkill)(<>4__this)).UpdateSelectFrameDisplay(((isOn ? ((byte)1) : ((byte)0))) != 0);
					UnityAction<bool> unityAction2 = onValueChange;
					if (unityAction2 == null)
					{
						unityAction = unityAction2;
						num = 2;
					}
					else
					{
						unityAction = unityAction2;
						num = 0;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public Item_LogicSkill <>4__this;

			public UnityAction<bool> onValueChange;

			internal void <SetInfoState>b__0(bool isOn)
			{
				int num = 0;
				UnityAction<bool> unityAction = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 1:
						unityAction(isOn);
						return;
					}
					((Item_LogicSkill)(<>4__this)).UpdateSelectFrameDisplay(((isOn ? ((byte)1) : ((byte)0))) != 0);
					UnityAction<bool> unityAction2 = onValueChange;
					if (unityAction2 == null)
					{
						unityAction = unityAction2;
						num = 2;
					}
					else
					{
						unityAction = unityAction2;
						num = 1;
					}
				}
			}
		}

		private bool bLock;

		private Transform _selectFrameTransform;

		protected override void Initialize()
		{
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
		}

		public void SetSkillInfo(CNumericSkill conf, int curLogic)
		{
						goto __obf_state_1266_default;
			__obf_state_1266_0:
				_selectFrameTransform = ((Transform)(((GameObject)(OwnerGameObject)).transform)).Find((string)("Node/Img_SelectFrame"));
				goto IL_002a;
			__obf_state_1266_default:
				bLock = curLogic < ((CNumericSkill)(conf)).UnlockValue;
				((TMP_Text)(((Item_LogicSkillBase)(this)).u_ComTxtLevelTextMeshProUGUI)).SetText((string)(ZString.Format((string)("逻辑{0}"), (((CNumericSkill)(conf)).UnlockValue))), (((byte)(1))) != 0);
				((Image)(((Item_LogicSkillBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CNumericSkill)(conf)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_LogicSkillBase)(this)).u_ComPlus_IconRectTransform)).gameObject)).SetActive((((((CNumericSkill)(conf)).PSkillLevel > (1)) ? ((byte)1) : ((byte)0))) != 0);
				((Toggle)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).SetIsOnWithoutNotify((((byte)(0))) != 0);
				if ((UnityEngine.Object)(_selectFrameTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1266_0;
				}
				goto IL_002a;
			__obf_state_1266_1:
				{
					((Item_LogicSkill)(this)).SetClickAreaActive((((byte)(0))) != 0);
					return;
				}
			IL_002a:
				goto __obf_state_1266_1;


		}

		public void SetInfoState(ToggleGroup group, UnityAction<bool> onValueChange)
		{
			int num = 0;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			<>c__DisplayClass8_0 obj = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 1:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_00e5;
				case 3:
					uIStateBinder2 = uIStateBinder3;
					num3 = 1;
					goto IL_00e5;
				case 2:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						((UnityEventBase)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle.onValueChanged)).RemoveAllListeners();
						((UnityEvent<bool>)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle.onValueChanged)).AddListener((UnityAction<bool>)(new UnityAction<bool>(obj.<SetInfoState>b__0)));
						((Item_LogicSkill)(this)).SetClickAreaActive((((byte)(0))) != 0);
						return;
					}
					IL_00e5:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 2;
					continue;
				}
				obj = new <>c__DisplayClass8_0();
				obj.<>4__this = this;
				obj.onValueChange = onValueChange;
				((Toggle)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).SetIsOnWithoutNotify((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((Selectable)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).interactable = (((byte)(1))) != 0;
				((Toggle)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).group = (ToggleGroup)(group);
				UIStateBinder uIStateBinder4 = ((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillUIStateBinder;
				if (!bLock)
				{
					uIStateBinder3 = uIStateBinder4;
					num = 1;
				}
				else
				{
					uIStateBinder3 = uIStateBinder4;
					num = 3;
				}
			}
		}

		public void SetClickAreaActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((Item_LogicSkillBase)(this)).u_ComClickAreaUIButton)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		public void OnPointDownAddListener(System.Action action)
		{
			((UnityEventBase)(((Button)(((Item_LogicSkillBase)(this)).u_ComClickAreaUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_LogicSkillBase)(this)).u_ComClickAreaUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 2;
				System.Action action2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					default:
					{
						System.Action action3 = action;
						if (action3 == null)
						{
							action2 = action3;
							num = 1;
						}
						else
						{
							action2 = action3;
							num = 0;
						}
						break;
					}
					case 0:
						action2();
						return;
					}
				}
			})));
		}

		public void SetSkillState()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UIStateBinder)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillUIStateBinder)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 1:
					num = (bLock ? 3 : 2);
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(_selectFrameTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0059;
				default:
					((Toggle)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).SetIsOnWithoutNotify((((byte)(0))) != 0);
					((Toggle)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).group = (ToggleGroup)(null);
					((Selectable)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).interactable = (((byte)(0))) != 0;
					((UnityEventBase)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle.onValueChanged)).RemoveAllListeners();
					if ((UnityEngine.Object)(_selectFrameTransform) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0059;
				case 2:
					{
						((UIStateBinder)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillUIStateBinder)).ApplyState((0));
						return;
					}
					IL_0059:
					num = 1;
					break;
				}
			}
		}

		public void SetClickState(UnityAction<bool> onValueChange)
		{
			int num = 1;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			<>c__DisplayClass12_0 obj = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 0:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_00ee;
				case 2:
					uIStateBinder2 = uIStateBinder3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ee;
				case 3:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						((UnityEventBase)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle.onValueChanged)).RemoveAllListeners();
						((UnityEvent<bool>)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle.onValueChanged)).AddListener((UnityAction<bool>)(new UnityAction<bool>(obj.<SetClickState>b__0)));
						return;
					}
					IL_00ee:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 3;
					continue;
				}
				obj = new <>c__DisplayClass12_0();
				obj.<>4__this = this;
				obj.onValueChange = onValueChange;
				((Toggle)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).group = (ToggleGroup)(null);
				((Toggle)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).SetIsOnWithoutNotify((((byte)(0))) != 0);
				((Selectable)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).interactable = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				UIStateBinder uIStateBinder4 = ((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillUIStateBinder;
				if (!bLock)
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

		public void ActivateToggle()
		{
			((Toggle)(((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle)).isOn = (((byte)(1))) != 0;
		}

		public void UpdateSelectFrameDisplay(bool isSelected)
		{
			int num = 5;
			GameObject gameObject3 = default;
			int num3 = default;
			GameObject gameObject2 = default;
			while (true)
			{
				GameObject gameObject;
				int num2;
				switch (num)
				{
				case 4:
					((GameObject)(gameObject3)).SetActive((((byte)num3)) != 0);
					return;
				default:
					if ((UnityEngine.Object)(_selectFrameTransform) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00c1;
				case 1:
				{
					GameObject gameObject4 = ((UnityEngine.Component)(_selectFrameTransform)).gameObject;
					if (isSelected)
					{
						gameObject2 = gameObject4;
						num = 2;
					}
					else
					{
						gameObject2 = gameObject4;
						num = 0;
					}
					break;
				}
				case 2:
					gameObject = gameObject2;
					num2 = (((bLock ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0121;
				case 0:
					gameObject = gameObject2;
					num2 = 0;
					goto IL_0121;
				case 6:
					if ((UnityEngine.Object)(_selectFrameTransform) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 3:
					{
						_selectFrameTransform = ((Transform)(((GameObject)(OwnerGameObject)).transform)).Find((string)("Node/Img_SelectFrame"));
						goto IL_00c1;
					}
					IL_0121:
					num3 = num2;
					gameObject3 = gameObject;
					num = 4;
					break;
					IL_00c1:
					num = 6;
					break;
				}
			}
		}
	}
}
