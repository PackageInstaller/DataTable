namespace Cfg.Chapter
{
	public enum EChapterEvtType
	{
		[OriginalName("EChapterEvtType_Normal")]
		Normal,
		[OriginalName("EChapterEvtType_Begin")]
		Begin,
		[OriginalName("EChapterEvtType_TimeOut")]
		TimeOut,
		[OriginalName("EChapterEvtType_BattleEnd")]
		BattleEnd,
		[OriginalName("EChapterEvtType_RoundEnd")]
		RoundEnd,
		[OriginalName("EChapterEvtType_SpChapterExit")]
		SpChapterExit,
		[OriginalName("EChapterEvtType_SpChapterEnter")]
		SpChapterEnter,
		[OriginalName("EChapterEvtType_BattlePoint")]
		BattlePoint
	}
}
