using Lens.Gameplay.UI;

namespace Lens.Gameplay.Story;

internal static class StoryHandoffGuard
{
	private const int MaxCaptureWidth = 2560;

	private const int MaxCaptureHeight = 1440;

	private const int CloseDelayFrames = 3;

	private const float MaxHoldSeconds = 8f;

	private static ulong s_SourceKey;

	private static int s_SourceStoryId;

	private static int s_TargetStoryId;

	private static int s_ContinuationSourceStoryId;

	private static StoryHandoffFreezeOverlay s_Overlay;

	private static bool HasActiveHandoff
	{
		get
		{
			if (s_SourceKey == 0L && s_TargetStoryId <= 0)
			{
				return s_Overlay != null;
			}
			return true;
		}
	}

	public static void MarkPending(StoryPlayParam playParam, int sourceStoryId, int targetStoryId)
	{
		ulong num = MakeKey(playParam);
		if (num == 0L || sourceStoryId <= 0 || targetStoryId <= 0)
		{
			return;
		}
		if (s_Overlay != null && s_TargetStoryId == 0 && sourceStoryId == s_ContinuationSourceStoryId)
		{
			s_SourceKey = num;
			s_SourceStoryId = sourceStoryId;
			s_TargetStoryId = targetStoryId;
			return;
		}
		if (HasActiveHandoff)
		{
			CompleteNow();
		}
		s_SourceKey = num;
		s_SourceStoryId = sourceStoryId;
		s_TargetStoryId = targetStoryId;
	}

	public static void MarkContinuationSource(int sourceStoryId)
	{
		if (sourceStoryId > 0)
		{
			s_ContinuationSourceStoryId = sourceStoryId;
		}
	}

	public static void TryCaptureBeforeSourceDestroy(StoryPlayParam playParam, int sourceStoryId)
	{
		bool flag = HasPendingSource(playParam, sourceStoryId);
		bool flag2 = !flag && sourceStoryId > 0 && sourceStoryId == s_ContinuationSourceStoryId;
		if ((flag || flag2) && !(s_Overlay != null))
		{
			s_Overlay = StoryHandoffFreezeOverlay.Show(2560, 1440);
			if (!(s_Overlay == null))
			{
				s_Overlay.CloseAfterSeconds(8f);
			}
		}
	}

	public static void CompleteForTarget(int storyId)
	{
		if (s_Overlay != null && s_TargetStoryId == 0 && s_ContinuationSourceStoryId > 0 && storyId > 0 && storyId != s_ContinuationSourceStoryId)
		{
			StoryHandoffFreezeOverlay storyHandoffFreezeOverlay = s_Overlay;
			ResetState();
			storyHandoffFreezeOverlay.CloseAfterFrames(3);
		}
		else if (storyId > 0 && storyId == s_TargetStoryId)
		{
			StoryHandoffFreezeOverlay storyHandoffFreezeOverlay2 = s_Overlay;
			ResetExplicitState();
			if (storyHandoffFreezeOverlay2 != null)
			{
				storyHandoffFreezeOverlay2.CloseAfterFrames(3);
			}
		}
	}

	public static void CancelContinuationIfNoNextStory(int sourceStoryId, StoryManager storyManager)
	{
		if (sourceStoryId > 0 && sourceStoryId == s_ContinuationSourceStoryId && !(s_Overlay == null))
		{
			int valueOrDefault = (storyManager?.controller?.storyId).GetValueOrDefault();
			if (valueOrDefault <= 0 || valueOrDefault == sourceStoryId)
			{
				StoryHandoffFreezeOverlay storyHandoffFreezeOverlay = s_Overlay;
				ResetState();
				storyHandoffFreezeOverlay?.CloseAfterFrames(3);
			}
		}
	}

	public static void Cancel(StoryPlayParam playParam)
	{
		ulong num = MakeKey(playParam);
		if (num != 0L && num == s_SourceKey)
		{
			CompleteNow();
		}
	}

	public static void CancelForTarget(int storyId)
	{
		if (storyId > 0 && storyId == s_TargetStoryId)
		{
			CompleteNow();
		}
	}

	private static void CompleteNow()
	{
		StoryHandoffFreezeOverlay storyHandoffFreezeOverlay = s_Overlay;
		ResetState();
		storyHandoffFreezeOverlay?.CloseNow();
	}

	private static void ResetState()
	{
		ResetExplicitState();
		s_ContinuationSourceStoryId = 0;
	}

	private static void ResetExplicitState()
	{
		s_SourceKey = 0uL;
		s_SourceStoryId = 0;
		s_TargetStoryId = 0;
		s_Overlay = null;
	}

	private static bool HasPendingSource(StoryPlayParam playParam, int sourceStoryId)
	{
		ulong num = MakeKey(playParam);
		if (num != 0L && num == s_SourceKey)
		{
			return sourceStoryId == s_SourceStoryId;
		}
		return false;
	}

	private static ulong MakeKey(StoryPlayParam playParam)
	{
		if (playParam == null || playParam.objIndex == 0)
		{
			return 0uL;
		}
		return ((ulong)playParam.objIndex << 32) | (uint)playParam.version;
	}
}
