using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmNoticeUIController : MonoBehaviour
{
	private float m_time;

	private static int m_index = 0;

	private static string m_lastUserId = string.Empty;

	private int m_duration = 10;

	public CommonUIStateController m_stateCtrl;

	public Text m_text;

	public Transform m_noticePanel;

	public void UpdateNotice()
	{
		Init();
		Update();
	}

	private void Update()
	{
		Init();
		m_time += Time.deltaTime;
		if (m_time >= (float)m_duration)
		{
			if (HaveDataToUpdate())
			{
				int num = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024wud() != null) ? projectUPlayerContext.GamePlayer._0024wud().GetChasmSubmitItemInfos().Count() : 0);
				m_time = 0f;
				m_index = ((m_index < num - 1) ? (m_index + 1) : m_index);
				m_stateCtrl.SetToUIStateExtra("Change");
				UpdateText();
			}
			else
			{
				m_noticePanel.SetActiveSafely(_1: false);
			}
		}
	}

	private void UpdateText()
	{
		IEnumerable<ChasmSubmitInfo> enumerable = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024wud() != null) ? projectUPlayerContext.GamePlayer._0024wud().GetChasmSubmitItemInfos() : null);
		int num = ((enumerable != null) ? enumerable.Count() : (-1));
		m_index = ((m_index >= num) ? (num - 1) : m_index);
		if (m_index >= 0)
		{
			ChasmSubmitInfo chasmSubmitInfo = enumerable.ElementAt(m_index);
			m_lastUserId = chasmSubmitInfo.UserId;
			m_text.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ChasmSubmitItem), chasmSubmitInfo.SubmitPlayerName, chasmSubmitInfo.SubmitItemCount);
		}
	}

	private void Init()
	{
		if (m_stateCtrl == null)
		{
			m_time = m_duration;
			m_noticePanel = transform.Find("TopNoticPanel");
			m_stateCtrl = m_noticePanel.GetComponent<CommonUIStateController>();
			m_text = m_noticePanel.Find("Mask/Text").GetComponent<Text>();
		}
	}

	private bool HaveDataToUpdate()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024wud() != null) ? projectUPlayerContext.GamePlayer._0024wud().GetChasmSubmitItemInfos().Count() : 0);
		IEnumerable<ChasmSubmitInfo> enumerable = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024wud() != null) ? projectUPlayerContext.GamePlayer._0024wud().GetChasmSubmitItemInfos() : null);
		ChasmSubmitInfo chasmSubmitInfo = ((enumerable != null && num > 0) ? enumerable.ElementAt(num - 1) : null);
		if (num <= 0)
		{
			return false;
		}
		if (m_index == num - 1 && chasmSubmitInfo != null && m_lastUserId == chasmSubmitInfo.UserId)
		{
			return false;
		}
		if (m_index >= num && num > 0)
		{
			m_index = num - 1;
			m_lastUserId = chasmSubmitInfo.UserId;
		}
		return true;
	}
}
