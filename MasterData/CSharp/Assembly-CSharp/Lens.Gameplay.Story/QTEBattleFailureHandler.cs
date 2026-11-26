using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Story;

public class QTEBattleFailureHandler : StoryBaseHandler
{
	private static int s_PendingReplayStoryId;

	private static PlayStoryMode s_SettlementPlayMode;

	protected override void OnCreate()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnQTEBattleFailure, OnQTEBattleFailure);
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnQTEBattleFailure, OnQTEBattleFailure);
	}

	private static void ClearSettlementDeferState()
	{
		s_PendingReplayStoryId = 0;
		s_SettlementPlayMode = PlayStoryMode.Callback;
	}

	public static void ForceCleanupSettlement()
	{
		ClearSettlementDeferState();
		AzurWorld.StoryMgr?.PauseOnReview(isPause: false);
		(UIManager.GetPage("PageQTEFailureSettlement") as PageQTEFailureSettlement)?.CloseForCleanup();
	}

	public static void NotifyFailureSettlementClosed()
	{
		PlayStoryMode playStoryMode = s_SettlementPlayMode;
		ClearSettlementDeferState();
		StoryManager storyMgr = AzurWorld.StoryMgr;
		storyMgr?.PauseOnReview(isPause: false);
		if (playStoryMode == PlayStoryMode.Callback)
		{
			storyMgr?.Section?.CurrentFragment?.ContinueFragEnd();
		}
		else
		{
			storyMgr?.Stop();
		}
		EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.QTECancelRetryWhenFail);
	}

	public static void NotifyRetryChallenge()
	{
		int replayId = s_PendingReplayStoryId;
		PlayStoryMode playMode = s_SettlementPlayMode;
		ClearSettlementDeferState();
		StoryManager storyMgr = AzurWorld.StoryMgr;
		if (storyMgr != null)
		{
			ApplyReplayStoryAfterFailure(storyMgr, replayId, playMode);
		}
	}

	private static void ApplyReplayStoryAfterFailure(StoryManager mgr, int replayId, PlayStoryMode playMode)
	{
		mgr.PauseOnReview(isPause: false);
		mgr.Section?.CurrentFragment?.ContinueFragEnd();
		if (playMode == PlayStoryMode.Callback)
		{
			bool flag = replayId > 0 && QTEPlayStoryAfterRealEnd.TrySchedulePlayStoryOnCurrentStoryRealEnd(mgr, replayId);
			QTEBehaviour.SetSuppressSubsequent(flag);
			if (replayId > 0 && !flag)
			{
				mgr.PlayStory(replayId, null, isContinuous: false, null, null, null, null, ignoreCheckRepeat: true);
			}
			return;
		}
		bool flag2 = replayId > 0 && QTEPlayStoryAfterRealEnd.TrySchedulePlayStoryOnCurrentStoryRealEnd(mgr, replayId);
		if (replayId > 0 && !flag2)
		{
			mgr.PlayStory(replayId, null, isContinuous: false, null, null, null, null, ignoreCheckRepeat: true);
		}
		else if (flag2)
		{
			mgr.Stop();
		}
	}

	private void OnQTEBattleFailure(EWorldEvent id, VarList args)
	{
		StoryManager storyMgr = AzurWorld.StoryMgr;
		if (storyMgr == null)
		{
			return;
		}
		int num = ((args != null && args.count > 0) ? args.GetInt(0) : 0);
		int num2 = ((args != null && args.count > 1) ? args.GetInt(1) : 0);
		PlayStoryMode playMode = ((args == null || args.count <= 2) ? PlayStoryMode.Interrupt : ((PlayStoryMode)args.GetInt(2)));
		switch (num)
		{
		case 1:
			if (num2 <= 0)
			{
				storyMgr.PauseOnReview(isPause: false);
			}
			else
			{
				ApplyReplayStoryAfterFailure(storyMgr, num2, playMode);
			}
			break;
		case 2:
			HandleReplayStoryWithSettlement(storyMgr, num2, playMode);
			break;
		default:
			OpenFailureSettlementForReturnWorld(storyMgr, playMode);
			break;
		}
	}

	private static void OpenFailureSettlementForReturnWorld(StoryManager mgr, PlayStoryMode playMode)
	{
		s_PendingReplayStoryId = 0;
		s_SettlementPlayMode = playMode;
		mgr.PauseOnReview(isPause: true);
		PageQTEFailureSettlementOptions options = new PageQTEFailureSettlementOptions
		{
			returnWorldOnly = true
		};
		UIManager.Open("PageQTEFailureSettlement", options, (bool openOk) =>
		{
			if (!openOk)
			{
				RecoverAfterSettlementOpenFailed(mgr);
			}
		}, ignoreQueue: true);
	}

	private static void HandleReplayStoryWithSettlement(StoryManager mgr, int replayId, PlayStoryMode playMode)
	{
		if (replayId <= 0)
		{
			mgr.PauseOnReview(isPause: false);
		}
		else
		{
			OpenFailureSettlementForReplay(mgr, replayId, playMode);
		}
	}

	private static void OpenFailureSettlementForReplay(StoryManager mgr, int pendingReplayId, PlayStoryMode playMode)
	{
		s_PendingReplayStoryId = pendingReplayId;
		s_SettlementPlayMode = playMode;
		mgr.PauseOnReview(isPause: true);
		UIManager.Open("PageQTEFailureSettlement", null, (bool openOk) =>
		{
			if (!openOk)
			{
				RecoverAfterSettlementOpenFailed(mgr);
			}
		}, ignoreQueue: true);
	}

	private static void RecoverAfterSettlementOpenFailed(StoryManager mgr)
	{
		PlayStoryMode playStoryMode = s_SettlementPlayMode;
		ClearSettlementDeferState();
		mgr.PauseOnReview(isPause: false);
		if (playStoryMode == PlayStoryMode.Callback)
		{
			mgr.Section?.CurrentFragment?.ContinueFragEnd();
		}
		else
		{
			mgr.Stop();
		}
	}
}
