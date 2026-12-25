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

	public ActivityCampOpeSendTransactionTask(int p1, int p2, int p3 = -1)
	{
		m_charInCampId = p1;
		m_operationInCampId = p2;
		m_selectIndex = p3;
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

	protected void OnActivityCampsiteDialog(int p1, int p2, int p3, sbyte p4, List<BagItem> p5)
	{
		if (p3 == m_operationInCampId)
		{
			if (ProcessResult != null)
			{
				ProcessResult(p1, p2, p3, p4, p5);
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
