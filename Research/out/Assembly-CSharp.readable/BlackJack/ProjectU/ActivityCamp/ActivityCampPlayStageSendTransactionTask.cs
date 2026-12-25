using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.ActivityCamp;

public class ActivityCampPlayStageSendTransactionTask : NetWorkTaskBase
{
	private int m_operationInCampId;

	public Action<int, int> ProcessResult;

	public ActivityCampPlayStageSendTransactionTask(int p1)
	{
		m_operationInCampId = p1;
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

	protected void OnActivityCampTimelineRes(int p1, int p2)
	{
		if (m_operationInCampId != p2)
		{
			Debug.LogError("OnActivityCampTimelineRes ret mismatch:");
			return;
		}
		if (ProcessResult != null)
		{
			ProcessResult(p1, p2);
		}
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendActivityPlayTimeline(m_operationInCampId);
	}
}
