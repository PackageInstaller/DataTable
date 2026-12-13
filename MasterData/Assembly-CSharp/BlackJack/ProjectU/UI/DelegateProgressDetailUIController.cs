using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateProgressDetailUIController : UIControllerBase
{
	[AutoBind("./ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_progressBarObj;

	[AutoBind("./TextTime", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_timeText;

	[AutoBind("./Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_finishText;

	private DelegateProgressBarUIController m_barCtrl;

	private int[] m_secTemp;

	private DateTime m_completeTime;

	private bool m_needTickTime;

	private int m_curSec;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_barCtrl = GameObjectUtility.AddControllerToGameObject<DelegateProgressBarUIController>(m_progressBarObj);
		m_secTemp = new int[DelegateUIUtility.GetDelegateProcessSlotMaxCount()];
	}

	public void UpdateView()
	{
		m_barCtrl.UpdateView();
		int allMissionTotalSec = GetAllMissionTotalSec();
		m_completeTime = GameStaticVar.playerContext.GetCurrServerTime().AddSeconds(allMissionTotalSec);
		m_needTickTime = allMissionTotalSec > 0;
		if (m_needTickTime)
		{
			m_timeText.enabled = true;
			m_finishText.enabled = true;
		}
		else
		{
			m_timeText.enabled = false;
			m_finishText.enabled = false;
		}
	}

	public void UpdateView(int _1, int _1)
	{
		m_barCtrl.UpdateView(_1, _1);
	}

	private int GetAllMissionTotalSec()
	{
		ClearMissionTime();
		List<int> list = new List<int>();
		foreach (ILBProcessingDelegateMissionBase item in GameStaticVar.gamePlayer._0024gKD())
		{
			if (list.Contains(item._0024elD()) || DelegateUIUtility.IsMissionAssist(item._0024elD()))
			{
				continue;
			}
			list.Add(item._0024elD());
			if (!item._0024HlD())
			{
				int num = (int)(item._0024FlD() - GameStaticVar.playerContext.GetCurrServerTime()).TotalSeconds;
				if (num > 0)
				{
					AddMissionTime(num);
				}
			}
		}
		foreach (PendingDelegateMissionInfo item2 in GameStaticVar.gamePlayer._0024ClD())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item2.Id);
			if (configDataDelegateMissionInfo != null)
			{
				int num2 = configDataDelegateMissionInfo.CompleteTime * 60 - item2.ReduceTimeSecond;
				if (num2 > 0)
				{
					AddMissionTime(num2);
				}
			}
		}
		return GetMaxMissionTime();
	}

	private void ClearMissionTime()
	{
		for (int i = 0; i < m_secTemp.Length; i++)
		{
			m_secTemp[i] = 0;
		}
	}

	private void AddMissionTime(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024EKD();
		int num2 = int.MaxValue;
		int num3 = -1;
		for (int i = 0; i < num; i++)
		{
			if (m_secTemp[i] < num2)
			{
				num3 = i;
				num2 = m_secTemp[i];
			}
		}
		if (num3 >= 0)
		{
			m_secTemp[num3] += _1;
		}
	}

	private int GetMaxMissionTime()
	{
		int num = GameStaticVar.gamePlayer._0024EKD();
		int num2 = int.MinValue;
		for (int i = 0; i < num; i++)
		{
			if (m_secTemp[i] > num2)
			{
				num2 = m_secTemp[i];
			}
		}
		return num2;
	}

	private void Update()
	{
		if (m_needTickTime)
		{
			DelegateUIUtility.RefreshMissionLeftTimeText(m_timeText, m_completeTime, ref m_curSec);
			if (m_curSec <= 0)
			{
				m_timeText.enabled = false;
				m_finishText.enabled = false;
				m_needTickTime = false;
			}
		}
	}
}
