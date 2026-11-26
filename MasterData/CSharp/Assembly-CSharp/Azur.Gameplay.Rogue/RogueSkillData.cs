using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Rogue;

public class RogueSkillData : BaseRogueData
{
	private Dictionary<int, RogueSkill> m_skills = new Dictionary<int, RogueSkill>();

	private List<RogueSkill> m_skillList = new List<RogueSkill>();

	private Dictionary<int, RogueSkillLine> m_skillLines = new Dictionary<int, RogueSkillLine>();

	private List<RogueSkillLine> m_skillLinesList = new List<RogueSkillLine>();

	private Queue<int> searchQueue = new Queue<int>();

	private HashSet<int> visitedSet = new HashSet<int>();

	public Dictionary<int, RogueSkill> Skills => m_skills;

	public List<RogueSkill> SkillList => m_skillList;

	public Dictionary<int, RogueSkillLine> SkillLines => m_skillLines;

	public List<RogueSkillLine> SkillLinesList => m_skillLinesList;

	public int SkillCurrencyId => TDGameExtend.intVal(TDGameTable.GetData("ROGUE_SKILL_COIN_ID"));

	private void InitSkillData()
	{
		m_skills.Clear();
		m_skillList.Clear();
		foreach (KeyValuePair<int, TDRogueSkillTree> item in TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance())
		{
			TDRogueSkillTree value = item.Value;
			RogueSkill rogueSkill = new RogueSkill();
			rogueSkill.cfg = value;
			rogueSkill.hasUnlocked = false;
			m_skills.set_Item(value.id, rogueSkill);
			m_skillList.Add(rogueSkill);
		}
	}

	private void InitSkillLineData()
	{
		m_skillLines.Clear();
		m_skillLinesList.Clear();
		foreach (KeyValuePair<int, TDRogueSkillTree> item in TDBaseTable<TDRogueSkillTreeTable, TDRogueSkillTree, int>.GetInstance())
		{
			TDRogueSkillTree value = item.Value;
			List<int> linkid = value.linkid;
			int id = value.id;
			foreach (int item2 in linkid)
			{
				int lineHash = GetLineHash(id, item2);
				if (!m_skillLines.ContainsKey(lineHash))
				{
					RogueSkillLine rogueSkillLine = new RogueSkillLine(id, item2);
					rogueSkillLine.skillIdA = id;
					rogueSkillLine.skillIdB = item2;
					switch (UnityEngine.Random.Range(1, 5))
					{
					case 2:
						rogueSkillLine.state = ERogueSkillPointLineState.AllActive;
						break;
					case 3:
						rogueSkillLine.state = ERogueSkillPointLineState.SideCanActive;
						break;
					default:
						rogueSkillLine.state = ERogueSkillPointLineState.Other;
						break;
					}
					m_skillLines.set_Item(lineHash, rogueSkillLine);
					m_skillLinesList.Add(rogueSkillLine);
				}
			}
		}
		RefreshSkillLineState();
	}

	public void RefreshSkillLineState()
	{
		if (m_skillLinesList.Count == 0)
		{
			return;
		}
		foreach (RogueSkillLine skillLines in m_skillLinesList)
		{
			RogueSkill skillData = GetSkillData(skillLines.skillIdA);
			RogueSkill skillData2 = GetSkillData(skillLines.skillIdB);
			int id = skillData.cfg.id;
			int id2 = skillData2.cfg.id;
			bool flag = skillData.cfg.type == 0;
			bool flag2 = skillData2.cfg.type == 0;
			if (flag & flag2)
			{
				skillLines.state = ERogueSkillPointLineState.Other;
				continue;
			}
			if (!flag && !flag2)
			{
				if (skillData.hasUnlocked && skillData2.hasUnlocked)
				{
					skillLines.state = ERogueSkillPointLineState.AllActive;
					continue;
				}
				if (GetSkillCanActive(id) || GetSkillCanActive(id2))
				{
					skillLines.state = ERogueSkillPointLineState.SideCanActive;
					continue;
				}
				skillLines.state = ERogueSkillPointLineState.Other;
			}
			(List<int> StartSkills, List<int> EndSkills) associatedSkillIds = GetAssociatedSkillIds(skillLines);
			List<int> item = associatedSkillIds.StartSkills;
			List<int> item2 = associatedSkillIds.EndSkills;
			bool flag3 = false;
			bool flag4 = false;
			foreach (int item3 in item)
			{
				RogueSkill skillData3 = GetSkillData(item3);
				if (!flag3 && skillData3 != null && skillData3.hasUnlocked)
				{
					flag3 = true;
				}
				if (!flag4 && GetSkillCanActive(item3))
				{
					flag4 = true;
				}
			}
			bool flag5 = false;
			bool flag6 = false;
			foreach (int item4 in item2)
			{
				RogueSkill skillData4 = GetSkillData(item4);
				if (!flag5 && skillData4 != null && skillData4.hasUnlocked)
				{
					flag5 = true;
				}
				if (!flag6 && GetSkillCanActive(item4))
				{
					flag6 = true;
				}
			}
			if (flag3 & flag5)
			{
				skillLines.state = ERogueSkillPointLineState.AllActive;
			}
			else if (flag4 | flag6)
			{
				skillLines.state = ERogueSkillPointLineState.SideCanActive;
			}
			else
			{
				skillLines.state = ERogueSkillPointLineState.Other;
			}
			AzurCollectionPool<List<int>, int>.Release(item);
			AzurCollectionPool<List<int>, int>.Release(item2);
		}
	}

