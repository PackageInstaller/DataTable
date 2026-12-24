namespace VGame.YIUI.Common
{
	public abstract class Item_ExpCardItem_2Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_ExpCardItem_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ExpCardItem_2.prefab";

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Image u_ComImg_ItemImage { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public Animator u_ComItem_CommonItem_2Animator { get; private set; }

		public Image u_ComImg_Icon_1Image { get; private set; }

		public Image u_ComImg_Icon_2Image { get; private set; }

		public Image u_ComImg_Icon_3Image { get; private set; }

		public UIStateBinder u_ComItemRarity { get; private set; }

		public UIDataValueInt u_DataLevel { get; private set; }

		public Pnl_EXPTips u_UIPnl_EXPTips { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		public UIEventP0 u_EventShowTips { get; private set; }

		protected UIEventHandleP0 u_EventShowTipsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ExpCardItem_2Base)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_ExpCardItem_2Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_ExpCardItem_2Base)(this)).u_ComImg_ItemImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemImage")));
			((Item_ExpCardItem_2Base)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((Item_ExpCardItem_2Base)(this)).u_ComItem_CommonItem_2Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_CommonItem_2Animator")));
			((Item_ExpCardItem_2Base)(this)).u_ComImg_Icon_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Icon_1Image")));
			((Item_ExpCardItem_2Base)(this)).u_ComImg_Icon_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Icon_2Image")));
			((Item_ExpCardItem_2Base)(this)).u_ComImg_Icon_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Icon_3Image")));
			((Item_ExpCardItem_2Base)(this)).u_ComItemRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemRarity")));
			((Item_ExpCardItem_2Base)(this)).u_DataLevel = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataLevel")));
			((Item_ExpCardItem_2Base)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((Item_ExpCardItem_2Base)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ExpCardItem_2Base)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
			((Item_ExpCardItem_2Base)(this)).u_EventShowTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventShowTips")));
			((Item_ExpCardItem_2Base)(this)).u_EventShowTipsHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ExpCardItem_2Base)(this)).u_EventShowTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventShowTipsAction))));
			((Item_ExpCardItem_2Base)(this)).u_UIPnl_EXPTips = (Pnl_EXPTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Pnl_EXPTips>((string)("Pnl_EXPTips")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_ExpCardItem_2Base)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((Item_ExpCardItem_2Base)(this)).u_EventSelectHandle));
			((UIEventP0)(((Item_ExpCardItem_2Base)(this)).u_EventShowTips)).Remove((UIEventHandleP0)(((Item_ExpCardItem_2Base)(this)).u_EventShowTipsHandle));
		}

		protected virtual void OnEventSelectAction()
		{
		}

		protected virtual void OnEventShowTipsAction()
		{
		}
	}
}
