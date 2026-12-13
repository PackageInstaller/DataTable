using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class InnerAwakenUnitMaterialUIController : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public GameObject m_itemCost;

	public GameObject m_lockGroup;

	public GameObject m_lockGroupTxt;

	public GameObject m_redMark;

	public ButtonEx m_confirmButton;

	private int m_skillOrgId;

	private int m_skillId;

	private bool m_isSkill;

	public event Action<CharacterInnerMatUIController> EventOnNeedMaterialClick;

	public event Action EventOnConfirmBtnClick;

	public event Action<int, int> EventOnConfirmSkillBtnClick;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_itemCost = transform.Find("ItemCost").gameObject;
		m_lockGroup = transform.Find("LvGroup").gameObject;
		m_lockGroupTxt = transform.Find("LvGroupText").gameObject;
		m_confirmButton = transform.Find("ButtonGroup/ConfirmButton").GetComponent<ButtonEx>();
		m_redMark = transform.Find("ButtonGroup/ConfirmButton/RedMark").gameObject;
		ButtonEx component = transform.Find("ContinueButton").GetComponent<ButtonEx>();
		m_confirmButton.onClick.AddListener(OnConfirmBtnClick);
		component.onClick.AddListener(OnConfirmBtnClick);
		for (int i = 0; i < m_lockGroup.transform.childCount; i++)
		{
			m_lockGroup.transform.GetChild(i).gameObject.AddComponent<InnerAwakenUnitMaterialLockCondUIController>();
		}
		for (int j = 0; j < m_lockGroupTxt.transform.childCount; j++)
		{
			m_lockGroupTxt.transform.GetChild(j).gameObject.AddComponent<InnerAwakenUnitMaterialLockCondTextUIController>();
		}
	}

	public void UpdateViewForAwaken(int _1)
	{
		m_isSkill = false;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1);
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataInnerForceCharacterInfo == null || staticActor == null)
		{
			m_stateCtrl.SetToUIStateExtra("Done");
			return;
		}
		ConfigDataInnerPowerUnitInfo mainLastUnit = CharacterInnerUIUtil.GetMainLastUnit(_1);
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(_1, mainLastUnit);
		int curInnerLevel = CharacterInnerUIUtil.GetCurInnerLevel(_1, innerPowerBranch);
		bool num = curInnerLevel >= CharacterInnerUIUtil.GetInnerLevel(_1, mainLastUnit) && staticActor._0024fbC() >= configDataInnerForceCharacterInfo.NeedCharLevel;
		int _2 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024PHD(_1, out _2);
		if (!num)
		{
			m_stateCtrl.SetToUIStateExtra("Locked");
			m_lockGroupTxt.SetActiveSafely(_1: true);
			m_lockGroup.SetActiveSafely(_1: false);
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_lockGroupTxt, 2);
			m_lockGroupTxt.transform.GetChild(0).gameObject.GetComponent<InnerAwakenUnitMaterialLockCondTextUIController>().UpdateViewForHeroLv(configDataInnerForceCharacterInfo.NeedCharLevel, staticActor._0024fbC());
			m_lockGroupTxt.transform.GetChild(1).gameObject.GetComponent<InnerAwakenUnitMaterialLockCondTextUIController>().UpdateViewForInner(CharacterInnerUIUtil.GetInnerPowerType(_1, innerPowerBranch), CharacterInnerUIUtil.GetInnerLevel(_1, mainLastUnit), curInnerLevel);
			return;
		}
		switch (_2)
		{
		case 11100:
			m_stateCtrl.SetToUIStateExtra("ContinueProcess");
			return;
		case 11102:
			m_stateCtrl.SetToUIStateExtra("Done");
			return;
		}
		m_stateCtrl.SetToUIStateExtra("Normal");
		ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = staticActor._0024fHd();
		UpdateMaterials(_1, (configDataInnerForceRefinedTemplateStageInfo != null) ? configDataInnerForceRefinedTemplateStageInfo.Materials : EnumerableEmptyRefs.EmptyItemInfos);
		m_redMark.SetActiveSafely(flag);
		m_confirmButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Normal" : "Grey");
	}

	public void UpdateViewForAwakenSkill(int _1, int _1, int _1)
	{
		m_isSkill = true;
		m_skillId = _1;
		m_skillOrgId = _1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(_1, _1);
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataInnerForceArcaneSkillInfo == null || staticActor == null)
		{
			m_stateCtrl.SetToUIStateExtra("Done");
			return;
		}
		int _2 = 0;
		bool flag = CharacterInnerUIUtil.HaveLearnedInnerSkill(_1, _1);
		bool flag2 = CharacterInnerUIUtil.HaveLearnedArcaneSkillId(_1, configDataInnerForceArcaneSkillInfo.Skill1);
		bool flag3 = CharacterInnerUIUtil.HaveLearnedArcaneSkillId(_1, configDataInnerForceArcaneSkillInfo.Skill2);
		bool flag4 = projectUPlayerContext.GamePlayer._0024sHD(_1, _1, out _2);
		if (_1 == _1)
		{
			if (flag)
			{
				m_stateCtrl.SetToUIStateExtra("Done");
				return;
			}
			m_stateCtrl.SetToUIStateExtra("Locked");
			InnerPowerSkillInfo innerSkill = CharacterInnerUIUtil.GetInnerSkill(_1, _1);
			if (innerSkill != null)
			{
				m_lockGroup.SetActiveSafely(_1: false);
				m_lockGroupTxt.SetActiveSafely(_1: true);
				int num = 0;
				if (innerSkill.Main > 0)
				{
					InnerPowerBranch innerPowerBranch = InnerPowerBranch.InnerPowerBranch_Main;
					int curInnerLevel = CharacterInnerUIUtil.GetCurInnerLevel(_1, innerPowerBranch);
					m_lockGroupTxt.transform.GetChild(num).gameObject.GetComponent<InnerAwakenUnitMaterialLockCondTextUIController>().UpdateViewForInner(CharacterInnerUIUtil.GetInnerPowerType(_1, innerPowerBranch), CharacterInnerUIUtil.GetInnerLevel(_1, innerPowerBranch, innerSkill.Main), curInnerLevel);
					num++;
				}
				if (innerSkill.S1 > 0)
				{
					InnerPowerBranch innerPowerBranch2 = InnerPowerBranch.InnerPowerBranch_Support1;
					int curInnerLevel2 = CharacterInnerUIUtil.GetCurInnerLevel(_1, innerPowerBranch2);
					m_lockGroupTxt.transform.GetChild(num).gameObject.GetComponent<InnerAwakenUnitMaterialLockCondTextUIController>().UpdateViewForInner(CharacterInnerUIUtil.GetInnerPowerType(_1, innerPowerBranch2), CharacterInnerUIUtil.GetInnerLevel(_1, innerPowerBranch2, innerSkill.S1), curInnerLevel2);
					num++;
				}
				if (innerSkill.S2 > 0)
				{
					InnerPowerBranch innerPowerBranch3 = InnerPowerBranch.InnerPowerBranch_Support2;
					int curInnerLevel3 = CharacterInnerUIUtil.GetCurInnerLevel(_1, innerPowerBranch3);
					m_lockGroupTxt.transform.GetChild(num).gameObject.GetComponent<InnerAwakenUnitMaterialLockCondTextUIController>().UpdateViewForInner(CharacterInnerUIUtil.GetInnerPowerType(_1, innerPowerBranch3), CharacterInnerUIUtil.GetInnerLevel(_1, innerPowerBranch3, innerSkill.S2), curInnerLevel3);
					num++;
				}
				GameObjectUtility.SetGameObjectChildrenActiveCount(m_lockGroupTxt, num);
			}
		}
		else if (_1 == configDataInnerForceArcaneSkillInfo.Skill1)
		{
			bool flag5 = staticActor._0024gHd(_1, out _2);
			if (flag2)
			{
				m_stateCtrl.SetToUIStateExtra("Done");
			}
			else if (!flag5 || !flag)
			{
				m_stateCtrl.SetToUIStateExtra("Locked");
				m_lockGroup.SetActiveSafely(_1: true);
				m_lockGroupTxt.SetActiveSafely(_1: false);
				int num2 = UpdateConditions(_1, _1, _1);
				if (num2 < m_lockGroup.transform.childCount)
				{
					m_lockGroup.transform.GetChild(num2).gameObject.GetComponent<InnerAwakenUnitMaterialLockCondUIController>().UpdateViewFroSkill(0, flag);
				}
				GameObjectUtility.SetGameObjectChildrenActiveCount(m_lockGroup.gameObject, num2 + 1);
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra("Normal");
				UpdateMaterials(_1, configDataInnerForceArcaneSkillInfo.SkillMaterials1);
				m_redMark.SetActiveSafely(flag4);
				m_confirmButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag4 ? "Normal" : "Grey");
			}
		}
		else if (_1 == configDataInnerForceArcaneSkillInfo.Skill2)
		{
			bool flag6 = staticActor._0024gHd(_1, out _2);
			if (flag3)
			{
				m_stateCtrl.SetToUIStateExtra("Done");
			}
			else if (!flag6 || !flag2)
			{
				m_stateCtrl.SetToUIStateExtra("Locked");
				m_lockGroup.SetActiveSafely(_1: true);
				m_lockGroupTxt.SetActiveSafely(_1: false);
				int num3 = UpdateConditions(_1, _1, _1);
				if (num3 < m_lockGroup.transform.childCount)
				{
					m_lockGroup.transform.GetChild(num3).gameObject.GetComponent<InnerAwakenUnitMaterialLockCondUIController>().UpdateViewFroSkill(1, flag2);
				}
				GameObjectUtility.SetGameObjectChildrenActiveCount(m_lockGroup.gameObject, num3 + 1);
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra("Normal");
				m_redMark.SetActiveSafely(flag4);
				UpdateMaterials(_1, configDataInnerForceArcaneSkillInfo.SkillMaterials2);
				m_confirmButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag4 ? "Normal" : "Grey");
			}
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Locked");
		}
	}

	private int UpdateConditions(int _1, int _1, int _1)
	{
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(_1, _1);
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		CharacterInnerForceInfo characterInnerForceInfo = staticActor?._0024yhd();
		if (staticActor == null || characterInnerForceInfo == null || configDataInnerForceArcaneSkillInfo == null)
		{
			return 0;
		}
		RepeatedField<CommonPropertyInfo> repeatedField = ((_1 == configDataInnerForceArcaneSkillInfo.Skill2) ? configDataInnerForceArcaneSkillInfo.NeedProperties2 : configDataInnerForceArcaneSkillInfo.NeedProperties1);
		int num = ((_1 == configDataInnerForceArcaneSkillInfo.Skill1) ? configDataInnerForceArcaneSkillInfo.NeedInnerForcePoint1 : 0);
		int num2 = repeatedField?.Count ?? 0;
		int num3 = 0;
		for (num3 = 0; num3 < num2 && num3 < m_lockGroup.transform.childCount; num3++)
		{
			CommonPropertyInfo commonPropertyInfo = repeatedField.get_Item(num3);
			InnerAwakenUnitMaterialLockCondUIController component = m_lockGroup.transform.GetChild(num3).gameObject.GetComponent<InnerAwakenUnitMaterialLockCondUIController>();
			int num4 = (characterInnerForceInfo.TotalProperties.ContainsKey(commonPropertyInfo.Id) ? characterInnerForceInfo.TotalProperties.get_Item(commonPropertyInfo.Id) : 0);
			component.UpdateView(commonPropertyInfo.Id, commonPropertyInfo.Value, num4);
		}
		if (num3 < m_lockGroup.transform.childCount && num > 0)
		{
			m_lockGroup.transform.GetChild(num3).gameObject.GetComponent<InnerAwakenUnitMaterialLockCondUIController>().UpdateViewForForcePoint(num, characterInnerForceInfo.Point);
			num3++;
		}
		return num3;
	}

	private void UpdateMaterials(int _1, List<ItemInfo> _1)
	{
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemCost, _1.Count);
		int childCount = m_itemCost.transform.childCount;
		for (int i = 0; i < childCount && i < _1.Count; i++)
		{
			m_itemCost.transform.GetChild(i).gameObject.GetOrAddComponent<CharacterInnerMatUIController>().ShowView(_1, _1.get_Item(i), OnNeedMaterialClick);
		}
	}

	private void OnNeedMaterialClick(CharacterInnerMatUIController _1)
	{
		if (EventOnNeedMaterialClick != null)
		{
			EventOnNeedMaterialClick(_1);
		}
	}

	private void OnConfirmBtnClick()
	{
		if (!m_isSkill && EventOnConfirmBtnClick != null)
		{
			EventOnConfirmBtnClick();
		}
		else if (m_isSkill && EventOnConfirmSkillBtnClick != null)
		{
			EventOnConfirmSkillBtnClick(m_skillOrgId, m_skillId);
		}
	}
}
