namespace VGame.YIUI.Common
{
	public abstract class Item_InBattle_SideTabGroupBase : BaseComponent
	{
		public enum ELeft
		{
			Left,
			Right
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_InBattle_SideTabGroup";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Item_InBattle_SideTabGroup.prefab";

		public VGameToggleGroup u_ComItem_InBattle_SideTabGroupVGameToggleGroup { get; private set; }

		public UIStateBinder u_ComLeft { get; private set; }

		public RectTransform u_ComListRectTransform { get; private set; }

		public Item_Inbattle_SideTab u_UIItem_Inbattle_SideTab { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_InBattle_SideTabGroupBase)(this)).u_ComItem_InBattle_SideTabGroupVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComItem_InBattle_SideTabGroupVGameToggleGroup")));
			((Item_InBattle_SideTabGroupBase)(this)).u_ComLeft = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLeft")));
			((Item_InBattle_SideTabGroupBase)(this)).u_ComListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComListRectTransform")));
			((Item_InBattle_SideTabGroupBase)(this)).u_UIItem_Inbattle_SideTab = (Item_Inbattle_SideTab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Inbattle_SideTab>((string)("Item_Inbattle_SideTab")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateLeft(ELeft stateEnum)
		{
			((UIStateBinder)(((Item_InBattle_SideTabGroupBase)(this)).u_ComLeft)).ApplyState(((int)stateEnum));
		}
	}
}
