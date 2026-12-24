namespace VGame.YIUI.Common
{
	public sealed class Item_Resource : Item_ResourceBase, IUIBasePoolable
	{
		private int _itemId;

		private Action<int> _addCallback;

		private Action<RectTransform, string, string> _clickTipAction;

		private CItemConf _data;

		protected override void OnEventAddCurrencyClickAction()
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(_itemId);
					return;
				}
				Action<int> addCallback = _addCallback;
				if (addCallback == null)
				{
					action = addCallback;
					num = 0;
				}
				else
				{
					action = addCallback;
					num = 2;
				}
			}
		}

		protected override void OnEventClickTipCallAction()
		{
			int num = 3;
			Action<RectTransform, string, string> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data != null)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					return;
				case 1:
					action(OwnerRectTransform, ((CItemConf)(_data)).Name, ((CItemConf)(_data)).Desc);
					return;
				case 0:
				{
					Action<RectTransform, string, string> clickTipAction = _clickTipAction;
					if (clickTipAction == null)
					{
						action = clickTipAction;
						num = 2;
					}
					else
					{
						action = clickTipAction;
						num = 1;
					}
					break;
				}
				}
			}
		}

		public void UpdateCurrencyInfo(int itemId, int num, bool showAdd, Action<int> addCallback = null, Action<RectTransform, string, string> clickTipAction = null)
		{
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 4:
					((ETTask)(((Image)(((Item_ResourceBase)(this)).u_ComImg_ResIconImage)).SetImageSpriteByIconStr((string)(((CItemConf)(_data)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((TMP_Text)(((Item_ResourceBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(num.ToString());
					if (!showAdd)
					{
						num2 = 0;
						break;
					}
					goto IL_00a8;
				case 3:
					Log.Error((string)(ZString.Format((string)("Item{0}不存在"), (itemId))));
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_ResourceBase)(this)).u_ComBtn_AddRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00a8;
				default:
					_itemId = itemId;
					_data = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((itemId));
					num2 = ((_data == null) ? 3 : 4);
					break;
				case 1:
					{
						_addCallback = addCallback;
						_clickTipAction = clickTipAction;
						return;
					}
					IL_00a8:
					num2 = 1;
					break;
				}
			}
		}

		public void OnRelease()
		{
			_addCallback = null;
		}
	}
}
