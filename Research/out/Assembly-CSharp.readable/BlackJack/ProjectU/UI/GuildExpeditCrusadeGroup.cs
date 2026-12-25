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

	public void UpdateBossCrusadeInfo(ConfigDataGuildExpeditionBossInfo p1, ILBExpeditionBossBase p2, GuildExpeditBossState p3)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 != null && p2 != null && GuildExpeditUIController.CanShowCrusade(p3) && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			m_lbInfo = p2;
			m_bsState = p3;
			m_stateCtrl.SetToUIStateExtra((p3 == GuildExpeditBossState.fighting) ? "Crusading" : "Crusaded");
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
