namespace VGame.YIUI.TeamEditor
{
	public class YIUI_TeamEditorComponent : Entity, IAwake, IDestroy
	{
		public List<Item_TeamMemberSlot> TeamMemberSlot;

		public List<Item_TeamMember> TeamMember;

		public Dictionary<DragItem, Item_TeamMember> TeamMemberDic = new Dictionary<DragItem, Item_TeamMember>();

		public Dictionary<int, Item_TacticSlot> TacticBackUpDict;

		public List<Item_TacticOnStageSlot> TacticOnStageSlot;

		public DragItem curDragTactic;

		public Item_TacticItem curDragTacticItem;

		public DragItemSlot recycleSlot;

		public int animeCnt;

		public bool bWaitFirstShow = (byte)(1) != 0;

		public bool bFirstShow;

		public Action<DragItem, Item_TacticItem> OnTacticDragStartAcion;
	}
}
