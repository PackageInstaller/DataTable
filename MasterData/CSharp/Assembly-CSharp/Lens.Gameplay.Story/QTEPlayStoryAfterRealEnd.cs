using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Story;

public static class QTEPlayStoryAfterRealEnd
{
	private sealed class DeferredQteStoryEndState
	{
		public readonly WeakReference<StoryPlayParam> playParamRef;

		public readonly uint objIndex;

		public readonly int version;

		public readonly List<Action> deferredActions = new List<Action>();

		public bool dispatchInstalled;

		public bool playStoryScheduled;

		public DeferredQteStoryEndState(StoryPlayParam playParam)
		{
			playParamRef = new WeakReference<StoryPlayParam>(playParam);
			objIndex = playParam.objIndex;
			version = playParam.version;
		}

		public bool IsStillValid()
		{
			if (!playParamRef.TryGetTarget(out var target) || target == null)
			{
				return false;
			}
			if (target.objIndex == objIndex)
			{
				return target.version == version;
			}
			return false;
		}
	}

	private static readonly Dictionary<ulong, DeferredQteStoryEndState> s_DeferredQteStoryEndStates = new Dictionary<ulong, DeferredQteStoryEndState>();

	public static void EnqueueDeferredQteStoryEndBroadcast(StoryPlayParam playParam, Action dispatch)
	{
		if (playParam != null && dispatch != null)
		{
			GetOrCreateState(playParam)?.deferredActions.Add(dispatch);
		}
	}

	public static bool TryScheduleDeferredQteStoryEndOnCurrentStoryRealEnd(StoryManager mgr)
	{
		StoryPlayParam playParam = mgr?.controller?.playParam;
		if (playParam == null)
		{
			return false;
		}
		DeferredQteStoryEndState state = GetOrCreateState(playParam);
		if (state == null)
		{
			return false;
		}
		if (state.dispatchInstalled)
		{
			return true;
		}
		state.dispatchInstalled = true;
		Action<bool, StoryRealEndCallbackParam> prev = playParam.storyRealEndCallback;
		playParam.storyRealEndCallback = (bool isOk, StoryRealEndCallbackParam endParam) =>
		{
			state.dispatchInstalled = false;
			prev?.Invoke(isOk, endParam);
			if (!isOk)
			{
				ClearDeferredQteStoryEndBroadcasts(playParam);
			}
			else if (!state.playStoryScheduled)
			{
				TakeAndClearDeferredQteStoryEndBroadcasts(playParam)?.Invoke();
			}
		};
		return true;
	}

	public static bool TryScheduleOnCurrentStoryRealEnd(StoryManager mgr, Action continuation)
	{
		if (mgr == null || continuation == null)
		{
			return false;
		}
		StoryPlayParam storyPlayParam = mgr.controller?.playParam;
		if (storyPlayParam == null)
		{
			return false;
		}
		Action<bool, StoryRealEndCallbackParam> prev = storyPlayParam.storyRealEndCallback;
		storyPlayParam.storyRealEndCallback = (bool isOk, StoryRealEndCallbackParam endParam) =>
		{
			prev?.Invoke(isOk, endParam);
			if (isOk)
			{
				continuation();
			}
		};
		return true;
	}

