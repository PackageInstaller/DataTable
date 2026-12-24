namespace VGame.YIUI.Common
{
	public sealed class Item_StyleCard_Small : Item_StyleCard_SmallBase, IUIElement<Item_StyleData>
	{
		private string _name;

		private string _desc;

		private CCharacterStyle styleCfg;

		public int StyleID;

		protected override void Initialize()
		{
			((UnityEventBase)(((Button)(((Item_StyleCard_SmallBase)(this)).u_ComLockTipsBtnUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_StyleCard_SmallBase)(this)).u_ComLockTipsBtnUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickLockTips)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((ETTask)(((Animator)(((Item_StyleCard_SmallBase)(this)).u_ComItem_StyleCardAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).Coroutine();
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void RefreshData(int characterId, int styleId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(((Item_StyleCard_SmallBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CCharacterStyle)(styleCfg)).Name);
					((GameObject)(((UnityEngine.Component)(((Item_StyleCard_SmallBase)(this)).u_ComLockedRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_StyleCard_SmallBase)(this)).u_ComTxt_lockTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_StyleCard_SmallBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_StyleCard_SmallBase)(this)).u_ComImg_IconShadowImage)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				default:
					StyleID = styleId;
					styleCfg = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((characterId), (styleId));
					num = ((styleId >= 0) ? 2 : 0);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_StyleCard_SmallBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_StyleCard_SmallBase)(this)).u_ComImg_IconShadowImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((Image)(((Item_StyleCard_SmallBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(styleCfg)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((ETTask)(((Image)(((Item_StyleCard_SmallBase)(this)).u_ComImg_IconShadowImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(styleCfg)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((GameObject)(((UnityEngine.Component)(((Item_StyleCard_SmallBase)(this)).u_ComTxt_lockTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					_name = ((CCharacterStyle)(styleCfg)).Name;
					_desc = ((CCharacterStyle)(styleCfg)).Desc;
					((TMP_Text)(((Item_StyleCard_SmallBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CCharacterStyle)(styleCfg)).Name);
					return;
				}
			}
		}

		public void SetPressButtonActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((Item_StyleCard_SmallBase)(this)).u_ComPressBtnPressBtn)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		public void OnPointUpAddListener(UnityAction action)
		{
			((UnityEventBase)(((PressBtn)(((Item_StyleCard_SmallBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_StyleCard_SmallBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).AddListener((UnityAction)(action));
		}

		public void OnPointDownAddListener(Action<RectTransform, string, string> action)
		{
			((UnityEventBase)(((PressBtn)(((Item_StyleCard_SmallBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_StyleCard_SmallBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 0;
				Action<RectTransform, string, string> action2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					default:
					{
						Action<RectTransform, string, string> action3 = action;
						if (action3 == null)
						{
							action2 = action3;
							num = 1;
						}
						else
						{
							action2 = action3;
							num = 2;
						}
						break;
					}
					case 2:
						action2(OwnerRectTransform, _name, _desc);
						return;
					}
				}
			})));
		}

		public void SetSelectState(bool selected)
		{
			((GameObject)(((UnityEngine.Component)(((Item_StyleCard_SmallBase)(this)).u_ComSelectRectTransform)).gameObject)).Active(((selected ? ((byte)1) : ((byte)0))) != 0);
		}

		public void OnClickLockTips()
		{
			int num = 0;
			int num2 = 0;
			TraceRt.ViewEnter((280364489));
			UIHelper.ShowTips((string)("暂未开放，敬请期待"), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}

		public void SetData(Item_StyleData data, int idx)
		{
			CCharacterStyle cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((data.characterId), (data.styleId));
			((ETTask)(((Image)(((Item_StyleCard_SmallBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(cCharacterStyle)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
			((ETTask)(((Image)(((Item_StyleCard_SmallBase)(this)).u_ComImg_IconShadowImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(cCharacterStyle)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
			StyleID = data.styleId;
			styleCfg = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((data.characterId), (data.styleId));
			_name = ((CCharacterStyle)(styleCfg)).Name;
			_desc = ((CCharacterStyle)(styleCfg)).Desc;
			((TMP_Text)(((Item_StyleCard_SmallBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CCharacterStyle)(styleCfg)).Name);
		}

		public void OnPointUpAddListener(Action<int> action)
		{
			((UnityEventBase)(((PressBtn)(((Item_StyleCard_SmallBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_StyleCard_SmallBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 1;
				Action<int> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						Action<int> action3 = action;
						if (action3 == null)
						{
							action2 = action3;
							num = 0;
						}
						else
						{
							action2 = action3;
							num = 2;
						}
						break;
					}
					case 0:
						return;
					case 2:
						action2(((CCharacterStyle)(styleCfg)).StyleID);
						return;
					}
				}
			})));
		}

		public void OnPointDownAddListener(Action<Item_StyleCard_Small> action)
		{
			((UnityEventBase)(((PressBtn)(((Item_StyleCard_SmallBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_StyleCard_SmallBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 1;
				Action<Item_StyleCard_Small> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						Action<Item_StyleCard_Small> action3 = action;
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
					case 2:
						return;
					case 0:
						action2(this);
						return;
					}
				}
			})));
		}
	}
}
