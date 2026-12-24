namespace VGame.Battle.Model
{
	public struct CommonConsumeData
	{
		public int ItemId;

		public int OwnedCount;

		public int ConsumedCount;

		public string Content;

		public string ExtraContent;

		public System.Action OnConfirm;
	}
}
