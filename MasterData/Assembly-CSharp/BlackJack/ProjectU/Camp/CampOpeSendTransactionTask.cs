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

	public CampOpeSendTransactionTask(int _1, int _1, int _1, int _1 = -1)
	{
		m_refreshInCampId = _1;
		m_charInCampId = _1;
		m_operationInCampId = _1;
		m_selectIndex = _1;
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

	protected void OnCampsiteDialog(int _1, int _1, int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 == m_operationInCampId && m_refreshInCampId == _1)
		{
			if (ProcessResult != null)
			{
				ProcessResult(_1, _1, _1, _1, _1, _1);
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
