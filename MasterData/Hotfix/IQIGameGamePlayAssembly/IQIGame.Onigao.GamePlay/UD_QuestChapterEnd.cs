using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_QuestChapterEnd : UIBaseData
{
	public CfgQuestChapter cfgQuestChapter;

	public override void OnPoolReset()
	{
		cfgQuestChapter = null;
	}

	public static UD_QuestChapterEnd Create(CfgQuestChapter cfgQuestChapter)
	{
		UD_QuestChapterEnd uD_QuestChapterEnd = ClassPool<UD_QuestChapterEnd>.Get();
		uD_QuestChapterEnd.cfgQuestChapter = cfgQuestChapter;
		return uD_QuestChapterEnd;
	}
}
