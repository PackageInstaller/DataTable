namespace VGame.Model
{
	public class CultivationWatchTeamData : ICultivationWatchItemData
	{
		public int Fans;

		public int Points;

		public ReflectionBriefCardData ReflectionCard;

		public ECultivationWatchItemType Type => (ECultivationWatchItemType)3;

		public bool GreatSuccess { get; set; }
	}
}
