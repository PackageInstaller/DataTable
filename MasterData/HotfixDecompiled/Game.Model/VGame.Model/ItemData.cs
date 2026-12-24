namespace VGame.Model
{
	public class ItemData
	{
		public int ItemID { get; set; }

		public long Count { get; set; }

		public long ChangeCount { get; set; }

		public EnumItemBagType BagType { get; set; }

		public int State { get; set; }

		public long ExpiredTime { get; set; }

		public int Pos { get; set; }
	}
}
