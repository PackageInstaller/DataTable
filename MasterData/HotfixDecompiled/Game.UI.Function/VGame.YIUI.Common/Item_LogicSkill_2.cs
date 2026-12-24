namespace VGame.YIUI.Common
{
	public sealed class Item_LogicSkill_2 : Item_LogicSkill_2Base
	{
		private bool bLock;

		private UnityAction<bool> _onValueChange;

		private const string ColorTag = "<color=#04d156>{0}</color>";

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
			((UnityEventBase)(((Button)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).onClick)).RemoveAllListeners();
		}

		public void SetSkillInfo(CNumericSkill conf, int curLogic, bool showValue = false, bool preview = false, bool isRoundedCorner = false)
		{
			int num = 3;
			Item_LogicSkill_2 item_LogicSkill_3 = default;
			Item_LogicSkill_2 item_LogicSkill_ = default;
			int num2 = default;
			while (true)
			{
				Item_LogicSkill_2 item_LogicSkill_2;
				int num3;
				switch (num)
				{
				case 1:
					item_LogicSkill_2 = item_LogicSkill_3;
					num3 = 1;
					goto IL_0113;
				case 2:
					item_LogicSkill_2 = item_LogicSkill_3;
					num3 = 0;
					goto IL_0113;
				case 0:
					{
						((Item_LogicSkill_2Base)(item_LogicSkill_)).ApplyStateIsBattle((Item_LogicSkill_2Base.EIsBattle)(num2));
						((Item_LogicSkill_2)(this)).ApplyLockState();
						((Item_LogicSkill_2)(this)).SetValueText((((CNumericSkill)(conf)).UnlockValue), ((showValue ? ((byte)1) : ((byte)0))) != 0, ((preview ? ((byte)1) : ((byte)0))) != 0);
						((Item_LogicSkill_2)(this)).SetClickAreaActive((((byte)(1))) != 0);
						return;
					}
					IL_0113:
					num2 = num3;
					item_LogicSkill_ = item_LogicSkill_2;
					num = 0;
					continue;
				}
				bLock = curLogic < ((CNumericSkill)(conf)).UnlockValue;
				((Image)(((Item_LogicSkill_2Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CNumericSkill)(conf)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_LogicSkill_2Base)(this)).u_ComPlus_IconRectTransform)).gameObject)).SetActive((((((CNumericSkill)(conf)).PSkillLevel > ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
				UnityEngine.Debug.LogError(("是否是圆角" + isRoundedCorner));
				if (!isRoundedCorner)
				{
					item_LogicSkill_3 = this;
					num = 2;
				}
				else
				{
					item_LogicSkill_3 = this;
					num = 1;
				}
			}
		}

		public void SetInfoState(UnityAction<bool> onValueChange)
		{
			_onValueChange = onValueChange;
			((UnityEventBase)(((Button)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).onClick)).RemoveAllListeners();
			((Selectable)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).interactable = (((byte)(1))) != 0;
			((Item_LogicSkill_2)(this)).ApplyLockState();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 1;
				UnityAction<bool> unityAction = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						UnityAction<bool> onValueChange2 = _onValueChange;
						if (onValueChange2 == null)
						{
							unityAction = onValueChange2;
							num = 0;
						}
						else
						{
							unityAction = onValueChange2;
							num = 2;
						}
						break;
					}
					case 0:
						return;
					case 2:
						unityAction((byte)(1) != 0);
						return;
					}
				}
			})));
			((Item_LogicSkill_2)(this)).SetClickAreaActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void SetClickAreaActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		public void OnPointDownAddListener(System.Action action)
		{
			((UnityEventBase)(((Button)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 1;
				System.Action action2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					default:
					{
						System.Action action3 = action;
						if (action3 == null)
						{
							action2 = action3;
							num = 2;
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
			((UnityEventBase)(((Button)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).onClick)).RemoveAllListeners();
			((Selectable)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).interactable = (((byte)(0))) != 0;
			((Item_LogicSkill_2)(this)).ApplyLockState();
		}

		public void SetClickState(UnityAction<bool> onValueChange)
		{
			_onValueChange = onValueChange;
			((UnityEventBase)(((Button)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).onClick)).RemoveAllListeners();
			((Selectable)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).interactable = (((byte)(1))) != 0;
			((Item_LogicSkill_2)(this)).ApplyLockState();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 0;
				UnityAction<bool> unityAction = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					default:
					{
						UnityAction<bool> onValueChange2 = _onValueChange;
						if (onValueChange2 == null)
						{
							unityAction = onValueChange2;
							num = 1;
						}
						else
						{
							unityAction = onValueChange2;
							num = 2;
						}
						break;
					}
					case 2:
						unityAction((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
						return;
					}
				}
			})));
		}

		public void ActivateToggle()
		{
			int num = 2;
			UnityAction<bool> unityAction = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					unityAction((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
					return;
				}
				UnityAction<bool> onValueChange = _onValueChange;
				if (onValueChange == null)
				{
					unityAction = onValueChange;
					num = 0;
				}
				else
				{
					unityAction = onValueChange;
					num = 1;
				}
			}
		}

		public void SetValueText(int value, bool showValue, bool preview)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("<color=#04d156>{0}</color>"), (value));
					goto IL_0065;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = value.ToString();
					goto IL_0065;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).SetText((string)(obj), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((UIStateBinder)(((Item_LogicSkill_2Base)(this)).u_ComHasValue)).ApplyState(((showValue ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0065:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					continue;
				}
				TextMeshProUGUI textMeshProUGUI4 = ((Item_LogicSkill_2Base)(this)).u_ComTxt_ValueTextMeshProUGUI;
				if (!preview)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 2;
				}
			}
		}

		private void ApplyLockState()
		{
			((UIStateBinder)(((Item_LogicSkill_2Base)(this)).u_ComStates)).ApplyState(((bLock ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
