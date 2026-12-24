namespace VGame.Model
{
	public struct PVPPeakRankUpdatedEvent
	{
		public int OldScore;

		public int NewScore;

		public int RankTier;

		public bool IsPromoted;

		public bool IsDemoted;
	}
}
