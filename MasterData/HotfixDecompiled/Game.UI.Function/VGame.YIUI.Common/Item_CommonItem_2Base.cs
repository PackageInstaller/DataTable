namespace VGame.YIUI.Common
{
	public abstract class Item_CommonItem_2Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CommonItem_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CommonItem_2.prefab";

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Image u_ComImg_ItemImage { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public Animator u_ComItem_CommonItem_2Animator { get; private set; }

		public UIStateBinder u_ComItemRarity { get; private set; }

		public UIStateBinder u_ComIsUnknown { get; private set; }

		public Pnl_EXPTips u_UIPnl_EXPTips { get; private set; }

		public UIEventP0 u_EventLongPress { get; private set; }

		protected UIEventHandleP0 u_EventLongPressHandle { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CommonItem_2Base)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_CommonItem_2Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_CommonItem_2Base)(this)).u_ComImg_ItemImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemImage")));
			((Item_CommonItem_2Base)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((Item_CommonItem_2Base)(this)).u_ComItem_CommonItem_2Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_CommonItem_2Animator")));
			((Item_CommonItem_2Base)(this)).u_ComItemRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemRarity")));
			((Item_CommonItem_2Base)(this)).u_ComIsUnknown = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsUnknown")));
			((Item_CommonItem_2Base)(this)).u_EventLongPress = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventLongPress")));
			((Item_CommonItem_2Base)(this)).u_EventLongPressHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CommonItem_2Base)(this)).u_EventLongPress)).Add((UIEventDelegate)(new UIEventDelegate(OnEventLongPressAction))));
			((Item_CommonItem_2Base)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((Item_CommonItem_2Base)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CommonItem_2Base)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
			((Item_CommonItem_2Base)(this)).u_UIPnl_EXPTips = (Pnl_EXPTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Pnl_EXPTips>((string)("Pnl_EXPTips")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_CommonItem_2Base)(this)).u_EventLongPress)).Remove((UIEventHandleP0)(((Item_CommonItem_2Base)(this)).u_EventLongPressHandle));
			((UIEventP0)(((Item_CommonItem_2Base)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((Item_CommonItem_2Base)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventLongPressAction()
		{
		}

		protected virtual void OnEventSelectAction()
		{
		}
	}
}
