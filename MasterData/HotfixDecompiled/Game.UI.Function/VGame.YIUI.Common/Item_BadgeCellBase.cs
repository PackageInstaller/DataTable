namespace VGame.YIUI.Common
{
	public abstract class Item_BadgeCellBase : BaseComponent
	{
		public enum EIsActive
		{
			Active,
			NotActive
		}

		public enum EIsEquipped
		{
			Equipped,
			NotEquipped
		}

		public enum EIsSelected
		{
			Selected,
			NotSelected
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_BadgeCell";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_BadgeCell.prefab";

		public UIStateBinder u_ComItem_BadgeCellUIStateBinder { get; private set; }

		public UIStateBinder u_ComIsEquipped { get; private set; }

		public UIStateBinder u_ComIsSelected { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Image u_ComImg_IconShadowImage { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BadgeCellBase)(this)).u_ComItem_BadgeCellUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_BadgeCellUIStateBinder")));
			((Item_BadgeCellBase)(this)).u_ComIsEquipped = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsEquipped")));
			((Item_BadgeCellBase)(this)).u_ComIsSelected = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsSelected")));
			((Item_BadgeCellBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_BadgeCellBase)(this)).u_ComImg_IconShadowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconShadowImage")));
			((Item_BadgeCellBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_BadgeCellBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_BadgeCellBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
			((Item_BadgeCellBase)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((Item_BadgeCellBase)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((Item_BadgeCellBase)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_BadgeCellBase)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((Item_BadgeCellBase)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventSelectAction()
		{
		}

		public virtual void ApplyStateIsActive(EIsActive stateEnum)
		{
			((UIStateBinder)(((Item_BadgeCellBase)(this)).u_ComItem_BadgeCellUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsEquipped(EIsEquipped stateEnum)
		{
			((UIStateBinder)(((Item_BadgeCellBase)(this)).u_ComIsEquipped)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsSelected(EIsSelected stateEnum)
		{
			((UIStateBinder)(((Item_BadgeCellBase)(this)).u_ComIsSelected)).ApplyState(((int)stateEnum));
		}
	}
}
