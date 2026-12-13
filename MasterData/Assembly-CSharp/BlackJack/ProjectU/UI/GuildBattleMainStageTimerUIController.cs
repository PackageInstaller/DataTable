using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainStageTimerUIController : MonoBehaviour
{
	public Transform m_lightGroup;

	public Text m_timeTxt;

	public Text m_timeTxt2;

	public Transform m_lightGroup1;

	public Transform m_lightGroup2;

	private string m_strFormat;

	private DateTime m_endTime;

	private DateTime m_startTime;

	private DateTime m_sendGetInfoTime;

	private DateTime m_sendGetInfoStageTime;

	private int m_sendGetInfoSameStageCount;

	private string m_past = "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/Guang_03.png@Guang_03";

	private string m_curr = "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/Guang_04.png@Guang_04";

	private string m_past2 = "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/Guang_01.png@Guang_01";

	private string m_curr2 = "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/Guang_02.png@Guang_02";

	private int m_lastPastDay = -1;

	private void Awake()
	{
		m_lightGroup1 = transform.Find("FightStage/ProcessGroup/LightGroup");
		m_lightGroup2 = transform.Find("FightStage/ProcessGroup/LightGroup (1)");
		m_timeTxt = transform.Find("TextGroup/TimeText").GetComponent<Text>();
		m_timeTxt2 = transform.Find("RegistedGroup/TimeText (1)").GetComponent<Text>();
	}

	private void OnDisable()
	{
		CancelTimer();
	}

	public void CancelTimer()
	{
		CancelInvoke();
		m_lastPastDay = -1;
		m_sendGetInfoTime = (m_startTime = (m_endTime = DateTime.MinValue));
	}

	public void StartTimer(DateTime _1, DateTime _1, string _1 = null)
	{
		CancelTimer();
		m_strFormat = _1;
		m_startTime = _1;
		m_endTime = _1;
		m_lightGroup = (GuildBattleMainUIUtil.isInOrAfterBattle() ? m_lightGroup1 : m_lightGroup2);
		DateTime dateTime = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GetCurrServerTime() : DateTime.Now);
		Debug.Log($"GuildBattle M StartTimer {m_startTime} {m_endTime} {dateTime} {m_sendGetInfoTime}");
		InvokeRepeating("UpdateTimeTxt", 0f, 1f);
	}

	public void UpdateTimer(DateTime _1, DateTime _1, string _1 = null)
	{
		if (!(m_startTime == _1) || !(m_endTime == _1))
		{
			StartTimer(_1, _1, _1);
		}
	}

	private void UpdateTimeTxt()
	{
		DateTime dateTime = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GetCurrServerTime() : DateTime.Now);
		TimeSpan timeSpan = m_endTime - dateTime;
		string empty = string.Empty;
		if (GuildBattleMainUIUtil.isAfterMatch())
		{
			int num = ((!(m_endTime <= dateTime)) ? (timeSpan.Days * 24 + timeSpan.Hours) : 0);
			int num2 = ((!(m_endTime <= dateTime)) ? timeSpan.Minutes : 0);
			int num3 = ((!(m_endTime <= dateTime)) ? timeSpan.Seconds : 0);
			empty = $"{num:d2}:{num2:d2}:{num3:d2}";
		}
		else
		{
			empty = UIUtility.TimeSpanToString4(timeSpan);
			if (string.IsNullOrEmpty(empty))
			{
				empty = "0" + ConfigDataUtils._0024nGb(StringTableId.StringTableId_Time_Second);
			}
		}
		if (null != m_timeTxt)
		{
			m_timeTxt.text = (string.IsNullOrEmpty(m_strFormat) ? empty : string.Format(m_strFormat, empty));
		}
		if (null != m_timeTxt2 && null != m_timeTxt)
		{
			m_timeTxt2.text = m_timeTxt.text;
		}
		if (null != m_lightGroup && m_lightGroup.gameObject.activeSelf)
		{
			int num4 = GuildBattleMainUIUtil.GetServerDayOfYear(dateTime) - GuildBattleMainUIUtil.GetServerDayOfYear(m_startTime);
			num4 = ((num4 > 0) ? num4 : 0);
			num4 = ((num4 < m_lightGroup.childCount) ? num4 : m_lightGroup.childCount);
			if (m_lastPastDay != num4)
			{
				m_lastPastDay = num4;
				GameObjectUtility.SetGameObjectChildrenActiveCount(m_lightGroup.gameObject, num4);
				for (int i = 0; i < num4; i++)
				{
					m_lightGroup.GetChild(i).GetComponent<Image>().sprite = AssetUtility.GetSprite(GuildBattleMainUIUtil.isInOrAfterBattle() ? m_past : m_past2);
				}
				if (num4 < m_lightGroup.childCount && dateTime >= m_startTime)
				{
					m_lightGroup.GetChild(num4).SetActiveSafely(_1: true);
					m_lightGroup.GetChild(num4).GetComponent<Image>().sprite = AssetUtility.GetSprite(GuildBattleMainUIUtil.isInOrAfterBattle() ? m_curr : m_curr2);
				}
			}
		}
		if (m_sendGetInfoTime < m_endTime)
		{
			ref DateTime sendGetInfoTime = ref m_sendGetInfoTime;
			DateTime dateTime2;
			if (m_endTime < dateTime)
			{
				dateTime2 = dateTime.AddSeconds(2.0);
			}
			else
			{
				dateTime2 = ((m_endTime < DateTime.MaxValue) ? m_endTime.AddSeconds(2.0) : m_endTime);
			}
			sendGetInfoTime = dateTime2;
		}
		if (dateTime > m_sendGetInfoTime && !GuildBattleMainUIUtil.IsClientGM())
		{
			m_sendGetInfoTime = DateTime.MaxValue;
			m_sendGetInfoSameStageCount = ((m_sendGetInfoStageTime == m_endTime) ? (m_sendGetInfoSameStageCount + 1) : 0);
			m_sendGetInfoStageTime = m_endTime;
			if (m_sendGetInfoSameStageCount < 3)
			{
				GuildBattleMainUIUtil.GetInfoAndUpdateGuildBattleUI();
			}
		}
	}
}
