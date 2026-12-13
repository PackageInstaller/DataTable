using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class UnchartedButtonConfig : MonoBehaviour
{
	protected enum EState
	{
		None,
		Prepare,
		During,
		Reward
	}

	[SerializeField]
	protected Text m_timeText;

	[SerializeField]
	protected List<GameObject> m_prepareObjList = new List<GameObject>();

	[SerializeField]
	protected List<GameObject> m_duringObjList = new List<GameObject>();

	[SerializeField]
	protected List<GameObject> m_rewardObjList = new List<GameObject>();

	protected List<GameObject> m_showObjList = new List<GameObject>();

	protected List<GameObject> m_allObjList = new List<GameObject>();

	private float m_curTime;

	private float m_refreshInterval = 1f;

	public virtual bool isFuncOpened
	{
		get
		{
			int ;
			return GameStaticVar.gamePlayer._0024bUD(gameFuncType, out );
		}
	}

	public abstract GameFunctionType gameFuncType { get; }

	protected virtual void Update()
	{
		m_curTime += Time.deltaTime;
		if (m_curTime > m_refreshInterval)
		{
			m_curTime = 0f;
			Refresh();
		}
	}

	protected virtual void OnEnable()
	{
		Refresh();
	}

	private void Refresh()
	{
		OnRefresh();
	}

	protected virtual void OnRefresh()
	{
	}

	protected void RefreshByState(EState _1, DateTime _1 = default(DateTime), DateTime _1 = default(DateTime))
	{
		m_showObjList.Clear();
		m_allObjList.Clear();
		m_allObjList.AddRange(m_prepareObjList);
		m_allObjList.AddRange(m_duringObjList);
		m_allObjList.AddRange(m_rewardObjList);
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnchartedActivityShowEndTime);
		string format2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnchartedActivityRewardEndTime);
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
		m_timeText.enabled = true;
		switch (_1)
		{
		case EState.Prepare:
			m_timeText.enabled = false;
			m_showObjList.AddRange(m_prepareObjList);
			break;
		case EState.During:
			m_timeText.enabled = true;
			m_showObjList.AddRange(m_duringObjList);
			m_timeText.text = string.Format(format, _1.ToString(text), _1.ToString(text));
			break;
		case EState.Reward:
			m_timeText.enabled = true;
			m_showObjList.AddRange(m_rewardObjList);
			m_timeText.text = string.Format(format2, _1.ToString(text));
			break;
		default:
			m_timeText.enabled = false;
			break;
		}
		foreach (GameObject allObj in m_allObjList)
		{
			allObj.SetActiveSafely(m_showObjList.Contains(allObj));
		}
	}
}
