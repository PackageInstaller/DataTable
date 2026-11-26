using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class SkillTreeData
{
	public Dictionary<int, bool> skillStatus = new Dictionary<int, bool>();

	private int scenarioID;

	private readonly HashSet<int> newSkillUnlock = new HashSet<int>();

	public void Reset(int scenarioID)
	{
		skillStatus.Clear();
		newSkillUnlock.Clear();
		foreach (KeyValuePair<int, TDGameEventsCulSkillTree> item in TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance())
		{
			if (item.Value.systemId == scenarioID)
			{
				skillStatus.set_Item(item.Key, false);
			}
		}
		this.scenarioID = scenarioID;
	}

	public void Refresh(int scenarioID)
	{
		if (scenarioID != this.scenarioID)
		{
			Reset(scenarioID);
		}
		foreach (KeyValuePair<int, bool> item in skillStatus)
		{
			if (!item.Value)
			{
				TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(item.Key);
				bool flag = scenarioID == 60001 || AzurWorld.scenarioManager.ConditionChecker.CheckSkillUnlockCondition(item.Key);
				if ((data != null && AzurWorld.scenarioManager.ConditionChecker.Check(data.condition)) & flag)
				{
					newSkillUnlock.Add(item.Key);
					AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVDataNewSkill, VarList.Get().AddInt(item.Key));
				}
			}
		}
		foreach (int item2 in newSkillUnlock)
		{
			skillStatus.set_Item(item2, true);
		}
	}
}
