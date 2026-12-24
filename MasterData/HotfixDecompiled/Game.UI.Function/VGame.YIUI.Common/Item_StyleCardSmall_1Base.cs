namespace VGame.YIUI.Common
{
	public abstract class Item_StyleCardSmall_1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_StyleCardSmall_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_StyleCardSmall_1.prefab";

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComImg_IconShadowImage { get; private set; }

		public Animator u_ComItem_StyleCardAnimator { get; private set; }

		public RectTransform u_ComSelectRectTransform { get; private set; }

		public RectTransform u_ComLockedRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_lockTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StyleCardSmall_1Base)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_StyleCardSmall_1Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_StyleCardSmall_1Base)(this)).u_ComImg_IconShadowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconShadowImage")));
			((Item_StyleCardSmall_1Base)(this)).u_ComItem_StyleCardAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_StyleCardAnimator")));
			((Item_StyleCardSmall_1Base)(this)).u_ComSelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectRectTransform")));
			((Item_StyleCardSmall_1Base)(this)).u_ComLockedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockedRectTransform")));
			((Item_StyleCardSmall_1Base)(this)).u_ComTxt_lockTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_lockTextMeshProUGUI")));
			((Item_StyleCardSmall_1Base)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_StyleCardSmall_1Base)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_StyleCardSmall_1Base)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_StyleCardSmall_1Base)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_StyleCardSmall_1Base)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
