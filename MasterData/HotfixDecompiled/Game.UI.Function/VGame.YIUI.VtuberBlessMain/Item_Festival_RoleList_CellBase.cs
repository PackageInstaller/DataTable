namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class Item_Festival_RoleList_CellBase : BaseComponent
	{
		public enum ERoleSize
		{
			Big,
			Small
		}

		public enum ERoleStates
		{
			Selected,
			UnSelect,
			Lock
		}

		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "Item_Festival_RoleList_Cell";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_RoleList_Cell.prefab";

		public UIStateBinder u_ComRoleSize { get; private set; }

		public UIStateBinder u_ComRoleStates { get; private set; }

		public Image u_ComImg_Role_NormalImage { get; private set; }

		public UIEventP0 u_EventClickItem { get; private set; }

		protected UIEventHandleP0 u_EventClickItemHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Festival_RoleList_CellBase)(this)).u_ComRoleSize = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRoleSize")));
			((Item_Festival_RoleList_CellBase)(this)).u_ComRoleStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRoleStates")));
			((Item_Festival_RoleList_CellBase)(this)).u_ComImg_Role_NormalImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Role_NormalImage")));
			((Item_Festival_RoleList_CellBase)(this)).u_EventClickItem = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickItem")));
			((Item_Festival_RoleList_CellBase)(this)).u_EventClickItemHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Festival_RoleList_CellBase)(this)).u_EventClickItem)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickItemAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Festival_RoleList_CellBase)(this)).u_EventClickItem)).Remove((UIEventHandleP0)(((Item_Festival_RoleList_CellBase)(this)).u_EventClickItemHandle));
		}

		protected virtual void OnEventClickItemAction()
		{
		}

		public virtual void ApplyStateRoleSize(ERoleSize stateEnum)
		{
			((UIStateBinder)(((Item_Festival_RoleList_CellBase)(this)).u_ComRoleSize)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateRoleStates(ERoleStates stateEnum)
		{
			((UIStateBinder)(((Item_Festival_RoleList_CellBase)(this)).u_ComRoleStates)).ApplyState(((int)stateEnum));
		}
	}
}
