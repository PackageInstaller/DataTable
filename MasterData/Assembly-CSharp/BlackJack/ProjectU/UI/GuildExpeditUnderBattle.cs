using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditUnderBattle : MonoBehaviour
{
	private ILBExpeditionBossBase m_lbInfo;

	private GuildExpeditBossState m_bsState;

	private CommonUIStateController m_stateCtrl;

	public Text m_timeTxt;

	public Text m_timeDescTxt;

	public Image m_progress;

	public Button m_rewardBtn;

	public event Action EventOnRewardBtnClick;

	private void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_timeTxt = transform.Find("RemainingTimeValueText").GetComponent<Text>();
		m_timeDescTxt = transform.Find("RemainingTimeTitleText").GetComponent<Text>();
		m_progress = transform.Find("ProgressBarGroup/ProgressBar").GetComponent<Image>();
		m_rewardBtn = transform.Find("ChestIconButton").GetComponent<Button>();
		m_rewardBtn.onClick.AddListener(OnRewardBtnClick);
	}

	public void UpdateBossCrusadeInfo(ConfigDataGuildExpeditionBossInfo p1, ILBExpeditionBossBase p2, GuildExpeditBossState p3)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 != null && p2 != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			m_lbInfo = p2;
			m_bsState = p3;
			m_stateCtrl.SetToUIStateExtra((p3 == GuildExpeditBossState.fighting) ? "Battle" : "Complete");
			UpdateProgress();
		}
	}

	public void UpdateTime(string p1)
	{
		if (!(null == m_timeTxt))
		{
			m_timeTxt.text = p1;
			UpdateProgress();
		}
	}

	private void UpdateProgress()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && m_lbInfo != null)
		{
			double num = (projectUPlayerContext.GetCurrServerTime() - m_lbInfo._0024QbC()).TotalSeconds / (m_lbInfo._0024rbC() - m_lbInfo._0024QbC()).TotalSeconds;
			m_progress.fillAmount = ((m_bsState == GuildExpeditBossState.fighting) ? ((float)num) : 1f);
			m_timeTxt.SetActiveSafely(m_bsState == GuildExpeditBossState.fighting);
			m_timeDescTxt.SetActiveSafely(m_bsState == GuildExpeditBossState.fighting);
		}
	}

	private void OnRewardBtnClick()
	{
		if (EventOnRewardBtnClick != null)
		{
			EventOnRewardBtnClick();
		}
	}
}
