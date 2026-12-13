using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class RiftReviewAchievementDialogueFinishNetTask : NetWorkTaskBase
{
	private int m_dialogueID;

	public RiftReviewAchievementDialogueFinishNetTask(int _1)
	{
		m_dialogueID = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftReviewDialogFinish += OnRiftReviewBattleSectionFinished;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftReviewDialogFinish -= OnRiftReviewBattleSectionFinished;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftReviewAchievementDialogueFinishReq(m_dialogueID);
	}

	private void OnRiftReviewBattleSectionFinished(int _1, int _1)
	{
		Result = _1;
		Stop();
	}
}
