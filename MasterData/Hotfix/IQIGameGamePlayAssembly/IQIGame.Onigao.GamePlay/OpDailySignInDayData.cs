using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class OpDailySignInDayData : IReusableClass
{
	public uint MaxStore => 10u;

	public int questID { get; set; }

	public int index { get; set; }

	public void init(int index, int quest)
	{
		this.index = index;
		questID = quest;
	}

	public QuestStatusAll GetOpDailySignInQuestStatus()
	{
		return Singleton<QuestModule>.Instance.GetQuestStatus(questID);
	}

	public bool CanGetReward()
	{
		return GetOpDailySignInQuestStatus() == QuestStatusAll.Finished;
	}

	public void OnReset()
	{
		index = 0;
		questID = 0;
	}
}
