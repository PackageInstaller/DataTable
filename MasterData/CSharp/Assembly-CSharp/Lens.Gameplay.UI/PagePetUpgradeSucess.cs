using System.Collections.Generic;
using System.Text.RegularExpressions;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PagePetUpgradeSucess")]
public class PagePetUpgradeSucess : Page
{
	protected const string MODULE_UPGRATE_BASE = "module_UpgrateBase";

	protected const string LIST_SKILL = "list_skill";

	protected UIBindingBinderWrap<ModuleUpgrateBase> m_moduleUpgrateBase;

	protected LListBinderModuleWrap<CellPetSkillUp> m_listSkill;

	private static readonly Regex SkillLvRegex = new Regex("\\d+");

	private ulong m_petGuid;

	private readonly List<CellPetSkillUpParams> m_skillData = new List<CellPetSkillUpParams>();

	private static int PetSpecialSkill => TDGameTable.GetData("PET_SIGNATURESKILLLIST").intVal;

	private static IReadOnlyList<int> PetNormalSkill => TDGameTable.GetData("PET_SKILLLIST").listVal;

	private static int PetBreakSkill => TDGameTable.GetData("PET_BREAKSKILLLIST").intVal;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleUpgrateBase = new UIBindingBinderWrap<ModuleUpgrateBase>("module_UpgrateBase", bind, this);
		m_listSkill = new LListBinderModuleWrap<CellPetSkillUp>("list_skill", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleUpgrateBase.Dispose();
		m_listSkill.Dispose();
	}

	public override void Created()
	{
		m_listSkill.SetOnAddAction(OnSkillItemAdd);
	}

	public override void OnClose()
	{
		m_listSkill.SetOnAddAction(null);
		m_skillData.Clear();
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_petGuid = 0uL;
		m_skillData.Clear();
		if (options is PagePetUpgradeSucessOptions pagePetUpgradeSucessOptions)
		{
			m_petGuid = pagePetUpgradeSucessOptions.petGuid;
		}
		else if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			m_petGuid = luaUIOptions.Get<ulong>("petGuid");
		}
		if (m_petGuid != 0L)
		{
			RefreshPage();
		}
	}

	private void RefreshPage()
	{
		PetData petItem = AzurWorld.petMgr.GetPetItem(m_petGuid);
		if (petItem == null)
		{
			m_listSkill.Count = 0;
			return;
		}
		int petStage = GetPetStage(m_petGuid);
		m_moduleUpgrateBase.Value?.InitModule(new ModuleUpgrateBaseParams("", petStage.ToString(), TDWordsTable.Get("upgrade_feedback_pet_star_level_up"), () =>
		{
			UIManager.Close(name);
		}));
		List<CellPetSkillUpParams> petInherentSkills = GetPetInherentSkills(petItem);
		if (petInherentSkills.Count == 0)
		{
			m_listSkill.Count = 0;
			return;
		}
		for (int num = 0; num < petInherentSkills.Count; num++)
		{
			ApplyPreLevelDisplay(petInherentSkills.get_Item(num));
			m_skillData.Add(petInherentSkills.get_Item(num));
		}
		m_listSkill.Count = m_skillData.Count;
	}

	private void OnSkillItemAdd(GameObject go, int index, bool isAnim, CellPetSkillUp cell)
	{
		if (cell != null && index >= 0 && index < m_skillData.Count)
		{
			cell.Refresh(m_skillData.get_Item(index));
		}
	}

	private static int GetPetStage(ulong petGuid)
	{
		LuaTable l_PetStore = LuaShitManager.L_PetStore;
		return ((l_PetStore != null) ? l_PetStore.DoFunc<ulong, LuaTable>("getPetItem", petGuid) : null)?.Get<int>("stage") ?? 1;
	}

	private static List<CellPetSkillUpParams> GetPetInherentSkills(PetData pet)
	{
		List<CellPetSkillUpParams> list = new List<CellPetSkillUpParams>();
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId);
		if (data.id == 0)
		{
			return list;
		}
		Dictionary<int, int> fixedSkillList = data.GetFixedSkillList();
		List<PetSkillInfo> list2 = new List<PetSkillInfo>();
		List<PetSkillInfo> list3 = new List<PetSkillInfo>();
		List<PetSkillInfo> list4 = new List<PetSkillInfo>();
		foreach (PetSkillInfo skill in pet.skills)
		{
			int skillSlot = (int)skill.skillSlot;
			if (skillSlot == PetSpecialSkill)
			{
				list2.Add(skill);
			}
			else if (skillSlot >= PetNormalSkill.get_Item(0) && skillSlot <= PetNormalSkill.get_Item(1) && !fixedSkillList.ContainsKey(skillSlot))
			{
				list3.Add(skill);
			}
			else if (skillSlot == PetBreakSkill)
			{
				list4.Add(skill);
			}
		}
		List<PetSkillInfo> list5 = new List<PetSkillInfo>();
		list5.AddRange(list2);
		list5.AddRange(list3);
		list5.AddRange(list4);
		foreach (PetSkillInfo item in list5)
		{
			TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel((int)item.skillId, (int)item.skillLv);
			if (!string.IsNullOrEmpty(skillLevel.id))
			{
				TDSkill data2 = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillLevel.skillId);
				if (data2.id != 0)
				{
					list.Add(new CellPetSkillUpParams
					{
						index = (int)item.skillSlot,
						skillLv = $"Lv.{item.skillLv}",
						skillName = (data2.name.value ?? string.Empty),
						itemIcon = data2.icon[0],
						skillElement = data2.GetSkillElement()
					});
				}
			}
		}
		return list;
	}

	private static void ApplyPreLevelDisplay(CellPetSkillUpParams skill)
	{
		int num = ParseSkillLevel(skill.skillLv);
		skill.skillLv = (num - 1).ToString();
		skill.skillNextLv = num.ToString();
	}

	private static int ParseSkillLevel(string skillLv)
	{
		if (string.IsNullOrEmpty(skillLv))
		{
			return 0;
		}
		Match match = SkillLvRegex.Match(skillLv);
		if (!match.Success || !int.TryParse(match.Value, out var result))
		{
			return 0;
		}
		return result;
	}
}
