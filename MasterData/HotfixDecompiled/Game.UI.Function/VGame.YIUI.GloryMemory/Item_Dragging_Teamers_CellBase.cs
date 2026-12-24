namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_Dragging_Teamers_CellBase : BaseComponent
	{
		public enum ECardStates
		{
			Normal,
			Empty
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_Dragging_Teamers_Cell";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_Dragging_Teamers_Cell.prefab";

		public UIStateBinder u_ComCardStates { get; private set; }

		public Image u_ComImageImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Dragging_Teamers_CellBase)(this)).u_ComCardStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCardStates")));
			((Item_Dragging_Teamers_CellBase)(this)).u_ComImageImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateCardStates(ECardStates stateEnum)
		{
			((UIStateBinder)(((Item_Dragging_Teamers_CellBase)(this)).u_ComCardStates)).ApplyState(((int)stateEnum));
		}
	}
}
