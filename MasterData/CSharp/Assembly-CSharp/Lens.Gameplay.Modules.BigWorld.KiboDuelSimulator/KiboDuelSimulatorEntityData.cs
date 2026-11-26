using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;

[Serializable]
public class KiboDuelSimulatorEntityData
{
	public int playerEntityId;

	public List<int> playerSkillList = new List<int>(2) { 0, 0 };

	public List<KiboSimulatorKiboData> kiboTeamList = new List<KiboSimulatorKiboData>(8)
	{
		new KiboSimulatorKiboData(),
		new KiboSimulatorKiboData(),
		new KiboSimulatorKiboData(),
		new KiboSimulatorKiboData(),
		new KiboSimulatorKiboData(),
		new KiboSimulatorKiboData(),
		new KiboSimulatorKiboData(),
		new KiboSimulatorKiboData()
	};

	public virtual int GetEntityId()
	{
		return playerEntityId;
	}

	public List<List<SkillBaseData>> GetSkillInfo(int index)
	{
		List<List<SkillBaseData>> list = new List<List<SkillBaseData>>(2)
		{
			new List<SkillBaseData>(),
			new List<SkillBaseData>()
		};
		KiboSimulatorKiboData kiboSimulatorKiboData = kiboTeamList.get_Item(index);
		int kiBoSkillLevel = DataPropertyUtility.GetKiBoSkillLevel(kiboSimulatorKiboData.kiboId, kiboSimulatorKiboData.level);
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(kiboSimulatorKiboData.kiboId);
		foreach (List<int> kiboSkill in data.kiboSkillList)
		{
			if (kiboSkill != null && kiboSkill.Count >= 2)
			{
				list.get_Item(1).Add(new SkillBaseData
				{
					skillId = kiboSkill.get_Item(1),
					skillLevel = kiBoSkillLevel,
					skillSlot = kiboSkill.get_Item(0)
				});
			}
		}
		foreach (KeyValuePair<int, int> bPropertyskill in data.bPropertyskillList)
		{
			list.get_Item(0).Add(new SkillBaseData
			{
				skillId = bPropertyskill.Value,
				skillLevel = kiBoSkillLevel,
				skillSlot = bPropertyskill.Key
			});
		}
		foreach (KeyValuePair<int, int> kiboBPropertyskill in data.kiboBPropertyskillList)
		{
			list.get_Item(0).Add(new SkillBaseData
			{
				skillId = kiboBPropertyskill.Value,
				skillLevel = kiBoSkillLevel,
				skillSlot = kiboBPropertyskill.Key
			});
		}
		return list;
	}

	public List<int> GetPlayerSkillList()
	{
		bool flag = false;
		for (int i = 0; i < 2; i++)
		{
			if (playerSkillList.get_Item(i) == 0)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return playerSkillList;
		}
		TDGame data = TDGameTable.GetData("KIBO_DUEL_HERO_SKILL");
		return new List<int>
		{
			TDGameExtend.listVal(data).get_Item(0),
			TDGameExtend.listVal(data).get_Item(1)
		};
	}
}
