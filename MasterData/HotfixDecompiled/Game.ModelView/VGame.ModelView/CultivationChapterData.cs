namespace VGame.ModelView
{
	public class CultivationChapterData
	{
		public int ChapterNum;

		public int Text1ID;

		public int Text2ID;

		public int Text3ID;

		public int NoteID;

		public CultivationChapterStyle ChapterStyle;

		public bool ShowBlur;

		public CultivationChapterData(int chapterNum, int text1ID, int text2ID, int text3ID, int noteID, CultivationChapterStyle chapterStyle, bool showBlur)
		{
			ChapterNum = chapterNum;
			Text1ID = text1ID;
			Text2ID = text2ID;
			Text3ID = text3ID;
			NoteID = noteID;
			ChapterStyle = chapterStyle;
			ShowBlur = showBlur;
		}
	}
}
