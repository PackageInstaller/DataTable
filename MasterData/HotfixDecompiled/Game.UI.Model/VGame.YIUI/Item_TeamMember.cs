namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_TeamMember : Entity, IAwake, IDestroy
	{
		public int teamId;

		public int logicId;

		public DragItem item;

		public new Item_TeamMemberSlot parent;

		public int oldIdx;
	}
}
