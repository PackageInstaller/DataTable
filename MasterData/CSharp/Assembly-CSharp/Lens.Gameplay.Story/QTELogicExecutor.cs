using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Story;

public static class QTELogicExecutor
{
	public static void Execute(List<QTELogicItem> items)
	{
		if (items == null)
		{
			return;
		}
		foreach (QTELogicItem item in items)
		{
			ExecuteItem(item);
		}
	}

	private static void ExecuteItem(QTELogicItem item)
	{
		if (item != null && item.logicType != QTELogicType.None)
		{
			switch (item.logicType)
			{
			case QTELogicType.PlayStory:
				ExecutePlayStory(item);
				break;
			case QTELogicType.BattleVictory:
				ExecuteBattleVictory(item);
				break;
			case QTELogicType.BattleFailure:
				ExecuteBattleFailure(item);
				break;
			case QTELogicType.InvalidateSpeedTrack:
				ExecuteInvalidateSpeedTrack(item);
				break;
			case QTELogicType.Broadcast:
				ExecuteBroadcast(item);
				break;
			}
		}
	}

	private static void RunWithPlayMode(PlayStoryMode mode, bool suppressIfCallback, Action core)
	{
		if (mode == PlayStoryMode.Callback)
		{
			bool flag = QTEPlayStoryAfterRealEnd.TryScheduleOnCurrentStoryRealEnd(AzurWorld.StoryMgr, core);
			if (suppressIfCallback)
			{
				QTEBehaviour.SetSuppressSubsequent(flag);
			}
			if (!flag)
			{
				core();
			}
		}
		else
		{
			core();
		}
	}

	private static void ExecutePlayStory(QTELogicItem item)
	{
		StoryManager storyMgr = AzurWorld.StoryMgr;
		if (item.storyId <= 0 || storyMgr == null)
		{
			return;
		}
		int storyId = item.storyId;
		if (item.playMode == PlayStoryMode.Callback)
		{
			bool flag = QTEPlayStoryAfterRealEnd.TrySchedulePlayStoryOnCurrentStoryRealEnd(storyMgr, storyId);
			QTEBehaviour.SetSuppressSubsequent(flag);
			if (!flag)
			{
				storyMgr.PlayStory(storyId, null, isContinuous: false, null, null, null, null, ignoreCheckRepeat: true);
			}
		}
		else
		{
			StopCurrentStoryThenPlayStoryAfterRealEnd(storyId);
		}
	}

	private static void StopCurrentStoryThenPlayStoryAfterRealEnd(int nextStoryId)
	{
		StoryManager storyMgr = AzurWorld.StoryMgr;
		if (storyMgr != null)
		{
			if (!QTEPlayStoryAfterRealEnd.TrySchedulePlayStoryOnCurrentStoryRealEnd(storyMgr, nextStoryId))
			{
				storyMgr.PlayStory(nextStoryId, null, isContinuous: false, null, null, null, null, ignoreCheckRepeat: true);
			}
			else
			{
				storyMgr.Stop();
			}
		}
	}

	private static void ExecuteBattleVictory(QTELogicItem item)
	{
		if (item.playMode == PlayStoryMode.Callback)
		{
			StoryManager storyMgr = AzurWorld.StoryMgr;
			bool flag = QTEPlayStoryAfterRealEnd.TryScheduleOnCurrentStoryRealEnd(storyMgr, DispatchVictory);
			QTEBehaviour.SetSuppressSubsequent(flag);
			if (!flag)
			{
				storyMgr?.Stop();
				DispatchVictory();
			}
		}
		else
		{
			AzurWorld.StoryMgr?.Stop();
			EventAdapter<EWorldEvent>.instance?.Dispatch(EWorldEvent.OnQTEBattleVictory, VarList.Get());
		}
		static void DispatchVictory()
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnQTEBattleVictory, VarList.Get());
		}
	}

	private static void ExecuteBattleFailure(QTELogicItem item)
	{
		RunWithPlayMode(item.playMode, suppressIfCallback: true, () =>
		{
			DispatchBattleFailure(item);
		});
	}

	private static void DispatchBattleFailure(QTELogicItem item)
	{
		VarList varList = VarList.Get();
		varList.AddInt((int)item.failureSubType);
		varList.AddInt(item.replayStoryId);
		varList.AddInt((int)item.playMode);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnQTEBattleFailure, varList);
	}

	private static void ExecuteInvalidateSpeedTrack(QTELogicItem item)
	{
		int speedTrackId = item.speedTrackId;
		if (EventAdapter<EStoryEvent>.instance != null)
		{
			StoryFragment fragment = AzurWorld.StoryMgr?.Section?.CurrentFragment;
			StoryTimeScaleManager.RecordInvalidated(speedTrackId, fragment);
			VarList varList = VarList.Get();
			varList.AddInt(speedTrackId);
			EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.InvalidateSpeedTrack, varList);
		}
	}

	private static void ExecuteBroadcast(QTELogicItem item)
	{
		if (EventAdapter<EStoryEvent>.instance == null)
		{
			return;
		}
		string target = item.broadcastTarget ?? string.Empty;
		int indexOrId = item.broadcastIndexOrId;
		int eventType = (int)item.broadcastEventType;
		int intParam = item.broadcastIntParam;
		float floatParam = item.broadcastFloatParam;
		bool boolParam = item.broadcastBoolParam;
		string stringParam = item.broadcastStringParam ?? string.Empty;
		if (item.broadcastEventType == QTEBroadcastEventType.QTEStoryEnd)
		{
			StoryPlayParam storyPlayParam = AzurWorld.StoryMgr?.controller?.playParam;
			if (storyPlayParam != null)
			{
				QTEPlayStoryAfterRealEnd.EnqueueDeferredQteStoryEndBroadcast(storyPlayParam, () =>
				{
					DispatchQteLogicBroadcastSnapshot(target, indexOrId, eventType, intParam, floatParam, boolParam, stringParam);
				});
				QTEPlayStoryAfterRealEnd.TryScheduleDeferredQteStoryEndOnCurrentStoryRealEnd(AzurWorld.StoryMgr);
				return;
			}
		}
		DispatchQteLogicBroadcastSnapshot(target, indexOrId, eventType, intParam, floatParam, boolParam, stringParam);
	}

	private static void DispatchQteLogicBroadcastSnapshot(string target, int indexOrId, int eventType, int intParam, float floatParam, bool boolParam, string stringParam)
	{
		if (EventAdapter<EStoryEvent>.instance != null)
		{
			VarList varList = VarList.Get();
			varList.AddString(target);
			varList.AddInt(indexOrId);
			varList.AddInt(eventType);
			varList.AddInt(intParam);
			varList.AddFloat(floatParam);
			varList.AddBool(boolParam);
			varList.AddString(stringParam ?? string.Empty);
			EventAdapter<EStoryEvent>.instance.Dispatch(EStoryEvent.QTELogicBroadcast, varList);
		}
	}
}
