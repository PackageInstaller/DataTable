namespace VGame.Model
{
	public class PVPArenaRewardData
	{
		public List<PVPAwardItem> Items { get; set; } = new List<PVPAwardItem>();

		public string Title { get; set; }

		public PVPArenaRewardType RewardType { get; set; }
	}
}
