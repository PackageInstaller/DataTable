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

	public void UpdateBossCrusadeInfo(ConfigDataGuildExpeditionBossInfo _1, ILBExpeditionBossBase _1, GuildExpeditBossState _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != null && _1 != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			m_lbInfo = _1;
			m_bsState = _1;
			m_stateCtrl.SetToUIStateExtra((_1 == GuildExpeditBossState.fighting) ? "Battle" : "Complete");
			UpdateProgress();
		}
	}

	public void UpdateTime(string _1)
	{
		if (!(null == m_timeTxt))
		{
			m_timeTxt.text = _1;
			UpdateProgress();
		}
	}

	private void UpdateProgress()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && m_lbInfo != null)
		{
			double num = (projectUPlayerContext.GetCurrServerTime() - m_lbInfo._0024ZVc()).TotalSeconds / (m_lbInfo._0024awc() - m_lbInfo._0024ZVc()).TotalSeconds;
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
