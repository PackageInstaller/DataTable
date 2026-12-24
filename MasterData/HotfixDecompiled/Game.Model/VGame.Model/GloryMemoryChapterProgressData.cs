namespace VGame.Model
{
	public class GloryMemoryChapterProgressData
	{
		public int ChapterId;

		public ZoneGloryMemoryChapterProgressMsg.Types.ChapterState State;

		public List<GloryMemoryConditionProgressData> ConditionList;

		public bool IsUnlocked => State == (ZoneGloryMemoryChapterProgressMsg.Types.ChapterState)2;
	}
}
