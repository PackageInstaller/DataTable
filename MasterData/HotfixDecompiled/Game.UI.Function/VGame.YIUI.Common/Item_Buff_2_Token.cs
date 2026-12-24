namespace VGame.YIUI.Common
{
	public sealed class Item_Buff_2_Token : Item_Buff_2Base, IUIElement<Item_TokenData>
	{
		private Item_TokenData item_BuffData;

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
						((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComImg_SelectFrameImage)).gameObject)).SetActive((((byte)(0))) != 0);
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
						((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComImg_SelectFrameImage)).gameObject)).SetActive((((byte)(1))) != 0);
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

		public unsafe void SetData(Item_TokenData data, int idx)
		{
			int num = 1;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ETTask)(((Image)(((Item_Buff_2Base)(this)).u_ComImg_BuffImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((UIStateBinder)(((Item_Buff_2Base)(this)).u_ComColor)).ApplyState(((item_BuffData.isEnemy ? ((byte)1) : ((byte)0))) != 0);
					num = ((item_BuffData.state == 2) ? 3 : 0);
					continue;
				case 3:
					UnityEngine.ColorUtility.TryParseHtmlString((string)(data.color), out color);
					((Graphic)(((Item_Buff_2Base)(this)).u_ComImg_RarityProceduralImage)).color = (color);
					((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComTxt_num_1TextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComTxt_num_1TextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((Item_Buff_2Base)(this)).u_ComTxt_num_1TextMeshProUGUI)).SetText((string)(data.num.ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				item_BuffData = data;
				((UIStateBinder)(((Item_Buff_2Base)(this)).u_ComState)).ApplyState((data.state));
				if (data.state == ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return;
				}
				num = 2;
			}
		}

		public void RemoveAllListeners()
		{
			((GameObject)(((UnityEngine.Component)(((Item_Buff_2Base)(this)).u_ComImg_SelectFrameImage)).gameObject)).SetActive((((byte)(0))) != 0);
			((UnityEventBase)(((PressBtn)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).OnPointUp)).RemoveAllListeners();
			((UnityEventBase)(((PressBtn)(((Item_Buff_2Base)(this)).u_ComPressBtnPressBtn)).OnPointDown)).RemoveAllListeners();
		}
	}
}
