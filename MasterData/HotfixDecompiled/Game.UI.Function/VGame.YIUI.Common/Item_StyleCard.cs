namespace VGame.YIUI.Common
{
	public sealed class Item_StyleCard : Item_StyleCardBase
	{
		private string _name;

		private string _desc;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((ETTask)(((Animator)(((Item_StyleCardBase)(this)).u_ComItem_StyleCardAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).Coroutine();
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void RefreshData(int characterId, int styleId)
		{
			int num = 0;
			CCharacterStyle cCharacterStyle = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((characterId), (styleId));
					if (cCharacterStyle == null)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((Image)(((Item_StyleCardBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(cCharacterStyle)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((ETTask)(((Image)(((Item_StyleCardBase)(this)).u_ComImg_IconShadowImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(cCharacterStyle)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					_name = ((CCharacterStyle)(cCharacterStyle)).Name;
					_desc = ((CCharacterStyle)(cCharacterStyle)).Desc;
					((TMP_Text)(((Item_StyleCardBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CCharacterStyle)(cCharacterStyle)).Name);
					return;
				}
				num = 1;
			}
		}

		public void OnPointUpAddListener(UnityAction action)
		{
			((UnityEventBase)(((PressBtn)(((Item_StyleCardBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_StyleCardBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).AddListener((UnityAction)(action));
		}

		public void OnPointDownAddListener(Action<RectTransform, string, string> action)
		{
			((UnityEventBase)(((PressBtn)(((Item_StyleCardBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_StyleCardBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).AddListener((UnityAction)((UnityAction)(() =>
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
						action2(OwnerRectTransform, _name, _desc);
						return;
					}
				}
			})));
		}
	}
}
