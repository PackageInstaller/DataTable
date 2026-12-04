using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Quest : UIBaseData
{
	public int toQuestCid;

	public QuestType questType;

	public static UD_Quest GetFromPool(int toQuestCid, QuestType questType = QuestType.None)
	{
		UD_Quest uD_Quest = ClassPool<UD_Quest>.Get();
		uD_Quest.toQuestCid = toQuestCid;
		uD_Quest.questType = questType;
		return uD_Quest;
	}

	public override void OnPoolReset()
	{
		toQuestCid = 0;
		questType = QuestType.None;
	}
}
