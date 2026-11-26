using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;

[Serializable]
public class TeamEnemyData : KiboDuelSimulatorEntityData
{
	public string behaviourName = "battleExampleTree_1";

	public string fsmName = "fsm_kibopve";

	public List<List<int>> summonList = new List<List<int>>();

	public override int GetEntityId()
	{
		if (playerEntityId == 0)
		{
			return 104004;
		}
		return playerEntityId;
	}

	public string GetFsmPath()
	{
		if (!Macro.IsKiboRingSimulator)
		{
			return "Config/Battle/KiBoFsm/ast_" + fsmName + ".asset";
		}
		return "Config/Battle/KiBoFsm/ast_fsm_kibopve_debug.asset";
	}

	public string GetBehaviourPath()
	{
		return "Config/Battle/BehaviorTree/ast_" + behaviourName + ".asset";
	}

	public void SetSummonListLength(int length)
	{
		if (summonList.Count > length)
		{
			summonList.RemoveRange(length, summonList.Count - length);
		}
		else if (summonList.Count < length)
		{
			int num = length - summonList.Count;
			for (int i = 0; i < num; i++)
			{
				summonList.Add(new List<int>(5) { 0, 9, 1, 500001, 1 });
			}
		}
	}

	public List<int> GetKiboFakeTdList()
	{
		List<int> list = new List<int>(8);
		for (int i = 0; i < 8; i++)
		{
			list.set_Item(i, kiboTeamList.get_Item(i).kiboId);
		}
		return list;
	}
}
