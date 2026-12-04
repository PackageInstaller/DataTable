using CSnap.Core;
using CSnap.UIFramework;
using cfg.common;

namespace CSnap.Client;

public class SeasonBattleResultUpgradeWindowController : AWindowController
{
	private MonoSeasonBattleResultUpgradeWindowController monoData;

	private string nextScreenId;

	private const string AniExtraUp_Name = "Ani_SeasonBattleResultUpgradeWindowController_InUp";

	private const string AniNormal_Name = "Ani_SeasonBattleResultUpgradeWindowController_InNormal";

	private uint m_timerToken;

	protected override void OnOpen()
	{
		if (Data != null)
		{
			RankUpgradeData rankUpgradeData = Data as RankUpgradeData;
			nextScreenId = rankUpgradeData.JumpScreenId;
			SetData(rankUpgradeData);
		}
	}

	protected override void OnClose()
	{
		ClearTimer();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void OnBtnCloseClick()
	{
		if (!string.IsNullOrEmpty(nextScreenId))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen(nextScreenId);
		}
		else
		{
			CloseRequest(this);
		}
	}

	private void SetData(RankUpgradeData data)
	{
		LadderTier ladderTier = PbConfigManager.GetTables().TbLadderTier.Get(data.orgDanId);
		if (ladderTier != null)
		{
			TierRes tbTierRes = ladderTier.GetTbTierRes();
			if (tbTierRes != null)
			{
				UIUtils.SetImageAsync(tbTierRes.TierIcon, monoData.rawimgRankIconOrg);
				UIUtils.SetImageAsync(tbTierRes.TierIcon, monoData.rawimgRankIconOrg2);
				monoData.txtRankOrg.SetText((ulong)tbTierRes.TierName);
			}
		}
		LadderTier ladderTier2 = PbConfigManager.GetTables().TbLadderTier.Get(data.curDanId);
		if (ladderTier2 != null)
		{
			TierRes tbTierRes2 = ladderTier2.GetTbTierRes();
			if (tbTierRes2 != null)
			{
				UIUtils.SetImageAsync(tbTierRes2.TierIcon, monoData.rawimgRankIconCur);
				UIUtils.SetImageAsync(tbTierRes2.TierIcon, monoData.rawimgRankIconCur2);
				monoData.txtRankCur.SetText((ulong)tbTierRes2.TierName);
			}
		}
		if (data.flag == 0)
		{
			Anim.get_Item("Ani_SeasonBattleResultUpgradeWindowController_InNormal").time = 0f;
			Anim.Play("Ani_SeasonBattleResultUpgradeWindowController_InNormal");
			UIUtils.SetActive(monoData.grpShowArrowUp01.gameObject, flag: false);
			UIUtils.SetActive(monoData.goNormalUpgrade, flag: true);
			UIUtils.SetActive(monoData.goExtraUpgrade, flag: false);
		}
		else
		{
			PlayExtraAni();
			UIUtils.SetActive(monoData.grpShowArrowUp01.gameObject, flag: true);
			UIUtils.SetActive(monoData.goNormalUpgrade, flag: false);
			UIUtils.SetActive(monoData.goExtraUpgrade, flag: true);
		}
	}

	private void PlayExtraAni()
	{
		Anim.get_Item("Ani_SeasonBattleResultUpgradeWindowController_InUp").time = 0f;
		Anim.Play("Ani_SeasonBattleResultUpgradeWindowController_InUp");
	}

	private void ClearTimer()
	{
		if (m_timerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerToken);
			m_timerToken = 0u;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSeasonBattleResultUpgradeWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
