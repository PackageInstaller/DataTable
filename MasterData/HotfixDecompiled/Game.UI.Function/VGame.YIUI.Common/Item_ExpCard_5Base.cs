namespace VGame.YIUI.Common
{
	public abstract class Item_ExpCard_5Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_ExpCard_5";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ExpCard_5.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public PressBtn u_ComPressBtnPressBtn { get; private set; }

		public Image u_ComPic_state_1Image { get; private set; }

		public Image u_ComPic_state_2Image { get; private set; }

		public Image u_ComPic_state_3Image { get; private set; }

		public RectTransform u_ComEmptyTextRectTransform { get; private set; }

		public RectTransform u_ComUIContentRectTransform { get; private set; }

		public RectTransform u_ComStateColorRectTransform { get; private set; }

		public RectTransform u_ComBg_LockRectTransform { get; private set; }

		public RectTransform u_ComBg_CardRectTransform { get; private set; }

		public RectTransform u_ComDarkRectTransform { get; private set; }

		public RectTransform u_ComHighlightRectTransform { get; private set; }

		public RectTransform u_ComHighlightSelectRectTransform { get; private set; }

		public RectTransform u_ComUpgradeRectTransform { get; private set; }

		public CEdgeDetect u_ComItem_ExpCard_5CEdgeDetect { get; private set; }

		public CanvasGroup u_ComItem_ExpCard_5CanvasGroup { get; private set; }

		public RectTransform u_ComNewRectTransform { get; private set; }

		public RectTransform u_ComReplaceRectTransform { get; private set; }

		public Animator u_ComItem_ExpCard_5Animator { get; private set; }

		public UIStateBinder u_ComItem_RefCardIcon_2UIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage_1 { get; private set; }

		public UIStateBinder u_ComCardStates { get; private set; }

		public UIStateBinder u_ComIsLock { get; private set; }

		public UIStateBinder u_ComCardRarity { get; private set; }

		public UIDataValueInt u_DataLvText { get; private set; }

		public UIDataValueString u_DataNameText { get; private set; }

		public Item_RefCardIcon_2 u_UIItem_RefCardIcon_2 { get; private set; }

		public UIEventP0 u_EventUnlock { get; private set; }

		protected UIEventHandleP0 u_EventUnlockHandle { get; private set; }

		public UIEventP0 u_EventShowTips { get; private set; }

		protected UIEventHandleP0 u_EventShowTipsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ExpCard_5Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_ExpCard_5Base)(this)).u_ComPressBtnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComPressBtnPressBtn")));
			((Item_ExpCard_5Base)(this)).u_ComPic_state_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_state_1Image")));
			((Item_ExpCard_5Base)(this)).u_ComPic_state_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_state_2Image")));
			((Item_ExpCard_5Base)(this)).u_ComPic_state_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_state_3Image")));
			((Item_ExpCard_5Base)(this)).u_ComEmptyTextRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyTextRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComUIContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUIContentRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComStateColorRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStateColorRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComBg_LockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_LockRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComBg_CardRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_CardRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComDarkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDarkRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComHighlightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHighlightRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComHighlightSelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHighlightSelectRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComUpgradeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUpgradeRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComItem_ExpCard_5CEdgeDetect = (CEdgeDetect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CEdgeDetect>((string)("u_ComItem_ExpCard_5CEdgeDetect")));
			((Item_ExpCard_5Base)(this)).u_ComItem_ExpCard_5CanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComItem_ExpCard_5CanvasGroup")));
			((Item_ExpCard_5Base)(this)).u_ComNewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNewRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComReplaceRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComReplaceRectTransform")));
			((Item_ExpCard_5Base)(this)).u_ComItem_ExpCard_5Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_ExpCard_5Animator")));
			((Item_ExpCard_5Base)(this)).u_ComItem_RefCardIcon_2UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_RefCardIcon_2UIStateBinder")));
			((Item_ExpCard_5Base)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_ExpCard_5Base)(this)).u_ComImg_IconImage_1 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage_1")));
			((Item_ExpCard_5Base)(this)).u_ComCardStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCardStates")));
			((Item_ExpCard_5Base)(this)).u_ComIsLock = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsLock")));
			((Item_ExpCard_5Base)(this)).u_ComCardRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCardRarity")));
			((Item_ExpCard_5Base)(this)).u_DataLvText = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataLvText")));
			((Item_ExpCard_5Base)(this)).u_DataNameText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataNameText")));
			((Item_ExpCard_5Base)(this)).u_EventUnlock = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUnlock")));
			((Item_ExpCard_5Base)(this)).u_EventUnlockHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ExpCard_5Base)(this)).u_EventUnlock)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUnlockAction))));
			((Item_ExpCard_5Base)(this)).u_EventShowTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventShowTips")));
			((Item_ExpCard_5Base)(this)).u_EventShowTipsHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ExpCard_5Base)(this)).u_EventShowTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventShowTipsAction))));
			((Item_ExpCard_5Base)(this)).u_UIItem_RefCardIcon_2 = (Item_RefCardIcon_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_RefCardIcon_2>((string)("Item_RefCardIcon_2")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_ExpCard_5Base)(this)).u_EventUnlock)).Remove((UIEventHandleP0)(((Item_ExpCard_5Base)(this)).u_EventUnlockHandle));
			((UIEventP0)(((Item_ExpCard_5Base)(this)).u_EventShowTips)).Remove((UIEventHandleP0)(((Item_ExpCard_5Base)(this)).u_EventShowTipsHandle));
		}

		protected virtual void OnEventUnlockAction()
		{
		}

		protected virtual void OnEventShowTipsAction()
		{
		}
	}
}
