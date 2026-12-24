namespace VGame.YIUI.Common
{
	public abstract class Item_CommonItem_1Base : BaseComponent
	{
		public enum EItemRarity
		{
			rarity_1,
			rarity_2,
			rarity_3,
			rarity_4,
			rarity_5
		}

		public enum EisUnknown
		{
			normal,
			unknown
		}

		public enum Eshadow
		{

		}

		public const string PkgName = "Common";

		public const string ResName = "Item_CommonItem_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CommonItem_1.prefab";

		public UIStateBinder u_ComItemRarity { get; private set; }

		public Animator u_ComItem_CommonItem_1Animator { get; private set; }

		public UIButton u_ComItem_CommonItem_1UIButton { get; private set; }

		public UIStateBinder u_ComIsUnknown { get; private set; }

		public UIStateBinder u_ComShadow { get; private set; }

		public Image u_ComImg_ItemImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Image u_ComSelectedImage { get; private set; }

		public RectTransform u_ComRedPointRectTransform { get; private set; }

		public UIEventP0 u_EventImg_ItemBtn { get; private set; }

		protected UIEventHandleP0 u_EventImg_ItemBtnHandle { get; private set; }

		public UIEventP0 u_EventLongPress { get; private set; }

		protected UIEventHandleP0 u_EventLongPressHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CommonItem_1Base)(this)).u_ComItemRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemRarity")));
			((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_CommonItem_1Animator")));
			((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_CommonItem_1UIButton")));
			((Item_CommonItem_1Base)(this)).u_ComIsUnknown = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsUnknown")));
			((Item_CommonItem_1Base)(this)).u_ComShadow = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComShadow")));
			((Item_CommonItem_1Base)(this)).u_ComImg_ItemImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemImage")));
			((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_CommonItem_1Base)(this)).u_ComSelectedImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComSelectedImage")));
			((Item_CommonItem_1Base)(this)).u_ComRedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRedPointRectTransform")));
			((Item_CommonItem_1Base)(this)).u_EventImg_ItemBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventImg_ItemBtn")));
			((Item_CommonItem_1Base)(this)).u_EventImg_ItemBtnHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CommonItem_1Base)(this)).u_EventImg_ItemBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventImg_ItemBtnAction))));
			((Item_CommonItem_1Base)(this)).u_EventLongPress = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventLongPress")));
			((Item_CommonItem_1Base)(this)).u_EventLongPressHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CommonItem_1Base)(this)).u_EventLongPress)).Add((UIEventDelegate)(new UIEventDelegate(OnEventLongPressAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_CommonItem_1Base)(this)).u_EventImg_ItemBtn)).Remove((UIEventHandleP0)(((Item_CommonItem_1Base)(this)).u_EventImg_ItemBtnHandle));
			((UIEventP0)(((Item_CommonItem_1Base)(this)).u_EventLongPress)).Remove((UIEventHandleP0)(((Item_CommonItem_1Base)(this)).u_EventLongPressHandle));
		}

		protected virtual void OnEventImg_ItemBtnAction()
		{
		}

		protected virtual void OnEventLongPressAction()
		{
		}

		public virtual void ApplyStateItemRarity(EItemRarity stateEnum)
		{
			((UIStateBinder)(((Item_CommonItem_1Base)(this)).u_ComItemRarity)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateisUnknown(EisUnknown stateEnum)
		{
			((UIStateBinder)(((Item_CommonItem_1Base)(this)).u_ComIsUnknown)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateshadow(Eshadow stateEnum)
		{
			((UIStateBinder)(((Item_CommonItem_1Base)(this)).u_ComShadow)).ApplyState(((int)stateEnum));
		}
	}
}