	public static bool TrySchedulePlayStoryOnCurrentStoryRealEnd(StoryManager mgr, int storyId, bool ignoreCheckRepeat = true)
	{
		if (storyId <= 0 || mgr == null)
		{
			return false;
		}
		StoryPlayParam playParam = mgr.controller?.playParam;
		if (playParam == null)
		{
			return false;
		}
		DeferredQteStoryEndState state = GetOrCreateState(playParam);
		if (state != null)
		{
			state.playStoryScheduled = true;
		}
		Action<bool, StoryRealEndCallbackParam> prev = playParam.storyRealEndCallback;
		int scheduledStoryId = playParam.storyId;
		bool scheduled = false;
		StoryHandoffGuard.MarkPending(playParam, scheduledStoryId, storyId);
		playParam.storyRealEndCallback = (bool isOk, StoryRealEndCallbackParam endParam) =>
		{
			if (!isOk)
			{
				EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
				StoryHandoffGuard.Cancel(playParam);
				if (state != null)
				{
					state.playStoryScheduled = false;
				}
				prev?.Invoke(arg1: false, endParam);
			}
			else
			{
				PlayNext();
			}
		};
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
		return true;
		void OnStoryRealEnd(EStoryEvent id, VarList args)
		{
			if (args != null && args.count > 0 && args.GetInt(0) == scheduledStoryId)
			{
				EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
				StoryController controller = mgr.controller;
				if (controller == null || controller.playParam != playParam || controller.stopReason != EStoryStopReason.Normal)
				{
					StoryHandoffGuard.Cancel(playParam);
					if (state != null)
					{
						state.playStoryScheduled = false;
					}
					ClearDeferredQteStoryEndBroadcasts(playParam);
				}
				else if (state != null && !state.IsStillValid())
				{
					StoryHandoffGuard.Cancel(playParam);
					state.playStoryScheduled = false;
					ClearDeferredQteStoryEndBroadcasts(playParam);
				}
				else
				{
					PlayNext();
				}
			}
		}
		void PlayNext()
		{
			if (!scheduled)
			{
				EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
				scheduled = true;
				Action tail = TakeAndClearDeferredQteStoryEndBroadcasts(playParam);
				Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = (bool isOk2, StoryRealEndCallbackParam e2) =>
				{
					if (!isOk2)
					{
						StoryHandoffGuard.CancelForTarget(storyId);
					}
					prev?.Invoke(isOk2, e2);
					if (isOk2)
					{
						tail?.Invoke();
					}
					StoryHandoffGuard.CancelContinuationIfNoNextStory(storyId, mgr);
				};
				StoryHandoffGuard.MarkContinuationSource(storyId);
				mgr.PlayStory(storyId, storyRealEndCallback, isContinuous: false, null, null, null, null, ignoreCheckRepeat);
			}
		}
	}

	private static DeferredQteStoryEndState GetOrCreateState(StoryPlayParam playParam)
	{
		PruneInvalidStates();
		ulong num = MakeKey(playParam);
		if (num == 0L)
		{
			return null;
		}
		if (s_DeferredQteStoryEndStates.TryGetValue(num, out var value))
		{
			return value;
		}
		value = new DeferredQteStoryEndState(playParam);
		s_DeferredQteStoryEndStates.set_Item(num, value);
		return value;
	}

	private static Action TakeAndClearDeferredQteStoryEndBroadcasts(StoryPlayParam playParam)
	{
		PruneInvalidStates();
		ulong num = MakeKey(playParam);
		if (num == 0L || !s_DeferredQteStoryEndStates.TryGetValue(num, out var value) || value.deferredActions.Count == 0)
		{
			return null;
		}
		Action[] copy = value.deferredActions.ToArray();
		s_DeferredQteStoryEndStates.Remove(num);
		return () =>
		{
			for (int i = 0; i < copy.Length; i++)
			{
				copy[i]?.Invoke();
			}
		};
	}

	private static void ClearDeferredQteStoryEndBroadcasts(StoryPlayParam playParam)
	{
		PruneInvalidStates();
		ulong num = MakeKey(playParam);
		if (num != 0L)
		{
			s_DeferredQteStoryEndStates.Remove(num);
		}
	}

	private static ulong MakeKey(StoryPlayParam playParam)
	{
		if (playParam == null || playParam.objIndex == 0)
		{
			return 0uL;
		}
		return ((ulong)playParam.objIndex << 32) | (uint)playParam.version;
	}

	private static void PruneInvalidStates()
	{
		if (s_DeferredQteStoryEndStates.Count == 0)
		{
			return;
		}
		List<ulong> list = null;
		foreach (KeyValuePair<ulong, DeferredQteStoryEndState> s_DeferredQteStoryEndState in s_DeferredQteStoryEndStates)
		{
			if (!s_DeferredQteStoryEndState.Value.IsStillValid())
			{
				if (list == null)
				{
					list = new List<ulong>();
				}
				list.Add(s_DeferredQteStoryEndState.Key);
			}
		}
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				s_DeferredQteStoryEndStates.Remove(list.get_Item(i));
			}
		}
	}
}
