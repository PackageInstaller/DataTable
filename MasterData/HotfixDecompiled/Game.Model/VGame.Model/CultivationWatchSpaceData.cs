namespace VGame.Model
{
	public class CultivationWatchSpaceData : ICultivationWatchItemData
	{
		public ECultivationWatchItemType Type => (ECultivationWatchItemType)2;

		public bool GreatSuccess { get; set; }
	}
}
