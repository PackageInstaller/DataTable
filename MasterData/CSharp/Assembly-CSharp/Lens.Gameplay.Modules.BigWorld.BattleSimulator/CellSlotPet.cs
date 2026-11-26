using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellSlotPet : CellSlot
{
	public TMP_InputField searchField;

	public TMP_InputField skillSearchField;

	public PetSkillList petSkillList;

	public LButton selectSKillBtn;

	private List<CellItemInfo> m_petList;

	public CellSlotPetTemplate slotTemplate;

	protected override void OnEnable()
	{
		base.OnEnable();
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_petList = battleTeam.GetPetList(searchField.text);
		slotSelectList.totalCount = m_petList.Count;
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddPetItem));
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.AddListener(OnChange);
		skillSearchField.onValueChanged.AddListener(OnSkillChange);
		selectSKillBtn.onClick.AddListener(OnClickDownSkill);
		petSkillList.transform.parent.gameObject.SetActive(value: false);
	}

	private void OnSkillChange(string arg0)
	{
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		List<int> skills = battleTeam.GetPetSkillList(m_slotData.slotIndex);
		List<int> petSmallSkillList = battleTeam.GetPetSmallSkillList(m_slotData.slotIndex);
		petSkillList.RefreshSkill(m_slotData.id, new PetSkillList.PetSkill
		{
			skills = skills,
			smallSKill = petSmallSkillList
		}, skillSearchField.text);
	}

	private void OnClickDownSkill()
	{
		Transform parent = petSkillList.transform.parent;
		parent.gameObject.SetActive(!parent.gameObject.activeSelf);
	}

	private void OnChange(string arg0)
	{
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_petList = battleTeam.GetPetList(arg0);
		slotSelectList.totalCount = m_petList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	private void OnAddPetItem(GameObject arg1, int arg2, bool arg3)
	{
		CellPetItem componentInChildren = arg1.GetComponentInChildren<CellPetItem>();
		if (!(componentInChildren == null))
		{
			componentInChildren.SetId(m_petList.get_Item(arg2).id, m_itemCallClickBack);
		}
	}

	protected override void OnSetData()
	{
		base.OnSetData();
		if (m_slotData.id > 0)
		{
			txtSelect.text = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_slotData.id).name.value;
		}
		else
		{
			txtSelect.text = TDWordsTable.GetValue("residual_code_cellslotpet_01");
		}
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		List<int> skills = battleTeam.GetPetSkillList(m_slotData.slotIndex);
		List<int> petSmallSkillList = battleTeam.GetPetSmallSkillList(m_slotData.slotIndex);
		petSkillList.SetData(m_slotData.id, m_slotData.slotIndex, new PetSkillList.PetSkill
		{
			skills = skills,
			smallSKill = petSmallSkillList
		}, skillSearchField.text);
		slotTemplate.SetData(m_slotData);
	}

	protected override void OnItemClickCallBack(int templateId)
	{
		base.OnItemClickCallBack(templateId);
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		battleTeam.SetTeamInfo(heroId: battleTeam.GetHeroIdByTeamIndex(m_slotData.slotIndex), index: m_slotData.slotIndex, petId: templateId);
		if (templateId > 0)
		{
			txtSelect.text = TDBaseTable<TDPetTable, TDPet, int>.GetData(templateId).name.value;
		}
		else
		{
			txtSelect.text = TDWordsTable.GetValue("residual_code_cellslotpet_01");
		}
		OnClickDown();
		List<int> skills = battleTeam.GetPetSkillList(m_slotData.slotIndex);
		List<int> petSmallSkillList = battleTeam.GetPetSmallSkillList(m_slotData.slotIndex);
		petSkillList.SetData(m_slotData.id, m_slotData.slotIndex, new PetSkillList.PetSkill
		{
			skills = skills,
			smallSKill = petSmallSkillList
		}, skillSearchField.text);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddPetItem));
		slotSelectList.totalCount = 0;
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.RemoveListener(OnChange);
		skillSearchField.onValueChanged.RemoveListener(OnSkillChange);
		selectSKillBtn.onClick.RemoveListener(OnClickDownSkill);
	}
}
