namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_TacticItem : Entity, IAwake, IDestroy, IUpdate
	{
		public EAgainstTag curPSkill;

		public DragItem item;

		public bool bPointDown;

		public List<Image> TagsImage = new List<Image>();
	}
}
