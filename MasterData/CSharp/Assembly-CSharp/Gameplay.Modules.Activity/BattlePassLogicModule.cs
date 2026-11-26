using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Gameplay.Modules.Activity;

public class BattlePassLogicModule
{
	private bool redDotInited;

	private Dictionary<int, string> rewardNormalRedDotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> rewardPremiumRedDotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> taskTypeRedDotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> taskRedDotNameCache = new Dictionary<int, string>();

	private Dictionary<string, int> RDName2RewardIdNormal = new Dictionary<string, int>();

	private Dictionary<string, int> RDName2RewardIdPremium = new Dictionary<string, int>();

	private Dictionary<string, int> RDName2TaskTypeId = new Dictionary<string, int>();

	private Dictionary<string, int> RDName2TaskId = new Dictionary<string, int>();

	private string rewardRootRedDotName;

	private string taskRootRedDotName;

	public void OnCreate()
	{
	}

	public void OnInit()
	{
	}

	public bool CheckShowBattlePass()
	{
		return true;
	}

	public void GetBattlePassDataList()
	{
	}

	public void SyncFullBattlePassInfos()
	{
		InitAllRedDots(force: true);
	}

	public string GetRewardRootRedDotName()
	{
		if (rewardRootRedDotName == null)
		{
			rewardRootRedDotName = "BattlePass_RewardRoot";
		}
		return rewardRootRedDotName;
	}

	public string GetTaskRootRedDotName()
	{
		if (taskRootRedDotName == null)
		{
			taskRootRedDotName = "BattlePass_TaskRoot";
		}
		return taskRootRedDotName;
	}

	public string GetRewardRedDotName(int rewardId, bool isPremium)
	{
		if (isPremium)
		{
			if (!rewardPremiumRedDotNameCache.ContainsKey(rewardId))
			{
				rewardPremiumRedDotNameCache.set_Item(rewardId, string.Format("{0}_RewardPremium_{1}", "BattlePass", rewardId));
			}
			return rewardPremiumRedDotNameCache.get_Item(rewardId);
		}
		if (!rewardNormalRedDotNameCache.ContainsKey(rewardId))
		{
			rewardNormalRedDotNameCache.set_Item(rewardId, string.Format("{0}_RewardNormal_{1}", "BattlePass", rewardId));
		}
		return rewardNormalRedDotNameCache.get_Item(rewardId);
	}

	public string GetTaskTypeRedDotName(int taskType)
	{
		if (!taskTypeRedDotNameCache.ContainsKey(taskType))
		{
			taskTypeRedDotNameCache.set_Item(taskType, string.Format("{0}_TaskType_{1}", "BattlePass", taskType));
		}
		return taskTypeRedDotNameCache.get_Item(taskType);
	}

	public string GetTaskRedDotName(int taskId)
	{
		if (!taskRedDotNameCache.ContainsKey(taskId))
		{
			taskRedDotNameCache.set_Item(taskId, string.Format("{0}_Task_{1}", "BattlePass", taskId));
		}
		return taskRedDotNameCache.get_Item(taskId);
	}

	private void InitAllRedDots(bool force = false)
	{
		if (redDotInited && !force)
		{
			return;
		}
		ClearCurRedDots();
		RedDotNode parent = AzurWorld.RedDotMgr.RegistRedDot("BattlePass", null, null, false, 0);
		string id = GetRewardRootRedDotName();
		RedDotNode parent2 = AzurWorld.RedDotMgr.RegistRedDot(id, parent);
		string id2 = GetTaskRootRedDotName();
		RedDotNode parent3 = AzurWorld.RedDotMgr.RegistRedDot(id2, parent);
		foreach (int rewardId in GetRewardIds())
		{
			string rewardRedDotName = GetRewardRedDotName(rewardId, isPremium: false);
			string rewardRedDotName2 = GetRewardRedDotName(rewardId, isPremium: true);
			RDName2RewardIdNormal.Add(rewardRedDotName, rewardId);
			RDName2RewardIdPremium.Add(rewardRedDotName2, rewardId);
			AzurWorld.RedDotMgr.RegistRedDot(rewardRedDotName, parent2, CheckShowReward);
			AzurWorld.RedDotMgr.RegistRedDot(rewardRedDotName2, parent2, CheckShowReward);
		}
		foreach (int taskType in GetTaskTypes())
		{
			string taskTypeRedDotName = GetTaskTypeRedDotName(taskType);
			RDName2TaskTypeId.Add(taskTypeRedDotName, taskType);
			RedDotNode parent4 = AzurWorld.RedDotMgr.RegistRedDot(taskTypeRedDotName, parent3, CheckShowTaskType);
			foreach (int item in GetTaskIdsByType(taskType))
			{
				string taskRedDotName = GetTaskRedDotName(item);
				RDName2TaskId.Add(taskRedDotName, item);
				AzurWorld.RedDotMgr.RegistRedDot(taskRedDotName, parent4, CheckShowTask);
			}
		}
		redDotInited = true;
	}

	private List<int> GetRewardIds()
	{
		return new List<int>();
	}

	private List<int> GetTaskTypes()
	{
		return new List<int>();
	}

	private List<int> GetTaskIdsByType(int taskType)
	{
		return new List<int>();
	}

	private bool CheckShowReward(RedDotNode node)
	{
		return true;
	}

	private bool CheckShowTaskType(RedDotNode node)
	{
		return true;
	}

	private bool CheckShowTask(RedDotNode node)
	{
		return true;
	}

	private void ClearCurRedDots()
	{
		rewardNormalRedDotNameCache.Clear();
		rewardPremiumRedDotNameCache.Clear();
		taskTypeRedDotNameCache.Clear();
		taskRedDotNameCache.Clear();
		RDName2RewardIdNormal.Clear();
		RDName2RewardIdPremium.Clear();
		RDName2TaskTypeId.Clear();
		RDName2TaskId.Clear();
	}
}
