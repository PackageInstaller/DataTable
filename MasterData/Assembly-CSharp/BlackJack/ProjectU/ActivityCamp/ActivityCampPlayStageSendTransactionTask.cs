using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.ActivityCamp;

public class ActivityCampPlayStageSendTransactionTask : NetWorkTaskBase
{
	private int m_operationInCampId;

	public Action<int, int> ProcessResult;

	public ActivityCampPlayStageSendTransactionTask(int _1)
	{
		m_operationInCampId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnActionActivityCampPlayTimeline += OnActivityCampTimelineRes;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnActionActivityCampPlayTimeline -= OnActivityCampTimelineRes;
		}
	}

	protected void OnActivityCampTimelineRes(int _1, int _1)
	{
		if (m_operationInCampId != _1)
		{
			Debug.LogError("OnActivityCampTimelineRes ret mismatch:");
			return;
		}
		if (ProcessResult != null)
		{
			ProcessResult(_1, _1);
		}
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendActivityPlayTimeline(m_operationInCampId);
	}
}
