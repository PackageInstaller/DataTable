using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.ActivityCamp;

public class ActivityCampOpeSendTransactionTask : NetWorkTaskBase
{
	private int m_charInCampId;

	private int m_operationInCampId;

	private int m_selectIndex = -1;

	public Action<int, int, int, sbyte, List<BagItem>> ProcessResult;

	public ActivityCampOpeSendTransactionTask(int _1, int _1, int _1 = -1)
	{
		m_charInCampId = _1;
		m_operationInCampId = _1;
		m_selectIndex = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnActivityCampOperate += OnActivityCampsiteDialog;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnActivityCampOperate -= OnActivityCampsiteDialog;
		}
	}

	protected void OnActivityCampsiteDialog(int _1, int _1, int _1, sbyte _1, List<BagItem> _1)
	{
		if (_1 == m_operationInCampId)
		{
			if (ProcessResult != null)
			{
				ProcessResult(_1, _1, _1, _1, _1);
			}
			OnTransactionComplete();
		}
		else
		{
			Debug.LogError("OnActivityCampsiteDialog ret mismatch:");
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendActivityCampOperateReq(m_charInCampId, m_operationInCampId, (byte)m_selectIndex);
	}
}
