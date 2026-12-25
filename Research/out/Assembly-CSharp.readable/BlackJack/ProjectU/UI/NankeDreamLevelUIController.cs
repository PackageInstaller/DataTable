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

public class NankeDreamLevelUIController : UIControllerBase
{
	private List<GameObject> m_itemDummyList = new List<GameObject>();

	private List<CommonItemIconUIController> m_dropItemCtrlList = new List<CommonItemIconUIController>();

	private ConfigDataRiftReviewSectionInfo m_sectionInfo;

	public ConfigDataRiftReviewLevelInfo m_levelInfo;

	private RiftChapterDifficult m_difficulty;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/StageInfoGroup/StageLevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelStageText;

	[AutoBind("./Detail/StageInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNameText;

	[AutoBind("./Detail/StageInfoGroup/DifficultValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultValueText;

	[AutoBind("./Detail/StageInfoGroup/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./Detail/StageInfoGroup/StoryGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelDescText;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/ConditionGroup/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winConditionText;

	[AutoBind("./Detail/StageInfoGroup/EnergyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValueText;

	[AutoBind("./Detail/StageInfoGroup/ChestGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasureBox;

	[AutoBind("./Detail/StageInfoGroup/ChestGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_treasureBoxIconImage;

	[AutoBind("./Detail/StageInfoGroup/ChestGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_treasureBoxValueText;

	[AutoBind("./Detail/StageInfoGroup/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achievementButton;

	[AutoBind("./Detail/StageInfoGroup/AchGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_achievementIconImage;

	[AutoBind("./Detail/StageInfoGroup/AchGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achieveValueTxt;

	[AutoBind("./Detail/StageInfoGroup/GradeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_passImage;

	[AutoBind("./Detail/StageInfoGroup/GradeImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_perfectImage;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleStartButton;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	public event Action<ConfigDataRiftReviewSectionInfo> EventOnBattleStartButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Initialize();
	}

	public void UpdateView(ConfigDataRiftReviewSectionInfo p1, RiftChapterDifficult p2)
	{
		m_sectionInfo = p1;
		m_difficulty = p2;
		m_levelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(m_sectionInfo.RiftLevelId);
		m_mainUIStateController.SetToUIStateExtra("Show");
		UpdateLevelInfo();
		UpdateDropItemInfo();
	}

	private void Initialize()
	{
		InitDropRewardItem();
		RegisterEvent();
	}

	private void InitDropRewardItem()
	{
		GameObject[] collection = new GameObject[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
		m_itemDummyList.AddRange(collection);
		foreach (GameObject itemDummy in m_itemDummyList)
		{
			itemDummy.SetActiveSafely(p2: false);
			CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(itemDummy.transform, p2: true, p3: false);
			m_dropItemCtrlList.Add(item);
		}
	}

	private void RegisterEvent()
	{
		SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		SetButtonClickListener("m_battleStartButton", OnBattleStartButtonClick);
		SetButtonClickListener("m_achievementButton", OnAchievementButtonClick);
	}

	private void UpdateLevelInfo()
	{
		m_levelStageText.SetActiveSafely(p2: false);
		m_levelNameText.text = ConfigDataUtils._0024Shb(m_sectionInfo.NameStrKey);
		string text = ConfigDataUtils._0024Shb(m_sectionInfo.DescStrKey);
		if (text.Contains("\\n"))
		{
			text = text.Replace("\\n", "\n");
		}
		m_levelDescText.text = text;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_levelInfo.BattleSceneId);
		m_winConditionText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.AttackWinDescStrKey);
		m_difficultValueText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterLevel) + RiftReviewUtils.GetDifficultConf(m_difficulty).RecommendLevel;
		if (!string.IsNullOrEmpty(configDataBattleSceneInfo.MinMap))
		{
			m_mapImage.sprite = AssetUtility.GetSprite(configDataBattleSceneInfo.MinMap);
		}
		m_perfectImage.SetActiveSafely(p2: false);
		bool flag = GameStaticVar.gamePlayer._0024qde(m_sectionInfo.ID);
		m_passImage.SetActiveSafely(flag);
		m_treasureBox.SetActiveSafely(configDataBattleSceneInfo.BattleTreasureBoxIds.Count > 0);
		m_treasureBoxValueText.text = RiftUtils.GetCompleteBattleShowBoxNum(configDataBattleSceneInfo.BattleTreasureBoxIds) + "/" + configDataBattleSceneInfo.BattleTreasureBoxIds.Count;
		ConfigDataRiftReviewDifficultyInfo difficultyInfo = NankeDreamUtils.GetDifficultyInfo(m_difficulty);
		string treasureBoxIconPath = difficultyInfo.TreasureBoxIconPath;
		if (!string.IsNullOrEmpty(treasureBoxIconPath))
		{
			m_treasureBoxIconImage.sprite = AssetUtility.GetSprite(treasureBoxIconPath);
		}
		int completeBattleShowAchNum = RiftUtils.GetCompleteBattleShowAchNum(configDataBattleSceneInfo.BattleAchievementIds);
		int battleShowAchNum = RiftUtils.GetBattleShowAchNum(configDataBattleSceneInfo.BattleAchievementIds);
		m_achieveValueTxt.text = completeBattleShowAchNum + "/" + battleShowAchNum;
		m_achievementButton.SetActiveSafely(battleShowAchNum > 0);
		string achievementIconPath = difficultyInfo.AchievementIconPath;
		if (!string.IsNullOrEmpty(achievementIconPath))
		{
			m_achievementIconImage.sprite = AssetUtility.GetSprite(achievementIconPath);
		}
		m_energyValueText.text = (flag ? m_levelInfo.EnergySuccess.ToString() : m_levelInfo.FirstEnergySuccess.ToString());
	}

	private void UpdateDropItemInfo()
	{
		foreach (GameObject itemDummy in m_itemDummyList)
		{
			itemDummy.SetActiveSafely(p2: false);
		}
		if (GameStaticVar.gamePlayer._0024qde(m_sectionInfo.ID))
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_levelInfo.FirstRewardDropId, out var p);
		for (int i = 0; i < m_dropItemCtrlList.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_dropItemCtrlList.get_Item(i);
			if (i < p.Count)
			{
				BagItem bagItem = p.get_Item(i);
				commonItemIconUIController.transform.parent.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(bagItem, bagItem.m_count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(p2: false);
			}
		}
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		m_mainUIStateController.SetToUIStateExtra("Close");
	}

	private void OnAchievementButtonClick(UIControllerBase p1)
	{
		int battleSceneId = m_levelInfo.BattleSceneId;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			NankeDreamAchievementUITask.Show(configDataBattleSceneInfo, p2: true, BattleType.BattleType_RiftReview);
		}
	}

	private void OnBattleStartButtonClick(UIControllerBase p1)
	{
		if (EventOnBattleStartButtonClick != null)
		{
			EventOnBattleStartButtonClick(m_sectionInfo);
		}
	}
}
