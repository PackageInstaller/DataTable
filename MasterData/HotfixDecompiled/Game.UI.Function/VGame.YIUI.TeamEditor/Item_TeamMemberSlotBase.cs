namespace VGame.YIUI.TeamEditor
{
	public abstract class Item_TeamMemberSlotBase : BaseComponent
	{
		public const string PkgName = "TeamEditor";

		public const string ResName = "Item_TeamMemberSlot";

		public const string ResLoadPath = "VGameUI/TeamEditor/Prefabs/Item/Item_TeamMemberSlot.prefab";

		public DragItemSlot u_ComItem_TeamMemberSlotDragItemSlot { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamMemberSlotBase)(this)).u_ComItem_TeamMemberSlotDragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComItem_TeamMemberSlotDragItemSlot")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
