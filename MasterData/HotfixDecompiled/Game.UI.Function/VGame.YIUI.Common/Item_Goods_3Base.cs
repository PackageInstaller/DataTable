namespace VGame.YIUI.Common
{
	public abstract class Item_Goods_3Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Goods_3";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Goods_3.prefab";

		public Image u_ComIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumRectTransform { get; private set; }

		public Image u_ComImg_WarningImage { get; private set; }

		public Image u_ComImgSlectedImage { get; private set; }

		public UIButton u_ComClickableButton { get; private set; }

		public UIEventP0 u_EventClickable { get; private set; }

		protected UIEventHandleP0 u_EventClickableHandle { get; private set; }

		public UIEventP0 u_EventLongPress { get; private set; }

		protected UIEventHandleP0 u_EventLongPressHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Goods_3Base)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((Item_Goods_3Base)(this)).u_ComTxt_NumRectTransform = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumRectTransform")));
			((Item_Goods_3Base)(this)).u_ComImg_WarningImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_WarningImage")));
			((Item_Goods_3Base)(this)).u_ComImgSlectedImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImgSlectedImage")));
			((Item_Goods_3Base)(this)).u_ComClickableButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickableButton")));
			((Item_Goods_3Base)(this)).u_EventClickable = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickable")));
			((Item_Goods_3Base)(this)).u_EventClickableHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Goods_3Base)(this)).u_EventClickable)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickableAction))));
			((Item_Goods_3Base)(this)).u_EventLongPress = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventLongPress")));
			((Item_Goods_3Base)(this)).u_EventLongPressHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Goods_3Base)(this)).u_EventLongPress)).Add((UIEventDelegate)(new UIEventDelegate(OnEventLongPressAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Goods_3Base)(this)).u_EventClickable)).Remove((UIEventHandleP0)(((Item_Goods_3Base)(this)).u_EventClickableHandle));
			((UIEventP0)(((Item_Goods_3Base)(this)).u_EventLongPress)).Remove((UIEventHandleP0)(((Item_Goods_3Base)(this)).u_EventLongPressHandle));
		}

		protected virtual void OnEventClickableAction()
		{
		}

		protected virtual void OnEventLongPressAction()
		{
		}
	}
}
