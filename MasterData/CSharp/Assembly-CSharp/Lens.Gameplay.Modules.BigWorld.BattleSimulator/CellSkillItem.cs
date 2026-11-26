using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellSkillItem : MonoBehaviour
{
	public LButton onClick;

	public LTextMeshProUGUI selectText;

	public LTextMeshProUGUI skillName;

	private SkillInfo m_skillInfo;

	private int m_slot;

	private EPetSkillSlotType m_petSkillSlotType;

	public void SetSkill(SkillInfo skillInfo, int slot, EPetSkillSlotType petSkillSlotType)
	{
		m_slot = slot;
		m_petSkillSlotType = petSkillSlotType;
		m_skillInfo = skillInfo;
		Refresh();
	}

	private void OnEnable()
	{
		onClick.onClick.AddListener(OnClickDown);
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		battleTeam.skillMove = (Action<int, int>)Delegate.Combine(battleTeam.skillMove, new Action<int, int>(SkillMove));
	}

	private void Refresh()
	{
		TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(m_skillInfo.skillId);
		if (data == null)
		{
			MJLog.LogError("{0}该技能配置不存在", m_skillInfo.skillId);
			skillName.text = $"{m_skillInfo.skillId}该技能配置不存在";
			return;
		}
		skillName.text = $"{m_skillInfo.skillId}-{data.name.value}";
		selectText.text = (m_skillInfo.select ? "已选择" : "未选择");
		ColorBlock colors = new ColorBlock
		{
			normalColor = (m_skillInfo.select ? Color.green : Color.white)
		};
		onClick.colors = colors;
	}

	private void OnClickDown()
	{
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_skillInfo.select = !m_skillInfo.select;
		if (m_skillInfo.select)
		{
			if (m_petSkillSlotType == EPetSkillSlotType.skillList)
			{
				int skillListCount = TDBaseTable<TDPetTable, TDPet, int>.GetData(battleTeam.GetPetIdByTeamIndex(m_slot)).skillListCount;
				List<int> petSmallSkillList = battleTeam.GetPetSmallSkillList(m_slot);
				if (petSmallSkillList != null && petSmallSkillList.Count >= skillListCount)
				{
					battleTeam.RemoveSmallSkill(m_slot, petSmallSkillList.get_Item(0));
					battleTeam.SetPetSmallSkill(m_slot, m_skillInfo.skillId);
				}
				else
				{
					battleTeam.SetPetSmallSkill(m_slot, m_skillInfo.skillId);
				}
			}
			else if (m_petSkillSlotType == EPetSkillSlotType.signatureSkillList)
			{
				List<int> signSkillList = battleTeam.GetSignSkillList(m_slot);
				int num = 1;
				if (signSkillList != null && signSkillList.Count >= num)
				{
					battleTeam.RemoveSkill(m_slot, signSkillList.get_Item(0));
					battleTeam.SetPetSkill(m_slot, m_skillInfo.skillId);
				}
				else
				{
					battleTeam.SetPetSkill(m_slot, m_skillInfo.skillId);
				}
			}
			else if (m_petSkillSlotType == EPetSkillSlotType.fPropertyskillList)
			{
				List<int> fPropertySkill = battleTeam.GetFPropertySkill(m_slot);
				if (fPropertySkill != null && fPropertySkill.Count >= 2)
				{
					battleTeam.RemoveFPropertySkill(m_slot, fPropertySkill.get_Item(0));
				}
				battleTeam.SetFPropertySkill(m_slot, m_skillInfo.skillId);
			}
			else if (m_petSkillSlotType == EPetSkillSlotType.rPropertyskillList)
			{
				List<int> rPropertySkill = battleTeam.GetRPropertySkill(m_slot);
				if (rPropertySkill != null && rPropertySkill.Count >= 2)
				{
					battleTeam.RemoveRPropertySkill(m_slot, rPropertySkill.get_Item(0));
				}
				battleTeam.SetRPropertySkill(m_slot, m_skillInfo.skillId);
			}
			else if (m_petSkillSlotType == EPetSkillSlotType.mountPropertySkillList)
			{
				List<int> mountPropertySkill = battleTeam.GetMountPropertySkill(m_slot);
				if (mountPropertySkill != null && mountPropertySkill.Count >= 2)
				{
					battleTeam.RemoveMountPropertySkill(m_slot, mountPropertySkill.get_Item(0));
				}
				battleTeam.SetMountPropertySkill(m_slot, m_skillInfo.skillId);
			}
			else
			{
				battleTeam.SetPetSkill(m_slot, m_skillInfo.skillId);
			}
		}
		else if (m_petSkillSlotType == EPetSkillSlotType.skillList)
		{
			battleTeam.RemoveSmallSkill(m_slot, m_skillInfo.skillId);
		}
		else if (m_petSkillSlotType == EPetSkillSlotType.rPropertyskillList)
		{
			battleTeam.RemoveRPropertySkill(m_slot, m_skillInfo.skillId);
		}
		else if (m_petSkillSlotType == EPetSkillSlotType.fPropertyskillList)
		{
			battleTeam.RemoveFPropertySkill(m_slot, m_skillInfo.skillId);
		}
		else if (m_petSkillSlotType == EPetSkillSlotType.mountPropertySkillList)
		{
			battleTeam.RemoveMountPropertySkill(m_slot, m_skillInfo.skillId);
		}
		else
		{
			battleTeam.RemoveSkill(m_slot, m_skillInfo.skillId);
		}
		Refresh();
	}

	private void SkillMove(int arg1, int arg2)
	{
		if (m_slot == arg1 && arg2 == m_skillInfo.skillId)
		{
			m_skillInfo.select = false;
			Refresh();
		}
	}

	private void OnDisable()
	{
		onClick.onClick.RemoveListener(OnClickDown);
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		battleTeam.skillMove = (Action<int, int>)Delegate.Remove(battleTeam.skillMove, new Action<int, int>(SkillMove));
	}
}
