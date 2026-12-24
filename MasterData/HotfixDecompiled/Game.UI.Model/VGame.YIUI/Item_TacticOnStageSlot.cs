namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_TacticOnStageSlot : Entity, IAwake, IDestroy
	{
		public Item_TacticItem item;

		public DragItemSlot slot;

		public int roundNum;

		public int roundLimit;

		[FormerlySerializedAs("bOver")]
		public bool bNotOver;

		public bool bInArea;

		public bool bNeedUnlock;

		public List<Image> OnStageTagsImage = new List<Image>();
	}
}
