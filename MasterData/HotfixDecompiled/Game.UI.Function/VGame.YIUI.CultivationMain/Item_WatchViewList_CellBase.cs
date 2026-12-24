namespace VGame.YIUI.CultivationMain
{
	public abstract class Item_WatchViewList_CellBase : BaseComponent
	{
		public const string PkgName = "CultivationMain";

		public const string ResName = "Item_WatchViewList_Cell";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/Items/Item_WatchViewList_Cell.prefab";

		public UIButton u_ComNode_SelectWatchUIButton { get; private set; }

		public RectTransform u_ComNomalRectTransform { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComDateLogo_3RectTransform { get; private set; }

		public RectTransform u_ComSingleInquiryRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_InquiryNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_InquiryTimeLimitTextMeshProUGUI { get; private set; }

		public RectTransform u_ComMercenaryRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_MercenaryTextMeshProUGUI { get; private set; }

		public RectTransform u_ComGreyRectTransform { get; private set; }

		public RectTransform u_ComBanRectTransform { get; private set; }

		public RectTransform u_ComSelectRectTransform { get; private set; }

		public UIEventP0 u_EventOnClick { get; private set; }

		protected UIEventHandleP0 u_EventOnClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_WatchViewList_CellBase)(this)).u_ComNode_SelectWatchUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComNode_SelectWatchUIButton")));
			((Item_WatchViewList_CellBase)(this)).u_ComNomalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNomalRectTransform")));
			((Item_WatchViewList_CellBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((Item_WatchViewList_CellBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_WatchViewList_CellBase)(this)).u_ComDateLogo_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDateLogo_3RectTransform")));
			((Item_WatchViewList_CellBase)(this)).u_ComSingleInquiryRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSingleInquiryRectTransform")));
			((Item_WatchViewList_CellBase)(this)).u_ComTxt_InquiryNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InquiryNameTextMeshProUGUI")));
			((Item_WatchViewList_CellBase)(this)).u_ComTxt_InquiryTimeLimitTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InquiryTimeLimitTextMeshProUGUI")));
			((Item_WatchViewList_CellBase)(this)).u_ComMercenaryRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMercenaryRectTransform")));
			((Item_WatchViewList_CellBase)(this)).u_ComTxt_MercenaryTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MercenaryTextMeshProUGUI")));
			((Item_WatchViewList_CellBase)(this)).u_ComGreyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGreyRectTransform")));
			((Item_WatchViewList_CellBase)(this)).u_ComBanRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBanRectTransform")));
			((Item_WatchViewList_CellBase)(this)).u_ComSelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectRectTransform")));
			((Item_WatchViewList_CellBase)(this)).u_EventOnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnClick")));
			((Item_WatchViewList_CellBase)(this)).u_EventOnClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_WatchViewList_CellBase)(this)).u_EventOnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_WatchViewList_CellBase)(this)).u_EventOnClick)).Remove((UIEventHandleP0)(((Item_WatchViewList_CellBase)(this)).u_EventOnClickHandle));
		}

		protected virtual void OnEventOnClickAction()
		{
		}
	}
}
