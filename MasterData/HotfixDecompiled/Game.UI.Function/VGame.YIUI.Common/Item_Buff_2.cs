namespace VGame.YIUI.Common
{
	public sealed class Item_Buff_2 : Item_Buff_2Base, IUIElement<Item_Buff_2Data>
	{
		private Item_Buff_2Data item_BuffData;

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

		public void OnPointUpAddListener(UnityAction action)
		{
			((UnityEventBase)(((PressBtn)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).OnPointUp)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).OnPointUp)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 0;
				UnityAction unityAction = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).gameObject)).SetActive((((byte)(0))) != 0);
						UnityAction unityAction2 = action;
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
						break;
					}
					case 2:
						return;
					case 1:
						unityAction();
						return;
					}
				}
			})));
		}

		public void OnPointDownAddListener(Action<RectTransform, string, string> action)
		{
			((UnityEventBase)(((PressBtn)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).OnPointDown)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).OnPointDown)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 1;
				Action<RectTransform, string, string> action2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return;
					case 0:
					{
						((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).gameObject)).SetActive((((byte)(1))) != 0);
						Action<RectTransform, string, string> action3 = action;
						if (action3 == null)
						{
							action2 = action3;
							num = 3;
						}
						else
						{
							action2 = action3;
							num = 2;
						}
						break;
					}
					default:
						if (item_BuffData.state == (1))
						{
							return;
						}
						num = 0;
						break;
					case 2:
						action2(OwnerRectTransform, item_BuffData.name, item_BuffData.desc);
						return;
					}
				}
			})));
		}

		public void SetData(Item_Buff_2Data item_BuffData, int idx)
		{
			int num = 2;
			EBuffValueState valueState = default;
			BuffViewInfo buffViewInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComTxt_num_1TextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 4:
					((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComTxt_num_1TextMeshProUGUI)).gameObject)).SetActive((((valueState == (EBuffValueState)(0)) ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((Item_Buff_2Base)(this)).u_ComTxt_num_1TextMeshProUGUI)).SetText((string)(buffViewInfo.value_int.ToString()), (((byte)(1))) != 0);
					return;
				default:
					this.item_BuffData = item_BuffData;
					((UIStateBinder)(((Item_Buff_2Base)(this)).u_ComColor)).ApplyState(((item_BuffData.isEnemy ? ((byte)1) : ((byte)0))) != 0);
					((UIStateBinder)(((Item_Buff_2Base)(this)).u_ComState)).ApplyState((item_BuffData.state));
					if (item_BuffData.state != (1))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					buffViewInfo = item_BuffData.buffViewInfo;
					_ = buffViewInfo.viewState;
					valueState = buffViewInfo.valueState;
					((ETTask)(((Image)(((Item_Buff_2Base)(this)).u_ComImg_BuffImage)).SetImageSpriteByIconStr((string)(item_BuffData.Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					switch (item_BuffData.buffViewType)
					{
					case EBuffViewType.Normal:
						num = 1;
						break;
					case EBuffViewType.Percent:
						num = 3;
						break;
					case EBuffViewType.Num:
						num = 4;
						break;
					default:
						return;
					}
					break;
				case 3:
					((GameObject)(((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComTxt_num_1TextMeshProUGUI)).gameObject)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
			}
		}

		public void RemoveAllListeners()
		{
			((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).gameObject)).SetActive((((byte)(0))) != 0);
			((UnityEventBase)(((PressBtn)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).OnPointUp)).RemoveAllListeners();
			((UnityEventBase)(((PressBtn)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).OnPointDown)).RemoveAllListeners();
		}

		public void SetData(string Icon)
		{
			((ETTask)(((Image)(((Item_Buff_2Base)(this)).u_ComImg_BuffImage)).SetImageSpriteByIconStr((string)(Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
		}
	}
}
