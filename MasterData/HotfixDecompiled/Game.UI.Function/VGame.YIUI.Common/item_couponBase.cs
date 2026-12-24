namespace VGame.YIUI.Common
{
	public abstract class item_couponBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "item_coupon";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/item_coupon.prefab";

		public RectTransform u_ComNomalBgRectTransform { get; private set; }

		public RectTransform u_ComSlectedBgRectTransform { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public TextMeshProUGUI u_ComNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComValueTextMeshProUGUI { get; private set; }

		public UIButton u_ComItem_couponUIButton { get; private set; }

		public UIEventP0 u_EventClickSelf { get; private set; }

		protected UIEventHandleP0 u_EventClickSelfHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((item_couponBase)(this)).u_ComNomalBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNomalBgRectTransform")));
			((item_couponBase)(this)).u_ComSlectedBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSlectedBgRectTransform")));
			((item_couponBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((item_couponBase)(this)).u_ComNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextMeshProUGUI")));
			((item_couponBase)(this)).u_ComValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComValueTextMeshProUGUI")));
			((item_couponBase)(this)).u_ComItem_couponUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_couponUIButton")));
			((item_couponBase)(this)).u_EventClickSelf = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSelf")));
			((item_couponBase)(this)).u_EventClickSelfHandle = (UIEventHandleP0)(((UIEventP0)(((item_couponBase)(this)).u_EventClickSelf)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSelfAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((item_couponBase)(this)).u_EventClickSelf)).Remove((UIEventHandleP0)(((item_couponBase)(this)).u_EventClickSelfHandle));
		}

		protected virtual void OnEventClickSelfAction()
		{
		}
	}
}
