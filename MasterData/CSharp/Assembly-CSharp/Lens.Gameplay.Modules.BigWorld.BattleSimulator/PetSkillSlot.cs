using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class PetSkillSlot : MonoBehaviour
{
	public EPetSkillSlotType petSkillSlotType;

	public LTextMeshProUGUI skillTypeText;

	public LList skillList;

	public GameObject open;

	public GameObject close;

	public LButton onClick;

	private List<SkillInfo> m_skill;

	private int m_slot;

	private void OnEnable()
	{
		switch (petSkillSlotType)
		{
		case EPetSkillSlotType.signatureSkillList:
			skillTypeText.text = TDWordsTable.GetValue("residual_code_petskillslot_01");
			break;
		case EPetSkillSlotType.blinkSkillList:
			skillTypeText.text = "专属闪现技能";
			break;
		case EPetSkillSlotType.skillList:
			skillTypeText.text = TDWordsTable.GetValue("residual_code_petskillslot_02");
			break;
		case EPetSkillSlotType.fPropertyskillList:
			skillTypeText.text = TDWordsTable.GetValue("residual_code_petskillslot_03");
			break;
		case EPetSkillSlotType.rPropertyskillList:
			skillTypeText.text = TDWordsTable.GetValue("residual_code_petskillslot_04");
			break;
		case EPetSkillSlotType.breakSkillList:
			skillTypeText.text = TDWordsTable.GetValue("residual_code_petskillslot_05");
			break;
		case EPetSkillSlotType.fixedSkillList:
			skillTypeText.text = TDWordsTable.GetValue("residual_code_petskillslot_06");
			break;
		case EPetSkillSlotType.mountPropertySkillList:
			skillTypeText.text = TDWordsTable.GetValue("residual_code_petskillslot_03");
			break;
		}
		List<SkillInfo> skill = m_skill;
		if (skill != null && skill.Count > 0)
		{
			skillList.totalCount = m_skill.Count;
			LList lList = skillList;
			lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddSkillItem));
			skillList.ReloadData(isReload: true);
		}
		onClick.onClick.AddListener(OnClickDown);
		GameObject gameObject = skillList.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = gameObject;
		open.SetActive(gameObject2.activeSelf);
		close.SetActive(!gameObject2.activeSelf);
	}

	private void OnClickDown()
	{
		GameObject gameObject;
		(gameObject = skillList.gameObject).SetActive(!skillList.gameObject.activeSelf);
		open.SetActive(gameObject.activeSelf);
		close.SetActive(!gameObject.activeSelf);
	}

	private void OnDisable()
	{
		skillList.totalCount = 0;
		LList lList = skillList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddSkillItem));
		skillList.ReloadData(isReload: true);
		onClick.onClick.RemoveListener(OnClickDown);
	}

	public void SetData(List<SkillInfo> _skill, int slot)
	{
		m_skill = _skill;
		m_slot = slot;
	}

	public void RefreshSkill(List<SkillInfo> _skill, int slot)
	{
		List<SkillInfo> skill = m_skill;
		if (skill != null && skill.Count > 0)
		{
			skillList.totalCount = m_skill.Count;
			skillList.ReloadData(isReload: true);
		}
	}

	private void OnAddSkillItem(GameObject arg1, int arg2, bool arg3)
	{
		arg1.GetComponentInChildren<CellSkillItem>().SetSkill(m_skill.get_Item(arg2), m_slot, petSkillSlotType);
	}
}
