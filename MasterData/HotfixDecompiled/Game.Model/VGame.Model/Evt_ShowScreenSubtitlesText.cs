namespace VGame.Model
{
	public struct Evt_ShowScreenSubtitlesText : IEventSystemArg
	{
		public int TextID;

		public FP Duration;

		public FP Delay;

		public SubtitlesPosition Pos;

		public bool BQueue;
	}
}
