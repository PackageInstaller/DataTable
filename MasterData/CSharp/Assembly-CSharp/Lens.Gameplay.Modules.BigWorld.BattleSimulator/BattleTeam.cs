using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class BattleTeam
{
	private Dictionary<int, TeamHeroData> m_currentTeam = new Dictionary<int, TeamHeroData>();

	private const string s_save_key = "manjuu_battle_simulator_setting";

	public Action<int, int> skillMove;

	public Action<int> heroSlotChange;

	public List<int> petCommonSkill = new List<int>();

	public Dictionary<int, TeamHeroData> currentTeam => m_currentTeam;

	public int controlId { get; set; }

	public BattleTeam()
	{
		LoadData();
	}

	private void LoadData()
	{
		object obj = new PlayerPrefsData().LoadData(typeof(TeamData), "manjuu_battle_simulator_setting");
		if (obj == null || !(obj is TeamData teamData))
		{
			return;
		}
		for (int i = 0; i < teamData.datas.Count; i++)
		{
			TeamHeroData teamHeroData = teamData.datas.get_Item(i);
			if (teamHeroData.id <= 0 || TDBaseTable<TDHeroTable, TDHero, int>.GetData(teamHeroData.id) == null)
			{
				teamHeroData.id = 0;
			}
			if (teamHeroData.templateId <= 0 || TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetData(teamHeroData.templateId) == null)
			{
				teamHeroData.templateId = 0;
			}
			if (teamHeroData.clothingId > 0)
			{
				TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(teamHeroData.clothingId);
				if (data.clothingid == 0 || data.hero != teamHeroData.id)
				{
					teamHeroData.clothingId = 0;
				}
			}
			else
			{
				teamHeroData.clothingId = 0;
			}
			if (teamHeroData.weaponSkinId > 0)
			{
				TDClothingItem data2 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(teamHeroData.weaponSkinId);
				if (data2 == null || data2.id == 0)
				{
					teamHeroData.weaponSkinId = 0;
				}
			}
			else
			{
				teamHeroData.weaponSkinId = 0;
			}
			if (teamHeroData.heroSkinId > 0)
			{
				TDClothingItem data3 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(teamHeroData.heroSkinId);
				if (data3 == null || data3.id == 0 || data3.typeId != 1)
				{
					teamHeroData.heroSkinId = 0;
				}
			}
			else
			{
				teamHeroData.heroSkinId = 0;
			}
			if (teamHeroData.teamPetData != null)
			{
				if (teamHeroData.teamPetData.id <= 0 || TDBaseTable<TDPetTable, TDPet, int>.GetData(teamHeroData.teamPetData.id) == null)
				{
					teamHeroData.teamPetData.id = 0;
				}
				if (teamHeroData.teamPetData.templateId <= 0 || TDBaseTable<TDTemplatePetlevelTable, TDTemplatePetlevel, int>.GetData(teamHeroData.teamPetData.templateId) == null)
				{
					teamHeroData.teamPetData.templateId = 0;
				}
			}
			if (teamHeroData.id != 0)
			{
				InitSkillList(teamHeroData.teamPetData);
				m_currentTeam.Add(i, teamHeroData);
			}
		}
	}

	private void InitSkillList(TeamPetData teamPetData)
	{
		if (teamPetData == null)
		{
			return;
		}
		teamPetData.skillList = new List<int>();
		teamPetData.smallSkill = new List<int>();
		teamPetData.fpSkill = new List<int>();
		teamPetData.rpSkill = new List<int>();
		teamPetData.mountPropertySkill = new List<int>();
		if (teamPetData.id == 0)
		{
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(teamPetData.id);
		if (data == null)
		{
			return;
		}
		List<List<int>> signatureSkillList = data.GetSignatureSkillList();
		if (signatureSkillList.Count > 0)
		{
			teamPetData.skillList.Add(signatureSkillList.get_Item(0).get_Item(1));
		}
		List<List<int>> blinkSkillList = data.GetBlinkSkillList();
		if (blinkSkillList.Count > 0)
		{
			teamPetData.skillList.Add(blinkSkillList.get_Item(0).get_Item(1));
		}
		int num = 0;
		foreach (List<int> skill in data.skillList)
		{
			teamPetData.smallSkill.Add(skill.get_Item(1));
			num++;
			if (num >= data.skillListCount)
			{
				break;
			}
		}
		foreach (KeyValuePair<int, int> fPropertyskill in data.fPropertyskillList)
		{
			teamPetData.skillList.Add(fPropertyskill.Value);
		}
		foreach (KeyValuePair<int, int> item in data.mountSkill)
		{
			teamPetData.skillList.Add(item.Value);
		}
		foreach (List<int> rPropertyskill in data.rPropertyskillList)
		{
			teamPetData.skillList.Add(rPropertyskill.get_Item(1));
		}
		foreach (KeyValuePair<int, int> breakSkill in data.breakSkillList)
		{
			teamPetData.skillList.Add(breakSkill.Value);
		}
		foreach (KeyValuePair<int, int> fixedSkill in data.fixedSkillList)
		{
			teamPetData.skillList.Add(fixedSkill.Value);
		}
	}

	public void SaveData()
	{
		PlayerPrefsData playerPrefsData = new PlayerPrefsData();
		TeamData teamData = new TeamData();
		for (int i = 0; i < 3; i++)
		{
			if (m_currentTeam.ContainsKey(i))
			{
				teamData.datas.Add(m_currentTeam.get_Item(i));
			}
		}
		playerPrefsData.SaveData(teamData, "manjuu_battle_simulator_setting");
	}

	public InjectData.PetData GetCSPetData(int heroId)
	{
		return new InjectData.PetData();
	}

	public List<TeamHeroData> GetSelectHeroList()
	{
		List<TeamHeroData> list = new List<TeamHeroData>();
		foreach (KeyValuePair<int, TeamHeroData> item in m_currentTeam)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public void SetTeamInfo(int index, int petId, int heroId)
	{
		if (heroId == 0 && m_currentTeam.ContainsKey(index))
		{
			m_currentTeam.Remove(index);
			return;
		}
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			value.id = heroId;
			if (value.teamPetData.id != petId)
			{
				value.teamPetData.id = petId;
				InitSkillList(value.teamPetData);
			}
		}
		else
		{
			TeamHeroData teamHeroData = new TeamHeroData();
			teamHeroData.id = heroId;
			teamHeroData.teamPetData = new TeamPetData();
			teamHeroData.teamPetData.id = petId;
			InitSkillList(teamHeroData.teamPetData);
			m_currentTeam.Add(index, teamHeroData);
		}
		SaveData();
	}

	public void SetHeroTemplateLevelId(int index, int templateId)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			value.templateId = templateId;
		}
		SaveData();
	}

	public void SetHeroGrade(int index, int grade)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			value.grade = grade;
		}
		SaveData();
	}

	public void SetWeaponSkinId(int index, int weaponSkinId)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			value.weaponSkinId = weaponSkinId;
		}
		SaveData();
	}

	public void SetClothingId(int index, int clothingId)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			value.clothingId = clothingId;
		}
		SaveData();
	}

	public void SetHeroSkinId(int index, int heroSkinId)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			value.heroSkinId = heroSkinId;
		}
		SaveData();
	}

	public int GetHeroSkinIdByTeamIndex(int index)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			return value.heroSkinId;
		}
		return 0;
	}

	public void SetPetTemplateLevelId(int index, int templateId)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			value.teamPetData.templateId = templateId;
		}
		SaveData();
	}

	public TeamHeroData GetHeroSimulateDataByConfigId(int configId)
	{
		foreach (TeamHeroData value in m_currentTeam.Values)
		{
			if (value.id == configId)
			{
				return value;
			}
		}
		return null;
	}

	public int GetPetIdByTeamIndex(int index)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			if (value.teamPetData != null)
			{
				return value.teamPetData.id;
			}
			return 0;
		}
		return 0;
	}

	public int GetHeroIdByTeamIndex(int index)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			return value.id;
		}
		return 0;
	}

	public int GetHeroIndexByHeroId(int heroId)
	{
		foreach (KeyValuePair<int, TeamHeroData> item in m_currentTeam)
		{
			if (item.Value.id == heroId)
			{
				return item.Key;
			}
		}
		return -1;
	}

	public List<int> GetPetSkillList(int index)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			if (value.teamPetData != null)
			{
				return value.teamPetData.skillList;
			}
			return null;
		}
		return null;
	}

	public List<int> GetPetSmallSkillList(int index)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			if (value.teamPetData != null)
			{
				return value.teamPetData.smallSkill;
			}
			return null;
		}
		return null;
	}

	public void SetPetSmallSkill(int index, int skillId)
	{
		if (m_currentTeam.TryGetValue(index, out var value) && value.teamPetData != null)
		{
			if (value.teamPetData.smallSkill == null)
			{
				value.teamPetData.smallSkill = new List<int>();
			}
			if (!value.teamPetData.smallSkill.Contains(skillId))
			{
				value.teamPetData.smallSkill.Add(skillId);
			}
		}
	}

	public void SetPetSkill(int index, int skillId)
	{
		if (m_currentTeam.TryGetValue(index, out var value) && value.teamPetData != null)
		{
			if (value.teamPetData.skillList == null)
			{
				value.teamPetData.skillList = new List<int>();
			}
			if (!value.teamPetData.skillList.Contains(skillId))
			{
				value.teamPetData.skillList.Add(skillId);
			}
		}
	}

	public List<int> GetSignSkillList(int index)
	{
		int petIdByTeamIndex = GetPetIdByTeamIndex(index);
		if (petIdByTeamIndex == 0)
		{
			return null;
		}
		List<int> petSkillList = GetPetSkillList(index);
		if (petSkillList == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (List<int> signatureSkill in TDBaseTable<TDPetTable, TDPet, int>.GetData(petIdByTeamIndex).signatureSkillList)
		{
			if (petSkillList.Contains(signatureSkill.get_Item(1)))
			{
				list.Add(signatureSkill.get_Item(1));
			}
		}
		return list;
	}

	public void RemoveSkill(int index, int skillId)
	{
		if (m_currentTeam.TryGetValue(index, out var value) && value.teamPetData != null && value.teamPetData.skillList != null && value.teamPetData.skillList.Contains(skillId))
		{
			value.teamPetData.skillList.Remove(skillId);
			skillMove?.Invoke(index, skillId);
		}
	}

	public void RemoveSmallSkill(int index, int skillId)
	{
		if (m_currentTeam.TryGetValue(index, out var value) && value.teamPetData != null && value.teamPetData.smallSkill != null && value.teamPetData.smallSkill.Contains(skillId))
		{
			value.teamPetData.smallSkill.Remove(skillId);
			skillMove?.Invoke(index, skillId);
		}
	}

	public void SetFPropertySkill(int index, int skillId)
	{
		if (m_currentTeam.TryGetValue(index, out var value) && value.teamPetData != null)
		{
			TeamPetData teamPetData = value.teamPetData;
			if (teamPetData.fpSkill == null)
			{
				teamPetData.fpSkill = new List<int>();
			}
			if (!value.teamPetData.fpSkill.Contains(skillId))
			{
				value.teamPetData.fpSkill.Add(skillId);
			}
		}
	}

	public List<int> GetFPropertySkill(int index)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			return value.teamPetData?.fpSkill;
		}
		return null;
	}

	public List<int> GetFPropertySkillByPetId(int petId)
	{
		foreach (TeamHeroData value in m_currentTeam.Values)
		{
			if (value.teamPetData != null && value.teamPetData.id == petId)
			{
				return value.teamPetData.fpSkill;
			}
		}
		return null;
	}

	public void RemoveFPropertySkill(int index, int skillId)
	{
		if (m_currentTeam.TryGetValue(index, out var value) && value.teamPetData?.fpSkill != null && value.teamPetData.fpSkill.Contains(skillId))
		{
			value.teamPetData.fpSkill.Remove(skillId);
			skillMove?.Invoke(index, skillId);
		}
	}

	public void SetRPropertySkill(int index, int skillId)
	{
		if (m_currentTeam.TryGetValue(index, out var value) && value.teamPetData != null)
		{
			TeamPetData teamPetData = value.teamPetData;
			if (teamPetData.rpSkill == null)
			{
				teamPetData.rpSkill = new List<int>();
			}
			if (!value.teamPetData.rpSkill.Contains(skillId))
			{
				value.teamPetData.rpSkill.Add(skillId);
			}
		}
	}

	public List<int> GetRPropertySkill(int index)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			return value.teamPetData?.rpSkill;
		}
		return null;
	}

	public List<int> GetRPropertySkillByPetId(int petId)
	{
		foreach (TeamHeroData value in m_currentTeam.Values)
		{
			if (value.teamPetData != null && value.teamPetData.id == petId)
			{
				return value.teamPetData.rpSkill;
			}
		}
		return null;
	}

	public void RemoveRPropertySkill(int index, int skillId)
	{
		if (m_currentTeam.TryGetValue(index, out var value) && value.teamPetData?.rpSkill != null && value.teamPetData.rpSkill.Contains(skillId))
		{
			value.teamPetData.rpSkill.Remove(skillId);
			skillMove?.Invoke(index, skillId);
		}
	}

	public void SetMountPropertySkill(int index, int skillId)
	{
		if (m_currentTeam.TryGetValue(index, out var value) && value.teamPetData != null)
		{
			TeamPetData teamPetData = value.teamPetData;
			if (teamPetData.mountPropertySkill == null)
			{
				teamPetData.mountPropertySkill = new List<int>();
			}
			if (!value.teamPetData.mountPropertySkill.Contains(skillId))
			{
				value.teamPetData.mountPropertySkill.Add(skillId);
			}
		}
	}

	public List<int> GetMountPropertySkill(int index)
	{
		if (m_currentTeam.TryGetValue(index, out var value))
		{
			return value.teamPetData?.mountPropertySkill;
		}
		return null;
	}

	public List<int> GetMountPropertySkillByPetId(int petId)
	{
		foreach (TeamHeroData value in m_currentTeam.Values)
		{
			if (value.teamPetData != null && value.teamPetData.id == petId)
			{
				return value.teamPetData.mountPropertySkill;
			}
		}
		return null;
	}

	public void RemoveMountPropertySkill(int index, int skillId)
	{
		if (m_currentTeam.TryGetValue(index, out var value) && value.teamPetData?.mountPropertySkill != null && value.teamPetData.mountPropertySkill.Contains(skillId))
		{
			value.teamPetData.mountPropertySkill.Remove(skillId);
			skillMove?.Invoke(index, skillId);
		}
	}

	[BlackList]
	public List<CellItemInfo> GetPetList(string search)
	{
		List<CellItemInfo> list = new List<CellItemInfo>();
		if (string.IsNullOrEmpty(search))
		{
			list.Add(new CellItemInfo
			{
				id = 0,
				name = "空"
			});
		}
		foreach (KeyValuePair<int, TDPet> item in TDBaseTable<TDPetTable, TDPet, int>.GetInstance())
		{
			TDPet value = item.Value;
			string text = $"{value.id}-{value.name.value}";
			if (string.IsNullOrEmpty(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = "空"
				});
			}
			else if (text.Contains(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = text
				});
			}
		}
		return list;
	}

	[BlackList]
	public List<CellItemInfo> GetHeroList(string search)
	{
		List<CellItemInfo> list = new List<CellItemInfo>();
		list.Add(new CellItemInfo
		{
			id = 0,
			name = "空"
		});
		foreach (KeyValuePair<int, TDHero> item in TDBaseTable<TDHeroTable, TDHero, int>.GetInstance())
		{
			TDHero value = item.Value;
			string value2 = value.name.value;
			if (value.isUsable == 1)
			{
				if (string.IsNullOrEmpty(search))
				{
					list.Add(new CellItemInfo
					{
						id = value.id,
						name = value2
					});
				}
				else if (value2.Contains(search))
				{
					list.Add(new CellItemInfo
					{
						id = value.id,
						name = value2
					});
				}
				else if (value.id.ToString().Contains(search))
				{
					list.Add(new CellItemInfo
					{
						id = value.id,
						name = value2
					});
				}
			}
		}
		return list;
	}

	[BlackList]
	public List<CellItemInfo> GetHeroTemplateList(string search)
	{
		List<CellItemInfo> list = new List<CellItemInfo>();
		list.Add(new CellItemInfo
		{
			id = 0,
			name = "空"
		});
		foreach (KeyValuePair<int, TDTemplateHerolevel> item in TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetInstance())
		{
			TDTemplateHerolevel value = item.Value;
			string name = value.GetName();
			if (string.IsNullOrEmpty(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = name
				});
			}
			else if (name.Contains(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = name
				});
			}
			else if (name.Contains(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = name
				});
			}
		}
		return list;
	}

	[BlackList]
	public List<CellItemInfo> GetHeroGradeList(int id)
	{
		List<CellItemInfo> list = new List<CellItemInfo>();
		list.Add(new CellItemInfo
		{
			id = 0,
			name = "空"
		});
		foreach (KeyValuePair<int, TDHeroGrade> item in TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance())
		{
			TDHeroGrade value = item.Value;
			if (value.heroId == id)
			{
				string name = $"{value.grade}-{value.title}";
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = name
				});
			}
		}
		return list;
	}

	[BlackList]
	public List<CellItemInfo> GetHeroClothingList(int heroId)
	{
		List<CellItemInfo> list = new List<CellItemInfo>();
		List<int> clothingIdsByHeroId = TDHeroClothingTable.GetClothingIdsByHeroId(heroId);
		if (clothingIdsByHeroId == null || clothingIdsByHeroId.Count == 0)
		{
			return list;
		}
		foreach (int item in clothingIdsByHeroId)
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(item);
			if (data.clothingid != 0)
			{
				string name = $"{data.clothingid}-{data.name.value}";
				list.Add(new CellItemInfo
				{
					id = data.clothingid,
					name = name
				});
			}
		}
		return list;
	}

	[BlackList]
	public List<CellItemInfo> GetWeaponSkinList(string search)
	{
		List<CellItemInfo> list = new List<CellItemInfo>();
		list.Add(new CellItemInfo
		{
			id = 0,
			name = "空"
		});
		foreach (KeyValuePair<int, TDClothingItem> item in TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance())
		{
			TDClothingItem value = item.Value;
			string text = $"{value.id}-{value.nameM.value}";
			if (value.typeId == 5)
			{
				if (string.IsNullOrEmpty(search))
				{
					list.Add(new CellItemInfo
					{
						id = value.id,
						name = text
					});
				}
				else if (value.weaponAvatarF.Count != 0 && (text.Contains(search) || value.id.ToString().Contains(search)))
				{
					list.Add(new CellItemInfo
					{
						id = value.id,
						name = text
					});
				}
			}
		}
		return list;
	}

	[BlackList]
	public List<CellItemInfo> GetHeroSkinList(string search)
	{
		List<CellItemInfo> list = new List<CellItemInfo>();
		list.Add(new CellItemInfo
		{
			id = 0,
			name = "空"
		});
		foreach (KeyValuePair<int, TDClothingItem> item in TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance())
		{
			TDClothingItem value = item.Value;
			if (value.typeId == 1)
			{
				string text = $"{value.id}-{value.nameM.value}";
				if (string.IsNullOrEmpty(search))
				{
					list.Add(new CellItemInfo
					{
						id = value.id,
						name = text
					});
				}
				else if (text.Contains(search) || value.id.ToString().Contains(search))
				{
					list.Add(new CellItemInfo
					{
						id = value.id,
						name = text
					});
				}
			}
		}
		return list;
	}

	[BlackList]
	public List<CellItemInfo> GetPetLevelTemplateList(string search)
	{
		List<CellItemInfo> list = new List<CellItemInfo>();
		list.Add(new CellItemInfo
		{
			id = 0,
			name = "空"
		});
		foreach (KeyValuePair<int, TDTemplatePetlevel> item in TDBaseTable<TDTemplatePetlevelTable, TDTemplatePetlevel, int>.GetInstance())
		{
			TDTemplatePetlevel value = item.Value;
			string name = value.GetName();
			if (string.IsNullOrEmpty(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = name
				});
			}
			else if (name.Contains(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = name
				});
			}
			else if (name.Contains(search))
			{
				list.Add(new CellItemInfo
				{
					id = value.id,
					name = name
				});
			}
		}
		return list;
	}
}
