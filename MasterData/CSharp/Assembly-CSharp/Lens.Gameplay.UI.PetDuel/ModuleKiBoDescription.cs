using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuel;

public class ModuleKiBoDescription : UIModule
{
	private const string CONTENT_ACTIVE = "contentActive";

	private const string MODULE_KI_BO_SKILL_DESC = "module_kiBoSkillDesc";

	private GameObjectBinderWrapBool m_contentActive;

	private UIBindingBinderWrap<ModuleKiBoSkillDesc> m_moduleKiBoSkillDesc;

	private const string CONTENT = "content";

	private RectTransform m_content;

	public override void BindComponent()
	{
		base.BindComponent();
		m_content = bind.GetComponent<RectTransform>("content");
		m_contentActive = new GameObjectBinderWrapBool("contentActive", bind);
		m_moduleKiBoSkillDesc = new UIBindingBinderWrap<ModuleKiBoSkillDesc>("module_kiBoSkillDesc", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleKiBoSkillDesc.Dispose();
	}

	public override void Created()
	{
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.SummonStatusChange, OnSummonStatusChange);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.ShowKiboDescription, OnCardListSelect);
		m_contentActive.Value = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.SummonStatusChange, OnSummonStatusChange);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.ShowKiboDescription, OnCardListSelect);
	}

	private void OnSummonStatusChange(EKiboDuelEvent e, VarList v)
	{
		m_contentActive.Value = AzurWorld.KiboDuelSystemMgr.IsInSummon();
	}

	private void OnCardListSelect(EKiboArenaSystemEvent e, VarList v)
	{
		if (gameObject == null)
		{
			return;
		}
		int num = v.GetInt(0);
		if (num == -1)
		{
			m_contentActive.Value = false;
			return;
		}
		Vector3 v2 = v.GetV3(1);
		KiboDuelFormationPetInfo kiboDuelFormationPetInfo = v.GetObject(2) as KiboDuelFormationPetInfo;
		m_contentActive.Value = num != -1 && kiboDuelFormationPetInfo != null;
		if (kiboDuelFormationPetInfo != null)
		{
			InitModule(kiboDuelFormationPetInfo);
		}
		if (m_contentActive.Value)
		{
			m_content.position = v2;
			m_content.anchoredPosition = new Vector2(m_content.anchoredPosition.x, 0f);
		}
	}

	public void InitModule(KiboDuelFormationPetInfo petInfo)
	{
		PetData pet = StoreManager.GetStore<KiBoDuelStore>().GetPet(petInfo.guid);
		int configId = pet.configId;
		int lv = pet.lv;
		List<PetSkillInfo> skillInfo = GetSkillInfo(configId, pet, lv);
		List<PetSkillInfo> list = new List<PetSkillInfo>();
		list.AddRange(skillInfo);
		m_moduleKiBoSkillDesc.Value.InitModule(list);
	}

	private List<PetSkillInfo> getTrialTalentInfo(int petConfigId, int petLevel)
	{
		List<PetSkillInfo> list = new List<PetSkillInfo>();
		foreach (KeyValuePair<int, int> kiboBPropertyskill in TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId).kiboBPropertyskillList)
		{
			int value = kiboBPropertyskill.Value;
			PetSkillInfo item = new PetSkillInfo
			{
				skillId = value,
				skillLevel = 1,
				isFeature = true
			};
			list.Add(item);
		}
		foreach (KeyValuePair<int, int> bPropertyskill in TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId).bPropertyskillList)
		{
			int value2 = bPropertyskill.Value;
			PetSkillInfo item2 = new PetSkillInfo
			{
				skillId = value2,
				skillLevel = 1,
				isFeature = true
			};
			list.Add(item2);
		}
		return list;
	}

	private List<PetSkillInfo> GetTrialSkillInfo(int petConfigId, int petLevel)
	{
		List<List<int>> kiboSkillList = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId).kiboSkillList;
		List<PetSkillInfo> list = new List<PetSkillInfo>();
		foreach (List<int> item2 in kiboSkillList)
		{
			if (item2.Count >= 2)
			{
				int skillType = item2.get_Item(0);
				int skillId = item2.get_Item(1);
				int skillLevelByLevel = GetSkillLevelByLevel(petConfigId, petLevel);
				PetSkillInfo item = new PetSkillInfo
				{
					skillType = skillType,
					skillId = skillId,
					skillLevel = skillLevelByLevel
				};
				list.Add(item);
			}
		}
		return list;
	}

	private List<PetSkillInfo> GetTalentInfo(int petConfigId)
	{
		List<PetSkillInfo> list = new List<PetSkillInfo>();
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId);
		foreach (KeyValuePair<int, int> fPropertyskill in data.fPropertyskillList)
		{
			int value = fPropertyskill.Value;
			PetSkillInfo item = new PetSkillInfo
			{
				skillId = value,
				skillLevel = 1,
				isFeature = true
			};
			list.Add(item);
		}
		foreach (List<int> rPropertyskill in data.rPropertyskillList)
		{
			if (rPropertyskill.Count >= 2)
			{
				int skillId = rPropertyskill.get_Item(1);
				PetSkillInfo item2 = new PetSkillInfo
				{
					skillId = skillId,
					skillLevel = 1,
					isFeature = true
				};
				list.Add(item2);
			}
		}
		return list;
	}

	private List<PetSkillInfo> GetSkillInfo(int petConfigId, PetData pet, int petLevel)
	{
		List<PetSkillInfo> list = new List<PetSkillInfo>();
		foreach (List<int> kiboSkill in TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId).kiboSkillList)
		{
			if (kiboSkill.get_Item(0) == 206)
			{
				int skillId = kiboSkill.get_Item(1);
				int num = 1;
				num = ((pet == null) ? GetSkillLevelByLevel(petConfigId, petLevel) : GetSKillLevelByPetIetm(pet, skillId));
				if (num != 0)
				{
					PetSkillInfo item = new PetSkillInfo
					{
						skillId = skillId,
						skillLevel = num,
						isSkill = true
					};
					list.Add(item);
				}
			}
		}
		return list;
	}

	private int GetSKillLevelByPetIetm(PetData pet, int skillId)
	{
		foreach (KeyValuePair<int, int> item in pet.skillDic)
		{
			if (item.Key == skillId)
			{
				return item.Value;
			}
		}
		return 0;
	}

	private int GetSkillLevelByLevel(int petConfigId, int level)
	{
		Dictionary<int, TDPetSkill> petLevels = TDPetSkillTable.GetPetLevels(petConfigId);
		int num = 1;
		foreach (KeyValuePair<int, TDPetSkill> item in petLevels)
		{
			TDPetSkill value = item.Value;
			if (level > value.petLevel && num < value.skillLevel)
			{
				num = value.skillLevel;
			}
		}
		return num;
	}
}
