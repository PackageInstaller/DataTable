using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadLevelInfoUIController : UIControllerBase
{
	public Action<MoziRoadStoryLevelItemData> EventOnAttackBtnClick;

	private MoziRoadStoryLevelItemData m_moziBattleInfo;

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./Detail/StageInfoGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_attackBtn;

	[AutoBind("./Detail/StageInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNameText;

	[AutoBind("./Detail/StageInfoGroup/StoryGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/StageInfoGroup/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./Detail/StageInfoGroup/GradeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_passImage;

	[AutoBind("./Detail/StageInfoGroup/GradeImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_perfectImage;

	[AutoBind("./Detail/StageInfoGroup/AttackButton/EnergyImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyGroup;

	[AutoBind("./Detail/StageInfoGroup/EnergyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValueText;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/ConditionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_conditionGroup;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/ConditionGroup/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_conditionText;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardGroup;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy5;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/DeviceDummy", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_deviceBtn;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/DeviceDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_deviceImage;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/Got", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deviceGotObj;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/BGImages/TitleText", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_deviceBg1;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/BGImages/Image1", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_deviceBg2;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/BGImages/PatternImage11", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_deviceBg3;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/BGImages/PatternImage10", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_deviceBg4;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/BGImages/PatternImage9", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_deviceBg5;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/BGImages/PatternImage8", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_deviceBg6;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_attackBtn", OnAttackBtnClick);
		SetButtonClickListener("m_deviceBtn", OnDeviceBtnClick);
		m_itemCtrlList.Clear();
		InitItemCtrl(m_itemDummy1);
		InitItemCtrl(m_itemDummy2);
		InitItemCtrl(m_itemDummy3);
		InitItemCtrl(m_itemDummy4);
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Refresh(MoziRoadStoryLevelItemData p1)
	{
		m_moziBattleInfo = p1;
		RefreshInfo();
		RefreshDropItem();
		RefreshDevice();
	}

	private void OnAttackBtnClick(UIControllerBase p1)
	{
		if (EventOnAttackBtnClick != null)
		{
			EventOnAttackBtnClick(m_moziBattleInfo);
		}
	}

	private void OnDeviceBtnClick(UIControllerBase p1)
	{
		MoziBossUnitUnlockInfo unitInfo = GetUnitInfo();
		if (unitInfo != null)
		{
			MoziRoadUnitDescUITask.StartTask(unitInfo.UnitType, unitInfo.Param1);
		}
	}

	private void InitItemCtrl(GameObject p1)
	{
		m_itemCtrlList.Add(UIUtility.AttachCommonItemIconCtrl(p1.transform, p2: true, p3: false));
	}

	private void RefreshInfo()
	{
		if (m_moziBattleInfo != null && m_moziBattleInfo.levelConfig != null)
		{
			ConfigDataMoziBattleSectionInfo levelConfig = m_moziBattleInfo.levelConfig;
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(levelConfig.BattleSceneId);
			m_descText.text = ConfigDataUtils._0024Shb(levelConfig.SectionDescStrKey);
			m_passImage.gameObject.SetActive(m_moziBattleInfo.isCompleted);
			m_perfectImage.gameObject.SetActive(value: false);
			if (configDataBattleSceneInfo != null)
			{
				m_levelNameText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.SceneNameStrKey);
				m_mapImage.sprite = AssetUtility.GetSprite(configDataBattleSceneInfo.MinMap);
				m_conditionText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.AttackWinDescStrKey);
			}
			else
			{
				m_levelNameText.text = ConfigDataUtils._0024Shb(levelConfig.NameStrKey);
				m_mapImage.sprite = null;
				m_conditionText.text = string.Empty;
			}
			if (m_moziBattleInfo.isCompleted)
			{
				m_energyGroup.SetActive(value: false);
				m_energyValueText.SetActiveSafely(p2: false);
			}
			else
			{
				m_energyGroup.SetActive(value: true);
				m_energyValueText.SetActiveSafely(p2: true);
				m_energyValueText.text = levelConfig.FirstEnergySuccess.ToString();
			}
		}
	}

	private void RefreshDropItem()
	{
		if (m_moziBattleInfo == null || m_moziBattleInfo.levelConfig == null)
		{
			return;
		}
		if (m_moziBattleInfo.isCompleted)
		{
			for (int i = 0; i < m_itemCtrlList.Count; i++)
			{
				m_itemCtrlList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
		else
		{
			UIUtility.RefreshItemCtrlListByDropGroup(m_itemCtrlList, m_moziBattleInfo.levelConfig.FirstRewardDropId, p3: true);
		}
	}

	private void RefreshDevice()
	{
		if (m_moziBattleInfo == null || m_moziBattleInfo.levelConfig == null)
		{
			return;
		}
		string text = string.Empty;
		MoziBossUnitUnlockInfo unitInfo = GetUnitInfo();
		if (unitInfo != null)
		{
			if (unitInfo.UnitType == MoziBossUnitType.MoziBossUnitType_Core)
			{
				ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataHelper.ConfigDataLoader.GetConfigDataMoziCoreUnit(unitInfo.Param1);
				if (configDataMoziCoreUnit != null)
				{
					text = configDataMoziCoreUnit.Icon;
				}
			}
			else if (unitInfo.UnitType == MoziBossUnitType.MoziBossUnitType_Skill)
			{
				ConfigDataMoziSkillUnit configDataMoziSkillUnit = ConfigDataHelper.ConfigDataLoader.GetConfigDataMoziSkillUnit(unitInfo.Param1);
				if (configDataMoziSkillUnit != null)
				{
					text = configDataMoziSkillUnit.Icon;
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			m_deviceImage.SetActiveSafely(p2: false);
			m_deviceGotObj.SetActiveSafely(p2: false);
			SetDeviceBgActive(p1: false);
		}
		else
		{
			m_deviceImage.SetActiveSafely(p2: true);
			m_deviceImage.sprite = AssetUtility.GetSprite(text);
			m_deviceGotObj.SetActiveSafely(m_moziBattleInfo.isCompleted);
			SetDeviceBgActive(p1: true);
		}
	}

	private void SetDeviceBgActive(bool p1)
	{
		m_deviceBg1.SetActiveSafely(p1);
		m_deviceBg2.SetActiveSafely(p1);
		m_deviceBg3.SetActiveSafely(p1);
		m_deviceBg4.SetActiveSafely(p1);
		m_deviceBg5.SetActiveSafely(p1);
		m_deviceBg6.SetActiveSafely(p1);
	}

	private MoziBossUnitUnlockInfo GetUnitInfo()
	{
		if (m_moziBattleInfo == null || m_moziBattleInfo.levelConfig == null)
		{
			return null;
		}
		ConfigDataMoziBattleSectionInfo levelConfig = m_moziBattleInfo.levelConfig;
		for (int i = 0; i < levelConfig.UnlockUnits.Count; i++)
		{
			MoziBossUnitUnlockInfo moziBossUnitUnlockInfo = levelConfig.UnlockUnits.get_Item(i);
			if (moziBossUnitUnlockInfo.UnitType == MoziBossUnitType.MoziBossUnitType_Core || moziBossUnitUnlockInfo.UnitType == MoziBossUnitType.MoziBossUnitType_Skill)
			{
				return moziBossUnitUnlockInfo;
			}
		}
		return null;
	}
}
