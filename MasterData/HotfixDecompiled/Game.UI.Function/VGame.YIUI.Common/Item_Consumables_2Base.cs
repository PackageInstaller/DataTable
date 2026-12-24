namespace VGame.YIUI.Common
{
	public abstract class Item_Consumables_2Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Consumables_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Consumables_2.prefab";

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_1 { get; private set; }

		public UIButton u_ComBtn_MinusYIUIButton { get; private set; }

		public UIButton u_ComBtn_AddYIUIButton { get; private set; }

		public Image u_ComImg_WarningImage { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CommonItem_1YIUIPrefabSlot { get; private set; }

		public UIDataValueInt u_DataTargetNum { get; private set; }

		public Item_CommonItem_1 u_UISlot_CommonItem_1 { get; private set; }

		public UIEventP0 u_EventAdd { get; private set; }

		protected UIEventHandleP0 u_EventAddHandle { get; private set; }

		public UIEventP0 u_EventMinus { get; private set; }

		protected UIEventHandleP0 u_EventMinusHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Consumables_2Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Consumables_2Base)(this)).u_ComTxt_NumTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_1")));
			((Item_Consumables_2Base)(this)).u_ComBtn_MinusYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_MinusYIUIButton")));
			((Item_Consumables_2Base)(this)).u_ComBtn_AddYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_AddYIUIButton")));
			((Item_Consumables_2Base)(this)).u_ComImg_WarningImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_WarningImage")));
			((Item_Consumables_2Base)(this)).u_ComSlot_CommonItem_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CommonItem_1YIUIPrefabSlot")));
			((Item_Consumables_2Base)(this)).u_DataTargetNum = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataTargetNum")));
			((Item_Consumables_2Base)(this)).u_EventAdd = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventAdd")));
			((Item_Consumables_2Base)(this)).u_EventAddHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Consumables_2Base)(this)).u_EventAdd)).Add((UIEventDelegate)(new UIEventDelegate(OnEventAddAction))));
			((Item_Consumables_2Base)(this)).u_EventMinus = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventMinus")));
			((Item_Consumables_2Base)(this)).u_EventMinusHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Consumables_2Base)(this)).u_EventMinus)).Add((UIEventDelegate)(new UIEventDelegate(OnEventMinusAction))));
			((Item_Consumables_2Base)(this)).u_UISlot_CommonItem_1 = (Item_CommonItem_1)(YIUIFactory.InstantiateResetToFullScreen<Item_CommonItem_1>((RectTransform)(((Item_Consumables_2Base)(this)).u_ComSlot_CommonItem_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISlot_CommonItem_1"), (UIBase)(((Item_Consumables_2Base)(this)).u_UISlot_CommonItem_1));
			((Item_Consumables_2Base)(this)).u_ComSlot_CommonItem_1YIUIPrefabSlot.rumTimeChildUIBase = ((Item_Consumables_2Base)(this)).u_UISlot_CommonItem_1;
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Consumables_2Base)(this)).u_EventAdd)).Remove((UIEventHandleP0)(((Item_Consumables_2Base)(this)).u_EventAddHandle));
			((UIEventP0)(((Item_Consumables_2Base)(this)).u_EventMinus)).Remove((UIEventHandleP0)(((Item_Consumables_2Base)(this)).u_EventMinusHandle));
		}

		protected virtual void OnEventAddAction()
		{
		}

		protected virtual void OnEventMinusAction()
		{
		}
	}
}
