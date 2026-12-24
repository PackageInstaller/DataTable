namespace VGame.YIUI.Common
{
	public abstract class Item_ResourceBase : BaseComponent
	{
		public enum EPtFans
		{
			Pt,
			Fans
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_Resource";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Resource.prefab";

		public UIStateBinder u_ComPtFans { get; private set; }

		public UIButton u_ComBg_ResUIButton { get; private set; }

		public Image u_ComImg_ResIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBtn_AddRectTransform { get; private set; }

		public UIButton u_ComBtn_AddUIButton { get; private set; }

		public UIEventP0 u_EventAddCurrencyClick { get; private set; }

		protected UIEventHandleP0 u_EventAddCurrencyClickHandle { get; private set; }

		public UIEventP0 u_EventClickTipCall { get; private set; }

		protected UIEventHandleP0 u_EventClickTipCallHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ResourceBase)(this)).u_ComPtFans = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPtFans")));
			((Item_ResourceBase)(this)).u_ComBg_ResUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBg_ResUIButton")));
			((Item_ResourceBase)(this)).u_ComImg_ResIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ResIconImage")));
			((Item_ResourceBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_ResourceBase)(this)).u_ComBtn_AddRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_AddRectTransform")));
			((Item_ResourceBase)(this)).u_ComBtn_AddUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_AddUIButton")));
			((Item_ResourceBase)(this)).u_EventAddCurrencyClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventAddCurrencyClick")));
			((Item_ResourceBase)(this)).u_EventAddCurrencyClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ResourceBase)(this)).u_EventAddCurrencyClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventAddCurrencyClickAction))));
			((Item_ResourceBase)(this)).u_EventClickTipCall = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickTipCall")));
			((Item_ResourceBase)(this)).u_EventClickTipCallHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ResourceBase)(this)).u_EventClickTipCall)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickTipCallAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_ResourceBase)(this)).u_EventAddCurrencyClick)).Remove((UIEventHandleP0)(((Item_ResourceBase)(this)).u_EventAddCurrencyClickHandle));
			((UIEventP0)(((Item_ResourceBase)(this)).u_EventClickTipCall)).Remove((UIEventHandleP0)(((Item_ResourceBase)(this)).u_EventClickTipCallHandle));
		}

		protected virtual void OnEventAddCurrencyClickAction()
		{
		}

		protected virtual void OnEventClickTipCallAction()
		{
		}

		public virtual void ApplyStatePtFans(EPtFans stateEnum)
		{
			((UIStateBinder)(((Item_ResourceBase)(this)).u_ComPtFans)).ApplyState(((int)stateEnum));
		}
	}
}
