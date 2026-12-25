using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NankeDreamSectionItemUIController : UIControllerBase
{
	private bool m_isUnLock;

	private RiftChapterDifficult m_difficult;

	private ConfigDataRiftReviewSectionInfo m_sectionInfo;

	public ConfigDataRiftReviewLevelInfo m_levelInfo;

	public float m_checkTimeInterval = 1f;

	public float m_timer;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemButton;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNameText;

	[AutoBind("./TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipsText;

	[AutoBind("./TagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardGroup;

	[AutoBind("./TagGroup/Image1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_treasureChestIconUIStateCtor;

	[AutoBind("./TagGroup/Image2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_achievementIconUIStateCtor;

	[AutoBind("./TagGroup/Image1/Image1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_treasureChestImage;

	[AutoBind("./TagGroup/Image2/Image2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_achievementImage;

	[AutoBind("./ClearText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battlePassText;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMark;

	public event Action<bool, string, ConfigDataRiftReviewSectionInfo> EventOnSectionItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemButton", OnChapterItemClick);
	}

	public void TickSections()
	{
		UpdateSection();
	}

	public void UpdateView(ConfigDataRiftReviewSectionInfo p1, RiftChapterDifficult p2)
	{
		m_sectionInfo = p1;
		m_difficult = p2;
		m_levelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(m_sectionInfo.RiftLevelId);
		m_levelNameText.text = ConfigDataUtils._0024Shb(m_sectionInfo.NameStrKey);
		m_isUnLock = GameStaticVar.gamePlayer._0024Pde(m_sectionInfo.ID, out var _);
		m_redMark.SetActiveSafely(p2: false);
		if (m_isUnLock)
		{
			SetSectionUnlock();
			return;
		}
		m_tipsText.text = GetTipText();
		m_uiStateController.SetToUIStateExtra("Lock", p2: true);
		m_rewardGroup.SetActiveSafely(p2: false);
		m_battlePassText.SetActiveSafely(p2: false);
	}

	private string GetTipText()
	{
		TimeSpan leftOpenTime = NankeDreamUtils.GetLeftOpenTime(m_sectionInfo);
		if (!leftOpenTime.Equals(TimeSpan.Zero))
		{
			string arg = UIUtility.TimeSpanToString(leftOpenTime);
			return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziUnlockTimeInfo), arg);
		}
		return ConfigDataUtils._0024thb(StringTableId.StringTableId_OldRegionTip1);
	}

	private void UpdateRewardGroup()
	{
		m_rewardGroup.SetActiveSafely(p2: true);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_levelInfo.BattleSceneId);
		bool flag = RiftUtils.GetCompleteBattleShowBoxNum(configDataBattleSceneInfo.BattleTreasureBoxIds) > 0;
		string p = ((m_difficult == RiftChapterDifficult.RiftChapterDifficult_Hard) ? "Normal" : "Challenge");
		ConfigDataRiftReviewDifficultyInfo difficultyInfo = NankeDreamUtils.GetDifficultyInfo(m_difficult);
		if (flag)
		{
			if (!string.IsNullOrEmpty(difficultyInfo.TreasureBoxIconPath))
			{
				Sprite sprite = AssetUtility.GetSprite(difficultyInfo.TreasureBoxIconPath);
				m_treasureChestImage.sprite = sprite;
			}
			m_treasureChestIconUIStateCtor.SetToUIStateExtra("Activate");
		}
		else
		{
			m_treasureChestIconUIStateCtor.SetToUIStateExtra(p);
		}
		if (RiftUtils.GetCompleteBattleShowAchNum(configDataBattleSceneInfo.BattleAchievementIds) > 0)
		{
			if (!string.IsNullOrEmpty(difficultyInfo.AchievementIconPath))
			{
				Sprite sprite2 = AssetUtility.GetSprite(difficultyInfo.AchievementIconPath);
				m_achievementImage.sprite = sprite2;
			}
			m_achievementIconUIStateCtor.SetToUIStateExtra("Activate");
		}
		else
		{
			m_achievementIconUIStateCtor.SetToUIStateExtra(p);
		}
	}

	public void UpdateSection()
	{
		if (m_isUnLock)
		{
			return;
		}
		m_timer += Time.deltaTime;
		if (m_timer >= m_checkTimeInterval)
		{
			m_timer -= m_checkTimeInterval;
			if (GameStaticVar.gamePlayer._0024Pde(m_sectionInfo.ID, out var _) && !m_isUnLock)
			{
				m_isUnLock = true;
				SetSectionUnlock();
			}
		}
	}

	private void SetSectionUnlock()
	{
		m_uiStateController.SetToUIStateExtra((m_difficult == RiftChapterDifficult.RiftChapterDifficult_Hard) ? "Normal" : "Challenge", p2: true);
		bool flag = GameStaticVar.gamePlayer._0024qde(m_sectionInfo.ID);
		m_battlePassText.SetActiveSafely(flag);
		if (!flag && !NankeDreamUtils.IsUnlockedSectionVisited(m_sectionInfo.ID))
		{
			m_redMark.SetActiveSafely(p2: true);
		}
		UpdateRewardGroup();
	}

	private void OnChapterItemClick(UIControllerBase p1)
	{
		if (NankeDreamUtils.IsActivityOpen(p1: true))
		{
			string arg = "";
			if (!m_isUnLock)
			{
				arg = GetTipText();
			}
			else if (!NankeDreamUtils.IsUnlockedSectionVisited(m_sectionInfo.ID))
			{
				m_redMark.SetActiveSafely(p2: false);
				NankeDreamUtils.SetUnlockedSectionVisited(m_sectionInfo.ID);
			}
			if (EventOnSectionItemClick != null)
			{
				EventOnSectionItemClick(m_isUnLock, arg, m_sectionInfo);
			}
		}
	}
}
