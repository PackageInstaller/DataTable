using System.Collections.Generic;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class PetSkillList : MonoBehaviour
{
	public struct PetSkill
	{
		public List<int> skills;

		public List<int> smallSKill;
	}

	public PetSkillSlot signatureSkillList;

	public PetSkillSlot skillList;

	public PetSkillSlot fPropertyskillList;

	public PetSkillSlot rPropertyskillList;

	public PetSkillSlot breakSkillList;

	public PetSkillSlot fixedSkillList;

	public PetSkillSlot mountPropertyskillList;

	public PetSkillSlot blinkSkillList;

	private List<SkillInfo> signatureSkillListSkill = new List<SkillInfo>();

	private List<SkillInfo> blinkSkillListSkill = new List<SkillInfo>();

	private List<SkillInfo> skillListSkill = new List<SkillInfo>();

	private List<SkillInfo> fPropertyskillListSkill = new List<SkillInfo>();

	private List<SkillInfo> breakSkillListSkill = new List<SkillInfo>();

	private List<SkillInfo> fixedSkillListSkill = new List<SkillInfo>();

	private List<SkillInfo> rPropertyskillListSkill = new List<SkillInfo>();

	private List<SkillInfo> mountPropertyskillListSkill = new List<SkillInfo>();

	private int m_slot;

	private bool FilterSkill(int skillId, string search)
	{
		if (string.IsNullOrEmpty(search))
		{
			return true;
		}
		TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillId);
		if (data == null)
		{
			return false;
		}
		return $"{skillId}-{data.name.value}".Contains(search);
	}

	public void RefreshSkill(int petId, PetSkill petSkill, string search)
	{
		CreateSkillList(petId, petSkill, search);
		signatureSkillList.RefreshSkill(signatureSkillListSkill, m_slot);
		blinkSkillList.RefreshSkill(blinkSkillListSkill, m_slot);
		skillList.RefreshSkill(skillListSkill, m_slot);
		fPropertyskillList.RefreshSkill(fPropertyskillListSkill, m_slot);
		rPropertyskillList.RefreshSkill(rPropertyskillListSkill, m_slot);
		mountPropertyskillList.RefreshSkill(mountPropertyskillListSkill, m_slot);
		breakSkillList.RefreshSkill(breakSkillListSkill, m_slot);
		fixedSkillList.RefreshSkill(fixedSkillListSkill, m_slot);
	}

	private void CreateSkillList(int petId, PetSkill petSkill, string search)
	{
		signatureSkillListSkill.Clear();
		blinkSkillListSkill.Clear();
		skillListSkill.Clear();
		fPropertyskillListSkill.Clear();
		rPropertyskillListSkill.Clear();
		mountPropertyskillListSkill.Clear();
		breakSkillListSkill.Clear();
		fixedSkillListSkill.Clear();
		if (petSkill.skills == null || petSkill.smallSKill == null || petId == 0)
		{
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId);
		foreach (List<int> signatureSkill in data.signatureSkillList)
		{
			if (FilterSkill(signatureSkill.get_Item(1), search))
			{
				SkillInfo item = new SkillInfo
				{
					skillId = signatureSkill.get_Item(1),
					select = petSkill.skills.Contains(signatureSkill.get_Item(1))
				};
				signatureSkillListSkill.Add(item);
			}
		}
		foreach (List<int> blinkSkill in data.blinkSkillList)
		{
			if (FilterSkill(blinkSkill.get_Item(1), search))
			{
				SkillInfo item2 = new SkillInfo
				{
					skillId = blinkSkill.get_Item(1),
					select = petSkill.skills.Contains(blinkSkill.get_Item(1))
				};
				blinkSkillListSkill.Add(item2);
			}
		}
		foreach (List<int> skill in data.skillList)
		{
			if (FilterSkill(skill.get_Item(1), search))
			{
				SkillInfo item3 = new SkillInfo
				{
					skillId = skill.get_Item(1),
					select = petSkill.smallSKill.Contains(skill.get_Item(1))
				};
				skillListSkill.Add(item3);
			}
		}
		List<int> petCommonSkill = BattleSimulatorManager.instance.battleTeam.petCommonSkill;
		for (int i = 0; i < petCommonSkill.Count; i++)
		{
			if (!(TDBaseTable<TDSkillTable, TDSkill, int>.GetData(petCommonSkill.get_Item(i)) == null) && FilterSkill(petCommonSkill.get_Item(i), search))
			{
				SkillInfo item4 = new SkillInfo
				{
					skillId = petCommonSkill.get_Item(i),
					select = petSkill.smallSKill.Contains(petCommonSkill.get_Item(i))
				};
				skillListSkill.Add(item4);
			}
		}
		foreach (KeyValuePair<int, int> fPropertyskill in data.fPropertyskillList)
		{
			if (FilterSkill(fPropertyskill.Value, search))
			{
				SkillInfo item5 = new SkillInfo
				{
					skillId = fPropertyskill.Value,
					select = petSkill.skills.Contains(fPropertyskill.Value)
				};
				fPropertyskillListSkill.Add(item5);
			}
		}
		foreach (List<int> rPropertyskill in data.rPropertyskillList)
		{
			if (FilterSkill(rPropertyskill.get_Item(1), search))
			{
				SkillInfo item6 = new SkillInfo
				{
					skillId = rPropertyskill.get_Item(1),
					select = petSkill.skills.Contains(rPropertyskill.get_Item(1))
				};
				rPropertyskillListSkill.Add(item6);
			}
		}
		foreach (KeyValuePair<int, int> item10 in data.mountSkill)
		{
			if (FilterSkill(item10.Value, search))
			{
				SkillInfo item7 = new SkillInfo
				{
					skillId = item10.Value,
					select = petSkill.skills.Contains(item10.Value)
				};
				mountPropertyskillListSkill.Add(item7);
			}
		}
		foreach (KeyValuePair<int, int> breakSkill in data.breakSkillList)
		{
			if (FilterSkill(breakSkill.Value, search))
			{
				SkillInfo item8 = new SkillInfo
				{
					skillId = breakSkill.Value,
					select = petSkill.skills.Contains(breakSkill.Value)
				};
				breakSkillListSkill.Add(item8);
			}
		}
		foreach (KeyValuePair<int, int> fixedSkill in data.fixedSkillList)
		{
			if (FilterSkill(fixedSkill.Value, search))
			{
				SkillInfo item9 = new SkillInfo
				{
					skillId = fixedSkill.Value,
					select = petSkill.skills.Contains(fixedSkill.Value)
				};
				fixedSkillListSkill.Add(item9);
			}
		}
	}

	public void SetData(int petId, int slotIndex, PetSkill petSkill, string search)
	{
		m_slot = slotIndex;
		CreateSkillList(petId, petSkill, search);
		signatureSkillList.SetData(signatureSkillListSkill, m_slot);
		blinkSkillList.SetData(blinkSkillListSkill, m_slot);
		skillList.SetData(skillListSkill, m_slot);
		fPropertyskillList.SetData(fPropertyskillListSkill, m_slot);
		rPropertyskillList.SetData(rPropertyskillListSkill, m_slot);
		mountPropertyskillList.SetData(mountPropertyskillListSkill, m_slot);
		breakSkillList.SetData(breakSkillListSkill, m_slot);
		fixedSkillList.SetData(fixedSkillListSkill, m_slot);
	}
}
