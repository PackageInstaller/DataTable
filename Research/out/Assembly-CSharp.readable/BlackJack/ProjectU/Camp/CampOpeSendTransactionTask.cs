using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Camp;

public class CampOpeSendTransactionTask : NetWorkTaskBase
{
	private int m_refreshInCampId;

	private int m_charInCampId;

	private int m_operationInCampId;

	private int m_selectIndex = -1;

	public Action<int, int, int, int, int, List<BagItem>> ProcessResult;

	public CampOpeSendTransactionTask(int p1, int p2, int p3, int p4 = -1)
	{
		m_refreshInCampId = p1;
		m_charInCampId = p2;
		m_operationInCampId = p3;
		m_selectIndex = p4;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnCampsiteDialog += OnCampsiteDialog;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCampsiteDialog -= OnCampsiteDialog;
		}
	}

	protected void OnCampsiteDialog(int p1, int p2, int p3, int p4, int p5, List<BagItem> p6)
	{
		if (p4 == m_operationInCampId && m_refreshInCampId == p2)
		{
			if (ProcessResult != null)
			{
				ProcessResult(p1, p2, p3, p4, p5, p6);
			}
			OnTransactionComplete();
		}
		else
		{
			Debug.LogError("OnCampsiteDialog ret mismatch:");
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCampsiteDialog(m_refreshInCampId, m_charInCampId, m_operationInCampId, m_selectIndex);
	}
}
