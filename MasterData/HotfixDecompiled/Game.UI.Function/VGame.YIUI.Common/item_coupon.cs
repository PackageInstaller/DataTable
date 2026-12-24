namespace VGame.YIUI.Common
{
	public sealed class item_coupon : item_couponBase, IUIBasePoolable
	{
		private int _itemId;

		private bool _selected;

		private Action<int> _action;

		protected override void OnEventClickSelfAction()
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(_itemId);
					return;
				}
				Action<int> action2 = _action;
				if (action2 == null)
				{
					action = action2;
					num = 2;
				}
				else
				{
					action = action2;
					num = 0;
				}
			}
		}

		public void UpdateCharaInfo(int itemId, string name, string icon, int value, Action<int> action)
		{
			_itemId = itemId;
			_action = action;
			((TMP_Text)(((item_couponBase)(this)).u_ComNameTextMeshProUGUI)).text = (string)(name);
			((ETTask)(((Image)(((item_couponBase)(this)).u_ComIconImage)).SetImageSpriteByIconStr((string)(icon), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
			((TMP_Text)(((item_couponBase)(this)).u_ComValueTextMeshProUGUI)).text = (string)(value.ToString());
		}

		public void UpdateSelectInfo(int itemId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_itemId != itemId) ? 2 : 0);
					break;
				case 0:
					((item_coupon)(this)).OnSetSelectedState();
					return;
				case 2:
					((item_coupon)(this)).OnSetNormalState();
					return;
				}
			}
		}

		private void OnSetNormalState()
		{
			_selected = (byte)(0) != 0;
			((GameObject)(((UnityEngine.Component)(((item_couponBase)(this)).u_ComNomalBgRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((item_couponBase)(this)).u_ComSlectedBgRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void OnSetSelectedState()
		{
			_selected = (byte)(1) != 0;
			((GameObject)(((UnityEngine.Component)(((item_couponBase)(this)).u_ComNomalBgRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((item_couponBase)(this)).u_ComSlectedBgRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
		}

		public void OnRelease()
		{
		}
	}
}
