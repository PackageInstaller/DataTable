namespace VGame.YIUI.Common
{
	public abstract class Panel_FilterBase : BaseComponent
	{
		public enum ESortBy
		{
			Down,
			Up
		}

		public const string PkgName = "Common";

		public const string ResName = "Panel_Filter";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Panel_Filter/Panel_Filter.prefab";

		public RectTransform u_ComDropMenuRectTransform { get; private set; }

		public RectTransform u_ComImg_LineRectTransform { get; private set; }

		public RectTransform u_ComBtn_ClearRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public RectTransform u_ComItemListRectTransform { get; private set; }

		public UIButton u_ComBtn_SortUIButton { get; private set; }

		public UIButton u_ComBtn_FilterUIButton { get; private set; }

		public UIButton u_ComBtn_ClearUIButton { get; private set; }

		public UIClickOutside u_ComDropMenuUIClickOutside { get; private set; }

		public UIStateBinder u_ComSortBy { get; private set; }

		public YIUIMatchUIElementSlot u_ComItemListYIUIMatchUIElementSlot { get; private set; }

		public Item_DropMenu u_UIItem_DropMenu { get; private set; }

		public UIEventP0 u_EventClickSort { get; private set; }

		protected UIEventHandleP0 u_EventClickSortHandle { get; private set; }

		public UIEventP0 u_EventClickFilter { get; private set; }

		protected UIEventHandleP0 u_EventClickFilterHandle { get; private set; }

		public UIEventP0 u_EventClickClear { get; private set; }

		protected UIEventHandleP0 u_EventClickClearHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Panel_FilterBase)(this)).u_ComDropMenuRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDropMenuRectTransform")));
			((Panel_FilterBase)(this)).u_ComImg_LineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LineRectTransform")));
			((Panel_FilterBase)(this)).u_ComBtn_ClearRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ClearRectTransform")));
			((Panel_FilterBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((Panel_FilterBase)(this)).u_ComItemListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemListRectTransform")));
			((Panel_FilterBase)(this)).u_ComBtn_SortUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SortUIButton")));
			((Panel_FilterBase)(this)).u_ComBtn_FilterUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_FilterUIButton")));
			((Panel_FilterBase)(this)).u_ComBtn_ClearUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ClearUIButton")));
			((Panel_FilterBase)(this)).u_ComDropMenuUIClickOutside = (UIClickOutside)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIClickOutside>((string)("u_ComDropMenuUIClickOutside")));
			((Panel_FilterBase)(this)).u_ComSortBy = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSortBy")));
			((Panel_FilterBase)(this)).u_ComItemListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComItemListYIUIMatchUIElementSlot")));
			((Panel_FilterBase)(this)).u_EventClickSort = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSort")));
			((Panel_FilterBase)(this)).u_EventClickSortHandle = (UIEventHandleP0)(((UIEventP0)(((Panel_FilterBase)(this)).u_EventClickSort)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSortAction))));
			((Panel_FilterBase)(this)).u_EventClickFilter = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickFilter")));
			((Panel_FilterBase)(this)).u_EventClickFilterHandle = (UIEventHandleP0)(((UIEventP0)(((Panel_FilterBase)(this)).u_EventClickFilter)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickFilterAction))));
			((Panel_FilterBase)(this)).u_EventClickClear = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClear")));
			((Panel_FilterBase)(this)).u_EventClickClearHandle = (UIEventHandleP0)(((UIEventP0)(((Panel_FilterBase)(this)).u_EventClickClear)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickClearAction))));
			((Panel_FilterBase)(this)).u_UIItem_DropMenu = (Item_DropMenu)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_DropMenu>((string)("Item_DropMenu")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Panel_FilterBase)(this)).u_EventClickSort)).Remove((UIEventHandleP0)(((Panel_FilterBase)(this)).u_EventClickSortHandle));
			((UIEventP0)(((Panel_FilterBase)(this)).u_EventClickFilter)).Remove((UIEventHandleP0)(((Panel_FilterBase)(this)).u_EventClickFilterHandle));
			((UIEventP0)(((Panel_FilterBase)(this)).u_EventClickClear)).Remove((UIEventHandleP0)(((Panel_FilterBase)(this)).u_EventClickClearHandle));
		}

		protected virtual void OnEventClickSortAction()
		{
		}

		protected virtual void OnEventClickFilterAction()
		{
		}

		protected virtual void OnEventClickClearAction()
		{
		}

		public virtual void ApplyStateSortBy(ESortBy stateEnum)
		{
			((UIStateBinder)(((Panel_FilterBase)(this)).u_ComSortBy)).ApplyState(((int)stateEnum));
		}
	}
}
