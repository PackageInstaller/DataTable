using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public static class TaskPetConditionHelper
{
	public static bool IsTaskPetPageTarget(TaskCondOpenPageData data, TaskDataHandler dataHandler, int taskId, int nodeId)
	{
		if (data == null || data.openPageName != "pageGetPet" || data.autoOpen || !data.isCloseOver)
		{
			return false;
		}
		long petGroupId;
		return TryGetTaskPetGroup(dataHandler, taskId, nodeId, out petGroupId);
	}

	public static bool TryGetTaskPetGuid(TaskDataHandler dataHandler, int taskId, int nodeId, out ulong petGuid)
	{
		petGuid = 0uL;
		if (!TryGetTaskPetGroup(dataHandler, taskId, nodeId, out var petGroupId))
		{
			return false;
		}
		if (!TryGetOwnedPet(petGroupId, out petGuid))
		{
			return false;
		}
		return true;
	}

	public static bool TryGetFractalPetGuid(TaskCondFractalPetCatchData data, out ulong petGuid)
	{
		petGuid = 0uL;
		if (TryGetFractalPetGroup(data, out var petGroupId))
		{
			return TryGetOwnedPet(petGroupId, out petGuid);
		}
		return false;
	}

	private static bool TryGetTaskPetGroup(TaskDataHandler dataHandler, int taskId, int nodeId, out long petGroupId)
	{
		petGroupId = 0L;
		if (dataHandler == null)
		{
			return false;
		}
		TaskContainerGroup taskLoadData = dataHandler.GetTaskLoadData(taskId, isCreat: false);
		TaskBaseNodeData taskBaseNodeData = taskLoadData?.GetTaskNodeMetaData(nodeId);
		if (taskBaseNodeData?.prevNodeIdList == null)
		{
			return false;
		}
		bool flag = false;
		long num = 0L;
		for (int i = 0; i < taskBaseNodeData.prevNodeIdList.Count; i++)
		{
			TaskBaseNodeData taskNodeMetaData = taskLoadData.GetTaskNodeMetaData(taskBaseNodeData.prevNodeIdList.get_Item(i));
			TaskConditonBranchNodeData taskConditonBranchNodeData = taskLoadData.GetTaskNodeMetaData(taskBaseNodeData.prevNodeIdList.get_Item(i)) as TaskConditonBranchNodeData;
			if (taskConditonBranchNodeData?.nextNodeIdList == null || taskConditonBranchNodeData.conditionList == null)
			{
				if (!TryGetFractalPetGroup(taskNodeMetaData as TaskConditionNodeData, out var hasFractalPetCatch, out var petGroupId2))
				{
					return false;
				}
				if (hasFractalPetCatch)
				{
					if (flag || petGroupId2 <= 0)
					{
						return false;
					}
					flag = true;
					num = petGroupId2;
				}
				continue;
			}
			int num2 = taskConditonBranchNodeData.nextNodeIdList.IndexOf(nodeId);
			if (num2 >= 0 && num2 < taskConditonBranchNodeData.conditionList.Count && taskConditonBranchNodeData.conditionList.get_Item(num2) is TaskCondPetCheckData taskCondPetCheckData && taskCondPetCheckData.petId > 0)
			{
				if (petGroupId > 0 && petGroupId != taskCondPetCheckData.petId)
				{
					return false;
				}
				petGroupId = taskCondPetCheckData.petId;
			}
		}
		if (petGroupId > 0)
		{
			return true;
		}
		if (!flag)
		{
			return false;
		}
		petGroupId = num;
		return true;
	}

	private static bool TryGetFractalPetGroup(TaskConditionNodeData conditionNode, out bool hasFractalPetCatch, out long petGroupId)
	{
		hasFractalPetCatch = false;
		petGroupId = 0L;
		if (conditionNode?.conditionList == null)
		{
			return true;
		}
		TaskCondFractalPetCatchData fractalData = null;
		for (int i = 0; i < conditionNode.conditionList.Count; i++)
		{
			if (conditionNode.conditionList.get_Item(i) is TaskCondFractalPetCatchData taskCondFractalPetCatchData)
			{
				if (hasFractalPetCatch)
				{
					return false;
				}
				hasFractalPetCatch = true;
				fractalData = taskCondFractalPetCatchData;
			}
		}
		if (!hasFractalPetCatch)
		{
			return true;
		}
		return TryGetFractalPetGroup(fractalData, out petGroupId);
	}

	private static bool TryGetFractalPetGroup(TaskCondFractalPetCatchData fractalData, out long petGroupId)
	{
		petGroupId = 0L;
		if (fractalData == null || fractalData.enemyData == null || fractalData.enemyData.enemiesGroupId <= 0 || !TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().HasKey(fractalData.enemyData.enemiesGroupId))
		{
			return false;
		}
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(fractalData.enemyData.enemiesGroupId);
		if (data.enemyList == null || data.enemyList.Count != 1)
		{
			return false;
		}
		int key = data.enemyList.get_Item(0);
		if (!TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance().HasKey(key))
		{
			return false;
		}
		int petId = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(key).petId;
		if (petId > 0 && TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().HasKey(petId))
		{
			petId = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(petId).petId;
		}
		if (petId <= 0 || !TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().HasKey(petId))
		{
			return false;
		}
		petGroupId = TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(petId).petGroup;
		return petGroupId > 0;
	}

	private static bool TryGetOwnedPet(long petGroupId, out ulong petGuid)
	{
		petGuid = 0uL;
		List<PetData> list = AzurWorld.petMgr?.GetPetList();
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			PetData petData = list.get_Item(i);
			if (petData != null && TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().HasKey(petData.configId) && TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(petData.configId).petGroup == petGroupId)
			{
				if (petGuid != 0 && petGuid != petData.guid)
				{
					return false;
				}
				petGuid = petData.guid;
			}
		}
		return petGuid != 0;
	}
}
