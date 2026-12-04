using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class OpEventDailySignInModule : Singleton<OpEventDailySignInModule>, IOperationsEventSub
{
	public OperateEventsType type => OperateEventsType.DailySignInEvent;

	private OpEventDailySignInModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
	}

	public void ClearModule()
	{
	}

	public void NotifyAllEventStatus()
	{
	}

	public void NotifyOperationsEventData()
	{
	}

	public void GetOpDailySignInQuests(int operationsDataCid, List<OpDailySignInDayData> opDailySignInQuests)
	{
		opDailySignInQuests.Clear();
		CfgDailySignInEvent cfgDailySignInEvent = TableCenter.dailySignInEvent.Get(operationsDataCid);
		for (int i = 0; i < cfgDailySignInEvent.Quest.Count; i++)
		{
			int quest = cfgDailySignInEvent.Quest.get_Item(i);
			OpDailySignInDayData opDailySignInDayData = ClassPool<OpDailySignInDayData>.Get();
			opDailySignInDayData.init(i, quest);
			opDailySignInQuests.Add(opDailySignInDayData);
		}
		opDailySignInQuests.Sort((OpDailySignInDayData x, OpDailySignInDayData y) => x.questID.CompareTo(y.questID));
	}

	public string GetActivityName(int operationsDataCid)
	{
		return TableCenter.dailySignInEvent.Get(operationsDataCid).Name;
	}

	public string GetActivityPrefabPath(int operationsDataCid)
	{
		return TableCenter.dailySignInEvent.Get(operationsDataCid).BackGround_fullPath;
	}
}