	public (List<int> StartSkills, List<int> EndSkills) GetAssociatedSkillIds(RogueSkillLine line)
	{
		List<int> skills = AzurCollectionPool<List<int>, int>.Get();
		List<int> skills2 = AzurCollectionPool<List<int>, int>.Get();
		int skillIdA = line.skillIdA;
		int skillIdB = line.skillIdB;
		ProcessSkillId(skillIdA, ref skills, skillIdB);
		ProcessSkillId(skillIdB, ref skills2, skillIdA);
		return (StartSkills: skills, EndSkills: skills2);
	}

	private void ProcessSkillId(int skillId, ref List<int> skills, int exclude = 0)
	{
		RogueSkill skillData = GetSkillData(skillId);
		if (skillData == null)
		{
			return;
		}
		if (skillData.cfg.type == 0)
		{
			foreach (int item in skillData.cfg.linkid)
			{
				if (exclude > 0 && item != exclude)
				{
					ProcessSkillId(item, ref skills);
				}
			}
			return;
		}
		if (!skills.Contains(skillId) && exclude > 0 && skillId != exclude)
		{
			skills.Add(skillId);
		}
	}

	public RogueSkillLine GetSkillLine(int skillIdA, int skillIdB)
	{
		int lineHash = GetLineHash(skillIdA, skillIdB);
		if (m_skillLines.ContainsKey(lineHash))
		{
			return m_skillLines.get_Item(lineHash);
		}
		return null;
	}

	private int GetLineHash(int skillIdA, int skillIdB)
	{
		if (skillIdA > skillIdB)
		{
			return HashCode.Combine(skillIdB, skillIdA);
		}
		return HashCode.Combine(skillIdA, skillIdB);
	}

	public RogueSkill GetSkillData(int skillId)
	{
		if (m_skills.ContainsKey(skillId))
		{
			return m_skills.get_Item(skillId);
		}
		return null;
	}

	public bool GetSkillHasUnlocked(int skillId)
	{
		return GetSkillData(skillId)?.hasUnlocked ?? false;
	}

	public int GetCurUnlockedSkillCount()
	{
		if (m_skillList.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (RogueSkill skill in m_skillList)
		{
			if (skill.hasUnlocked)
			{
				num++;
			}
		}
		return num;
	}

	public int GetCurUsePointCount()
	{
		if (m_skillList.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (RogueSkill skill in m_skillList)
		{
			if (skill.hasUnlocked)
			{
				num += skill.cfg.cost;
			}
		}
		return num;
	}

	public int GetAllSkillCount()
	{
		return m_skillList.Count;
	}

	public bool GetSkillCanActive(int skillId)
	{
		if (SkillCanUnlock(skillId))
		{
			return GetPointEnoughUnlock(skillId);
		}
		return false;
	}

	public bool HasSkillAllUnlocked()
	{
		int curUnlockedSkillCount = GetCurUnlockedSkillCount();
		int allSkillCount = GetAllSkillCount();
		return curUnlockedSkillCount >= allSkillCount;
	}

	public bool GetPointEnoughUnlock(int skillId)
	{
		RogueSkill skillData = GetSkillData(skillId);
		if (skillData == null)
		{
			return false;
		}
		return AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(SkillCurrencyId) >= skillData.cfg.cost;
	}

	public bool SkillCanUnlock(int skillId)
	{
		if (!m_skills.ContainsKey(skillId))
		{
			return false;
		}
		if (m_skills.get_Item(skillId).cfg.isinitial)
		{
			return true;
		}
		searchQueue.Clear();
		visitedSet.Clear();
		searchQueue.Enqueue(skillId);
		visitedSet.Add(skillId);
		while (searchQueue.Count > 0)
		{
			int key = searchQueue.Dequeue();
			foreach (int item in m_skills.get_Item(key).cfg.linkid)
			{
				if (!visitedSet.Contains(item))
				{
					visitedSet.Add(item);
					RogueSkill rogueSkill = m_skills.get_Item(item);
					bool flag = rogueSkill.cfg.type == 0;
					if (!flag && rogueSkill.hasUnlocked)
					{
						return true;
					}
					if (flag)
					{
						searchQueue.Enqueue(item);
					}
				}
			}
		}
		return false;
	}

	public void UnlockSkillGroup(uint[] skillIds)
	{
		if (m_skills.Count != 0 && skillIds != null && skillIds.Length != 0)
		{
			foreach (uint skillId in skillIds)
			{
				UnlockSkillSingle(skillId);
			}
		}
	}

	public void UnlockSkillSingle(uint skillId)
	{
		if (m_skills.TryGetValue((int)skillId, out var value))
		{
			value.hasUnlocked = true;
		}
	}

	public void ResetAllSkill()
	{
		if (m_skillList.Count == 0)
		{
			return;
		}
		foreach (RogueSkill skill in m_skillList)
		{
			skill.hasUnlocked = false;
		}
	}

	public override void OnReset()
	{
		m_skills.Clear();
		m_skillList.Clear();
		m_skillLines.Clear();
		m_skillLinesList.Clear();
		searchQueue.Clear();
		visitedSet.Clear();
	}
}
