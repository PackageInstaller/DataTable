using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class QuestModuleData
{
	public BetterList<int, QuestData> currentQuests { get; private set; } = new BetterList<int, QuestData>();

	public List<int> committedQuests { get; private set; } = new List<int>();

	public List<int> givenUpQuests { get; private set; } = new List<int>();

	public List<int> trackQuestCids { get; private set; } = new List<int>();

	public QuestModuleData(List<QuestPOD> currentQuestList, List<int> committedQuestList, List<int> givenUpQuestList, List<int> trackQuestList)
	{
		foreach (QuestPOD currentQuest in currentQuestList)
		{
			currentQuests.Add(currentQuest.cid, QuestData.ConvertFromPOD(currentQuest));
		}
		committedQuests.AddRange(committedQuestList);
		givenUpQuests.AddRange(givenUpQuestList);
		trackQuestCids.AddRange(trackQuestList);
		RefreshQuestRedDot();
	}

	public void UpdateTrackQuest(int cid, bool isAdd)
	{
		if (isAdd)
		{
			if (!trackQuestCids.Contains(cid))
			{
				trackQuestCids.Add(cid);
			}
		}
		else
		{
			trackQuestCids.Remove(cid);
		}
	}

	public void UpdateCurrentQuest(QuestPOD pod, out bool isAdd)
	{
		if (currentQuests.TryGetValue(pod.cid, out var value))
		{
			value.Sync(pod);
			isAdd = false;
		}
		else
		{
			currentQuests.Add(pod.cid, QuestData.ConvertFromPOD(pod));
			isAdd = true;
		}
		RefreshQuestRedDot();
	}

	public bool OnRemoveCurrentQuest(int cid)
	{
		bool flag = currentQuests.Remove(cid);
		if (flag)
		{
			RefreshQuestRedDot();
		}
		return flag;
	}

	public void OnCommittedQuestChanged(int cid, bool isAdd)
	{
		if (isAdd)
		{
			committedQuests.Add(cid);
		}
		else
		{
			committedQuests.Remove(cid);
		}
	}

	public void OnGivenUpQuestChanged(int cid, bool isAdd)
	{
		if (isAdd)
		{
			givenUpQuests.Add(cid);
		}
		else
		{
			givenUpQuests.Remove(cid);
		}
	}

	private void RefreshQuestRedDot()
	{
		RefreshDailyQuestRedDot();
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10014))
		{
			return;
		}
		int num = 0;
		int[] array = APIUIQuest.TabTypes[0];
		foreach (QuestData currentQuest in currentQuests)
		{
			if (currentQuest.status == QuestStatus.Finished)
			{
				CfgQuest cfgQuest = TableCenter.quest.Get(currentQuest.cid);
				if (Array.IndexOf(array, (int)cfgQuest.Type) != -1 && !cfgQuest.IsHide)
				{
					num++;
					break;
				}
			}
		}
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.Quest, num);
		MsgDispatcher.Broadcast(MsgEventType.QuestRedDotUpdate);
	}

	private void RefreshDailyQuestRedDot()
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10034))
		{
			return;
		}
		int num = 0;
		foreach (QuestData currentQuest in currentQuests)
		{
			if (currentQuest.status == QuestStatus.Finished)
			{
				CfgQuest cfgQuest = TableCenter.quest.Get(currentQuest.cid);
				if (!cfgQuest.IsHide && cfgQuest.Type == QuestType.Daily)
				{
					num++;
					break;
				}
			}
		}
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.DailyQuest, num);
	}

	public void Clear()
	{
		foreach (QuestData currentQuest in currentQuests)
		{
			currentQuest.Put2Pool();
		}
		currentQuests.Clear();
		committedQuests.Clear();
		givenUpQuests.Clear();
		trackQuestCids.Clear();
	}
}
