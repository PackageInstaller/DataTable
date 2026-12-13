using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditMonsterItemUIController : MonoBehaviour
{
	private ConfigDataGuildExpeditionBossInfo m_bossInfo;

	public CommonUIStateController m_stateCtrl;

	public ButtonEx m_stateButton;

	public Image m_iconImg;

	public Text m_countDownTimeTxt;

	public event Action<ConfigDataGuildExpeditionBossInfo> EventOnItemBtnClick;

	private void Awake()
	{
		m_stateCtrl = transform.Find("Item").GetComponent<CommonUIStateController>();
		m_stateButton = transform.Find("Item").GetComponent<ButtonEx>();
		m_iconImg = transform.Find("Item/IconImage/Image").GetComponent<Image>();
		m_countDownTimeTxt = transform.Find("Item/BorderImage/Text").GetComponent<Text>();
		m_stateButton.onClick.AddListener(OnItemBtnClick);
	}

	public void UpdateInfo(int _1)
	{
		m_bossInfo = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionBossInfo(_1);
		m_stateCtrl.SetToUIStateExtra(GuildUIUtilExpedit.GetState(_1));
		float scale = GuildUIUtilExpedit.GetScale(_1);
		transform.localScale = new Vector3(scale, scale, scale);
		if (m_bossInfo != null)
		{
			m_iconImg.sprite = AssetUtility.GetSprite(m_bossInfo.ItemIcon);
			if (GuildUIUtilExpedit.GetExpeditBossState(m_bossInfo.ID) == GuildExpeditBossState.waitFight)
			{
				UpdateTime();
				InvokeRepeating("UpdateTime", 0f, 1f);
			}
		}
	}

	public void Close()
	{
		CancelInvoke();
	}

	private void UpdateTime()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_bossInfo != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024mxd() != null)
		{
			ILBExpeditionBossBase iLBExpeditionBossBase = projectUPlayerContext.GamePlayer._0024mxd()._0024rAC()._0024AAC(m_bossInfo.ID);
			if (iLBExpeditionBossBase != null)
			{
				m_countDownTimeTxt.text = UIUtility.TimeSpanToString3(iLBExpeditionBossBase._0024VaC() - projectUPlayerContext.GetCurrServerTime(), "00:00:00");
			}
		}
	}

	private void OnItemBtnClick()
	{
		if (EventOnItemBtnClick != null)
		{
			EventOnItemBtnClick(m_bossInfo);
		}
	}
}
