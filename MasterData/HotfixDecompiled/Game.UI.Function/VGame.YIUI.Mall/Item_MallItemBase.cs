namespace VGame.YIUI.Mall
{
	public abstract class Item_MallItemBase : BaseComponent
	{
		public const string PkgName = "Mall";

		public const string ResName = "Item_MallItem";

		public const string ResLoadPath = "VGameUI/Mall/Prefabs/DependentRes/Item_MallItem.prefab";

		public Image u_ComImg_ItemImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_PriceTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DescTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LimitTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPriceGroupRectTransform { get; private set; }

		public Animator u_ComItem_MallItemAnimator { get; private set; }

		public UIStateBinder u_ComItemRarity { get; private set; }

		public UIStateBinder u_ComItemStates { get; private set; }

		public UIStateBinder u_ComCurrency { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_MallItemBase)(this)).u_ComImg_ItemImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemImage")));
			((Item_MallItemBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_MallItemBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_MallItemBase)(this)).u_ComTxt_PriceTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PriceTextMeshProUGUI")));
			((Item_MallItemBase)(this)).u_ComTxt_DescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DescTextMeshProUGUI")));
			((Item_MallItemBase)(this)).u_ComTxt_LimitTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LimitTextMeshProUGUI")));
			((Item_MallItemBase)(this)).u_ComPriceGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPriceGroupRectTransform")));
			((Item_MallItemBase)(this)).u_ComItem_MallItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_MallItemAnimator")));
			((Item_MallItemBase)(this)).u_ComItemRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemRarity")));
			((Item_MallItemBase)(this)).u_ComItemStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemStates")));
			((Item_MallItemBase)(this)).u_ComCurrency = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCurrency")));
			((Item_MallItemBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_MallItemBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_MallItemBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_MallItemBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_MallItemBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
