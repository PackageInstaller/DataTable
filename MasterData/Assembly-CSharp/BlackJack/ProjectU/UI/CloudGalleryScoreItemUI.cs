using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryScoreItemUI : UIControllerBase
{
	private float m_bottomScorePos = -200f;

	private float m_topScorePos = 50f;

	public int m_rewardId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Number", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numberUIState;

	[AutoBind("./Number/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_normalNumText;

	[AutoBind("./Number/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_greyNumText;

	[AutoBind("./Fraction/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currentTotalScoreText;

	[AutoBind("./Event", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_event;

	[AutoBind("./Event", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_eventBtn;

	[AutoBind("./Event/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconGroupUIState;

	[AutoBind("./IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardIconImage;

	[AutoBind("./IconGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardNumtext;

	[AutoBind("./Fraction", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fraction;

	[AutoBind("./CloudyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cloudyGroup;

	[AutoBind("./IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./GlowGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_glowGroup;

	[AutoBind("./ZhuanShu", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_zhuanShu;

	[AutoBind("./LimitTime", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitTime;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshUI(int p1)
	{
		m_rewardId = p1;
		m_normalNumText.SetActiveSafely(p2: false);
		m_greyNumText.SetActiveSafely(p2: false);
		RefreshLeftScoreUI();
		RefreshRewardIconUI();
		HandleRewardUIForEvent();
		RefreshCloudUI();
		RefreshTotalScoreUI();
	}

	public void SetEmptyUI()
	{
		m_rewardId = 0;
		m_numberUIState.SetActiveSafely(p2: false);
		m_event.SetActiveSafely(p2: false);
		m_fraction.SetActiveSafely(p2: false);
		m_rewardBtn.SetActiveSafely(p2: false);
		m_cloudyGroup.SetActiveSafely(p2: false);
		int num = CloudGalleryHelper.CurrentTotalScore();
		int p = CloudGalleryHelper.GetEntryInfo().ScoreRewardIdList.get_Item(0);
		ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(p);
		if (num < configDataCloudGalleryScoreRewardInfo.Score)
		{
			m_fraction.SetActiveSafely(p2: true);
			Vector3 localPosition = m_fraction.transform.localPosition;
			m_fraction.transform.localPosition = localPosition;
			float num2 = 1f * (float)num / (float)configDataCloudGalleryScoreRewardInfo.Score + 0.5f;
			localPosition.y = m_bottomScorePos + num2 * (m_topScorePos - m_bottomScorePos);
			m_fraction.transform.localPosition = localPosition;
			SetScoreUIInternal();
		}
		m_mainUIState.SetToUIStateExtra("Bridge01", p2: true);
		m_glowGroup.SetToUIStateExtra("Show");
		m_zhuanShu.SetActiveSafely(p2: false);
		m_limitTime.SetActiveSafely(p2: false);
	}

	private void RefreshLeftScoreUI()
	{
		int num = CloudGalleryHelper.GetEntryInfo().ScoreRewardIdList.IndexOf(m_rewardId);
		bool flag = CloudGalleryHelper.CurrentScoreRewardIndex() >= num;
		m_numberUIState.SetToUIStateExtra((!flag) ? "Grey" : "Normal", p2: true);
		ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(m_rewardId);
		if (!flag)
		{
			m_greyNumText.text = configDataCloudGalleryScoreRewardInfo.Score.ToString();
		}
		else
		{
			m_normalNumText.text = configDataCloudGalleryScoreRewardInfo.Score.ToString();
		}
	}

	private void RefreshRewardIconUI()
	{
		try
		{
			m_rewardBtn.SetActiveSafely(p2: true);
			m_rewardBtn.enabled = true;
			ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(m_rewardId);
			int num = CloudGalleryHelper.CurrentTotalScore();
			ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataCloudGalleryScoreRewardInfo.RewardGroupId);
			ItemInfo itemInfo = null;
			itemInfo = ((configDataDropGroupInfo.ConstantDropIds.Count <= 0) ? ConfigDataLoader.Instance.GetConfigDataRandomDropRewardInfo(configDataDropGroupInfo.RandomDropIds.get_Item(0)).ShowItems.get_Item(0) : ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0)).DropRewards.get_Item(0));
			m_rewardIconImage.sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(itemInfo.ItemId, itemInfo.ItemType));
			m_rewardNumtext.text = itemInfo.Count.ToString();
			m_zhuanShu.SetActiveSafely(SpecificMaterialUtility.IsExclusiveMaterial(itemInfo.ItemId, out var _));
			m_limitTime.SetActiveSafely(SpecificMaterialUtility.IsTimeLimitItem(itemInfo.ItemId, out var _, out var _));
			if (CloudGalleryHelper.IsRewardReceived(m_rewardId))
			{
				m_iconGroupUIState.SetToUIStateExtra("Receive", p2: true);
				m_glowGroup.SetToUIStateExtra("Show");
			}
			else if (num < configDataCloudGalleryScoreRewardInfo.Score)
			{
				m_iconGroupUIState.SetToUIStateExtra("Lock", p2: true);
				m_glowGroup.SetActiveSafely(p2: false);
			}
			else if (!CloudGalleryHelper.CanGetReward(m_rewardId))
			{
				m_iconGroupUIState.SetToUIStateExtra("NormalGlow", p2: true);
				m_glowGroup.SetActiveSafely(p2: false);
			}
			else
			{
				m_iconGroupUIState.SetToUIStateExtra("Normal", p2: true);
				m_glowGroup.SetToUIStateExtra("Show");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void HandleRewardUIForEvent()
	{
		if (CloudGalleryHelper.FirstRewardIdAfterPassHardMode() == m_rewardId)
		{
			m_event.SetActiveSafely(!CloudGalleryHelper.HasPassedHardMode());
			m_mainUIState.SetToUIStateExtra(CloudGalleryHelper.HasPassedHardMode() ? "Bridge04" : "Bridge03", p2: true);
			m_rewardBtn.SetActiveSafely(CloudGalleryHelper.HasPassedHardMode());
		}
		else
		{
			m_event.SetActiveSafely(p2: false);
			m_mainUIState.SetToUIStateExtra("Bridge01", p2: true);
			m_rewardBtn.SetActiveSafely(p2: true);
		}
	}

	private void RefreshCloudUI()
	{
		ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(m_rewardId);
		int num = CloudGalleryHelper.CurrentTotalScore();
		int num2 = CloudGalleryHelper.GetEntryInfo().ScoreRewardIdList.IndexOf(m_rewardId);
		int num3 = CloudGalleryHelper.CurrentScoreRewardIndex();
		if (num2 == 0)
		{
			m_cloudyGroup.SetActiveSafely(p2: false);
		}
		else if (num < configDataCloudGalleryScoreRewardInfo.Score && num2 - num3 > 1)
		{
			m_cloudyGroup.SetActiveSafely(p2: true);
			m_cloudyGroup.SetToUIStateExtra("Close");
		}
		else
		{
			m_cloudyGroup.SetActiveSafely(p2: false);
		}
	}

	private void RefreshTotalScoreUI()
	{
		ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(m_rewardId);
		int num = CloudGalleryHelper.CurrentTotalScore();
		ConfigDataCloudGalleryEntryInfo entryInfo = CloudGalleryHelper.GetEntryInfo();
		int num2 = entryInfo.ScoreRewardIdList.IndexOf(m_rewardId);
		if (num < configDataCloudGalleryScoreRewardInfo.Score)
		{
			m_fraction.SetActiveSafely(p2: false);
			return;
		}
		if (entryInfo.ScoreRewardIdList.Count > num2 + 1 && num >= ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(entryInfo.ScoreRewardIdList.get_Item(num2 + 1)).Score)
		{
			m_fraction.SetActiveSafely(p2: false);
			return;
		}
		m_fraction.SetActiveSafely(p2: true);
		Vector3 localPosition = m_fraction.transform.localPosition;
		if (entryInfo.ScoreRewardIdList.Count > num2 + 1)
		{
			ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo2 = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(entryInfo.ScoreRewardIdList.get_Item(num2 + 1));
			float num3 = 1f * (float)(num - configDataCloudGalleryScoreRewardInfo.Score) / (float)(configDataCloudGalleryScoreRewardInfo2.Score - configDataCloudGalleryScoreRewardInfo.Score) + 0.5f;
			localPosition.y = m_bottomScorePos + num3 * (m_topScorePos - m_bottomScorePos);
		}
		else
		{
			localPosition.y = (m_bottomScorePos + m_topScorePos) / 2f;
		}
		m_fraction.transform.localPosition = localPosition;
		SetScoreUIInternal();
	}

	private void SetScoreUIInternal()
	{
		m_currentTotalScoreText.text = CloudGalleryHelper.CurrentTotalScore().ToString();
	}
}
