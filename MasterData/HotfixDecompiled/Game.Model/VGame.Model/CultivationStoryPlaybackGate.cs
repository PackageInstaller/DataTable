namespace VGame.Model
{
	public struct CultivationStoryPlaybackGate
	{
		public int PlayingLogicID;

		public int PlayingStoryID;

		public long BubbleStoryPlaybackToken;

		public bool IsBubblePlaybackInProgress => (ulong)BubbleStoryPlaybackToken > (ulong)(0);

		public bool IsStoryUnitPlaying => (uint)PlayingStoryID > (uint)ExprUtility.Multiply((-1691519837), (0));
	}
}
