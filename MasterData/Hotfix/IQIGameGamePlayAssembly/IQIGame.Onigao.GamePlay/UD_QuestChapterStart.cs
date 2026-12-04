using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_QuestChapterStart : UIBaseData
{
	public CfgQuestChapter cfgQuestChapter;

	public override void OnPoolReset()
	{
		cfgQuestChapter = null;
	}

	public static UD_QuestChapterStart Create(CfgQuestChapter cfgQuestChapter)
	{
		UD_QuestChapterStart uD_QuestChapterStart = ClassPool<UD_QuestChapterStart>.Get();
		uD_QuestChapterStart.cfgQuestChapter = cfgQuestChapter;
		return uD_QuestChapterStart;
	}
}
