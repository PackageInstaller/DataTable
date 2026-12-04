using System;
using System.Collections.Generic;
using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public class QuestShareUtil
{
	public static void GetProcessingQuestInChildren(List<int> questCids, List<(int, CfgQuest)> result, Func<int, QuestStatusAll> getQuestStatus)
	{
		foreach (int questCid in questCids)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
			if (cfgQuest.ChildQuests.Count > 0)
			{
				QuestProcessMode processMode = cfgQuest.GetProcessMode();
				for (int i = 0; i < cfgQuest.ChildQuests.Count; i++)
				{
					int num = cfgQuest.ChildQuests.get_Item(i);
					QuestStatusAll questStatusAll = getQuestStatus(num);
					CfgQuest item = TableCenter.quest.Get(num);
					if (processMode == QuestProcessMode.Serial)
					{
						if (questStatusAll == QuestStatusAll.Accepted || (i == cfgQuest.ChildQuests.Count - 1 && questStatusAll == QuestStatusAll.Finished))
						{
							result.Add((cfgQuest.Id, item));
							break;
						}
					}
					else if (questStatusAll != QuestStatusAll.Committed && questStatusAll != QuestStatusAll.GivenUp)
					{
						result.Add((cfgQuest.Id, item));
					}
				}
			}
			else
			{
				result.Add((cfgQuest.Id, cfgQuest));
			}
		}
	}
}
