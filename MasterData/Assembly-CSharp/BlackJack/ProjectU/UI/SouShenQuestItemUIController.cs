using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenQuestItemUIController : UIControllerBase
{
	private ConfigDataSouShenQuestInfo m_info;

	private int m_finishedCount;

	private DateTime m_startTime;

	private WaitForSeconds m_waitForSeconds;

	private Coroutine m_refreshCoroutine;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	public void UpdateView(ConfigDataSouShenQuestInfo _1, int _1, DateTime _1)
	{
		m_info = _1;
		m_finishedCount = _1;
		m_startTime = _1;
		if (m_refreshCoroutine != null)
		{
			StopCoroutine(m_refreshCoroutine);
		}
		UpdateViewInternal();
	}

	private void UpdateViewInternal()
	{
		if (m_startTime > DateTime.MinValue)
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			if (m_startTime > currServerTime)
			{
				m_refreshCoroutine = StartCoroutine(RefreshTimeCoroutine());
				return;
			}
		}
		m_titleText.text = ((m_info.DisapperEventList.Count > 1) ? $"{m_info.Words}({m_finishedCount}/{m_info.DisapperEventList.Count})" : m_info.Words);
	}

	private IEnumerator RefreshTimeCoroutine()
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		while (m_startTime > currServerTime)
		{
			m_titleText.text = string.Format(m_info.FixedTimeWords, UIUtility.TimeSpanToStringHMS(m_startTime - currServerTime));
			if (m_waitForSeconds == null)
			{
				m_waitForSeconds = new WaitForSeconds(0.5f);
			}
			yield return m_waitForSeconds;
			currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		}
		UpdateViewInternal();
	}
}
