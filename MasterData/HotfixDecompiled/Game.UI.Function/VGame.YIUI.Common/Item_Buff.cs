namespace VGame.YIUI.Common
{
	public sealed class Item_Buff : Item_BuffBase, IUIElement<Item_BuffData>
	{
		private Item_BuffData item_BuffData;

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
			((UnityEventBase)(((PressBtn)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).AddListener((UnityAction)(action));
		}

		public void OnPointDownAddListener(Action<RectTransform, string, string> action)
		{
			((UnityEventBase)(((PressBtn)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 0;
				Action<RectTransform, string, string> action2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					default:
					{
						Action<RectTransform, string, string> action3 = action;
						if (action3 == null)
						{
							action2 = action3;
							num = 2;
						}
						else
						{
							action2 = action3;
							num = 1;
						}
						break;
					}
					case 1:
						action2(OwnerRectTransform, item_BuffData.name, item_BuffData.desc);
						return;
					}
				}
			})));
		}

		public void SetData(Item_BuffData item_BuffData, int idx)
		{
			int num = 2;
			EBuffValueState valueState = default;
			BuffViewInfo buffViewInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComTxt_numTextMeshProUGUI)).gameObject)).SetActive((((valueState == (EBuffValueState)(0)) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComBuffFPValueImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((TMP_Text)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComTxt_numTextMeshProUGUI)).SetText((string)(buffViewInfo.value_int.ToString()), (((byte)(1))) != 0);
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComTxt_numTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComBuffFPValueImage)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
					((GameObject)(((GameObject)(((UnityEngine.Component)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComTxt_numTextMeshProUGUI)).gameObject)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComBuffFPValueImage)).gameObject)).SetActive((((buffViewInfo.valueState == (EBuffValueState)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((Image)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComBuffFPValueImage)).fillAmount = ((float)(buffViewInfo.value_fp));
					return;
				}
				buffViewInfo = item_BuffData.buffViewInfo;
				EBuffViewState viewState = buffViewInfo.viewState;
				valueState = buffViewInfo.valueState;
				((ETTask)(((Image)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComPic_buffImage)).SetImageSpriteByIconStr((string)(item_BuffData.Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
				((GameObject)(((UnityEngine.Component)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComCoverImage)).gameObject)).SetActive((((viewState == (EBuffViewState)ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
				switch (item_BuffData.buffViewType)
				{
				case EBuffViewType.Num:
					num = 0;
					break;
				default:
					return;
				case EBuffViewType.Normal:
					num = 1;
					break;
				case EBuffViewType.Percent:
					num = 3;
					break;
				}
			}
		}

		public void RemoveAllListeners()
		{
			((UnityEventBase)(((PressBtn)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).RemoveAllListeners();
			((UnityEventBase)(((PressBtn)(((VGame.YIUI.Common.Item_BuffBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).RemoveAllListeners();
		}
	}
}
