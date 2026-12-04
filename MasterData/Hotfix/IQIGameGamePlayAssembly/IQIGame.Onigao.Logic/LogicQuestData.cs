using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LogicQuestData
{
	public int rewardPhase;

	public long id { get; private set; }

	public CfgQuest cfg { get; private set; }

	public int cid => cfg.Id;

	public int progress { get; set; }

	public long createTime { get; set; }

	public int parentCid { get; set; }

	public QuestStatus status { get; set; }

	public Dictionary<int, int> childStatusMap { get; }

	public bool hasParent => parentCid > 0;

	public bool isFailed => status == QuestStatus.Failed;

	public bool isFinished => status == QuestStatus.Finished;

	public LogicQuestData(long id, CfgQuest cfg)
	{
		this.id = id;
		this.cfg = cfg;
		childStatusMap = new Dictionary<int, int>(cfg.ChildQuests.Count);
	}

	public static LogicQuestData CreateFromPOD(QuestPOD questPod)
	{
		CfgQuest cfgQuest = TableCenter.quest.Get(questPod.cid);
		if (cfgQuest == null)
		{
			return null;
		}
		LogicQuestData logicQuestData = new LogicQuestData(questPod.id, cfgQuest);
		logicQuestData.SyncData(questPod);
		return logicQuestData;
	}

	public bool IsActive(long curTime)
	{
		if (status == QuestStatus.Accepted)
		{
			return isOpening(curTime);
		}
		return false;
	}

	public bool isOpening(long curTime)
	{
		return true;
	}

	public void SyncData(QuestPOD questPod)
	{
		progress = questPod.progress;
		createTime = questPod.createTime;
		status = questPod.status;
		parentCid = questPod.parentCid;
		childStatusMap.Clear();
		childStatusMap.AddRange(questPod.childStatusMap);
		rewardPhase = questPod.rewardPhase;
	}

	public QuestPOD ToPOD()
	{
		QuestPOD questPOD = new QuestPOD
		{
			id = id,
			cid = cid,
			progress = progress,
			createTime = createTime,
			status = status,
			parentCid = parentCid,
			rewardPhase = rewardPhase
		};
		questPOD.childStatusMap.AddRange(childStatusMap);
		return questPOD;
	}

	public int CountCommittedChild()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in childStatusMap)
		{
			if (item.Value == 3)
			{
				num++;
			}
		}
		return num;
	}

	public int CountFailedChild()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in childStatusMap)
		{
			if (item.Value == 2)
			{
				num++;
			}
		}
		return num;
	}

	public int CountSequencedCommittedChild()
	{
		int num = 0;
		for (int i = 0; i < cfg.ChildQuests.Count; i++)
		{
			int key = cfg.ChildQuests.get_Item(i);
			if (!childStatusMap.TryGetValue(key, out var value) || value != 3)
			{
				break;
			}
			num++;
		}
		return num;
	}
}
