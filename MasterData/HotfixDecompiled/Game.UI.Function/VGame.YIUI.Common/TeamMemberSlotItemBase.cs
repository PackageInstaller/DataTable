namespace VGame.YIUI.Common
{
	public abstract class TeamMemberSlotItemBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "TeamMemberSlotItem";

		public const string ResLoadPath = "VGameUI/Common/TeamMember/Prefabs/TeamMemberSlotItem.prefab";

		public DragItemSlot u_ComTeamMemberSlotItemDragItemSlot { get; private set; }

		public RectTransform u_ComRT_BackUpRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamMemberSlotItemBase)(this)).u_ComTeamMemberSlotItemDragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComTeamMemberSlotItemDragItemSlot")));
			((TeamMemberSlotItemBase)(this)).u_ComRT_BackUpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_BackUpRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
