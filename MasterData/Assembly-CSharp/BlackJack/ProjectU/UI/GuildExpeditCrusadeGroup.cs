using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditCrusadeGroup : MonoBehaviour
{
	private ILBExpeditionBossBase m_lbInfo;

	private GuildExpeditBossState m_bsState;

	private CommonUIStateController m_stateCtrl;

	private Text m_timeTxt;

	private Image m_progress;

	private Button m_rewardBtn;

	public event Action EventOnRewardBtnClick;

	private void Awake()
	{
		m_stateCtrl = transform.Find("SwitchState").GetComponent<CommonUIStateController>();
		m_timeTxt = transform.Find("WinPointRewardGroup/TextTime2").GetComponent<Text>();
		m_progress = transform.Find("WinPointRewardGroup/WinPointGroup/ExpProgressBar").GetComponent<Image>();
		m_rewardBtn = transform.Find("WinPointRewardGroup/Image").GetComponent<Button>();
		m_rewardBtn.onClick.AddListener(OnRewardBtnClick);
	}

	public void UpdateBossCrusadeInfo(ConfigDataGuildExpeditionBossInfo _1, ILBExpeditionBossBase _1, GuildExpeditBossState _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != null && _1 != null && GuildExpeditUIController.CanShowCrusade(_1) && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			m_lbInfo = _1;
			m_bsState = _1;
			m_stateCtrl.SetToUIStateExtra((_1 == GuildExpeditBossState.fighting) ? "Crusading" : "Crusaded");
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
			double num = (projectUPlayerContext.GetCurrServerTime() - m_lbInfo._0024VaC()).TotalSeconds / (m_lbInfo._0024waC() - m_lbInfo._0024VaC()).TotalSeconds;
			m_progress.fillAmount = ((m_bsState == GuildExpeditBossState.fighting) ? ((float)num) : 1f);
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
