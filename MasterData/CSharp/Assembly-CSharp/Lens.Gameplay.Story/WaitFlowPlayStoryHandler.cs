using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.InsertionDialogue;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Story;

public class WaitFlowPlayStoryHandler : StoryBaseHandler
{
	public struct PlayStoryData
	{
		public string storyId;

		public Action<StoryReturnParam> playBeginCallback;

		public Action<StoryReturnParam> playEndCallback;

		public Action<StoryReturnParam> loadCompleteCallback;

		public bool isContinuous;

		public StoryCallPlayParam playParam;

		public Action<bool> storyStartCallback;

		public Func<bool> canStartCallback;
	}

	private Stack<PlayStoryData> m_StoryIdS;

	private PlayStoryData m_CurPlayStoryData;

	private int m_FlowStoryRequestId;

	private bool m_isWaitPlay;

	protected override void OnCreate()
	{
		m_StoryIdS = new Stack<PlayStoryData>();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnFlowOver);
	}

	protected override void OnDispose()
	{
		m_FlowStoryRequestId++;
		while (m_StoryIdS.Count > 0)
		{
			m_StoryIdS.Pop().storyStartCallback?.Invoke(obj: false);
		}
		m_CurPlayStoryData.storyStartCallback?.Invoke(obj: false);
		m_StoryIdS.Clear();
		m_CurPlayStoryData = default;
		m_isWaitPlay = false;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnFlowOver);
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	public void PlayStory(string storyId, bool isContinuous = false, Action<StoryReturnParam> loadCompleteCb = null, Action<StoryReturnParam> playBeginCallback = null, Action<StoryReturnParam> playEndCallback = null, StoryCallPlayParam playParam = null, Action<bool> storyStartCallback = null, Func<bool> canStartCallback = null)
	{
		storyStartCallback = CreateOnceStoryStartCallback(storyStartCallback);
		if (canStartCallback != null && !canStartCallback())
		{
			storyStartCallback?.Invoke(obj: false);
		}
		else if (GameFlow.inLoading || EntityManager.ControllingEntity == null || !EntityManager.ControllingEntity.IsValid())
		{
			m_isWaitPlay = true;
			if (playParam == null)
			{
				playParam = new StoryCallPlayParam();
			}
			playParam.isStartMaskFadeIn = false;
			PlayStoryData playStoryData = new PlayStoryData
			{
				storyId = storyId,
				playBeginCallback = playBeginCallback,
				playEndCallback = playEndCallback,
				loadCompleteCallback = loadCompleteCb,
				isContinuous = isContinuous,
				playParam = playParam,
				storyStartCallback = storyStartCallback,
				canStartCallback = canStartCallback
			};
			m_StoryIdS.Push(playStoryData);
		}
		else
		{
			PlayStoryInternal(storyId, isContinuous, loadCompleteCb, playBeginCallback, playEndCallback, playParam, storyStartCallback, canStartCallback);
		}
	}

	private static Action<bool> CreateOnceStoryStartCallback(Action<bool> callback)
	{
		if (callback == null)
		{
			return null;
		}
		bool notified = false;
		return (bool started) =>
		{
			if (!notified)
			{
				notified = true;
				callback(started);
			}
		};
	}

	private void PlayStoryInternal(string storyId, bool isContinuous = false, Action<StoryReturnParam> loadCompleteCb = null, Action<StoryReturnParam> playBeginCallback = null, Action<StoryReturnParam> playEndCallback = null, StoryCallPlayParam playParam = null, Action<bool> storyStartCallback = null, Func<bool> canStartCallback = null)
	{
		if (canStartCallback != null && !canStartCallback())
		{
			storyStartCallback?.Invoke(obj: false);
			return;
		}
		if (!int.TryParse(storyId, out var result))
		{
			MJLog.LogError("[PlayStoryTask] 剧情 ID 无效：{0}", storyId, ELogModule.Task);
			storyStartCallback?.Invoke(obj: false);
			return;
		}
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(result);
		if (data == null || data.rowOffset <= 0)
		{
			MJLog.LogError("[PlayStoryTask] 剧情配置不存在：{0}", storyId, ELogModule.Task);
			storyStartCallback?.Invoke(obj: false);
		}
		else if (data.storyType != 2 || !InsertionDialogueHelper.PlayStoryLeftInsertionDialogue(result, (bool isOver, StoryRealEndCallbackParam param) =>
		{
			playEndCallback?.Invoke(param.endParam);
		}, loadCompleteCb, playBeginCallback))
		{
			AzurWorld.StoryMgr.PlayStory(int.Parse(storyId), (bool isOver, StoryRealEndCallbackParam param) =>
			{
				playEndCallback?.Invoke(param.endParam);
			}, isContinuous, loadCompleteCb, playBeginCallback, null, playParam, ignoreCheckRepeat: false, storyStartCallback, canStartCallback);
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		if (!GameFlow.inLoading)
		{
			PlayStoryToStack();
		}
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		if (!GameFlow.inLoading && EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.IsValid())
		{
			PlayStoryToStack();
		}
	}

	public void OutPlayStoryToStack()
	{
		if (!TryGetNextPlayableStoryData(out var data))
		{
			return;
		}
		if (!int.TryParse(data.storyId, out var result))
		{
			StartPendingFlowStory(data);
			return;
		}
		TDStory data2 = TDBaseTable<TDStoryTable, TDStory, int>.GetData(result);
		if (data2 == null || data2.rowOffset <= 0)
		{
			StartPendingFlowStory(data);
		}
		else if (data2.inBlack <= 0)
		{
			m_StoryIdS.Push(data);
			m_isWaitPlay = false;
		}
		else
		{
			StartPendingFlowStory(data);
		}
	}

	private void PlayStoryToStack()
	{
		if (TryGetNextPlayableStoryData(out var data))
		{
			StartPendingFlowStory(data);
		}
	}

	private void StartPendingFlowStory(PlayStoryData data)
	{
		int requestId = ++m_FlowStoryRequestId;
		Action<bool> storyStartCallback = CreateOnceStoryStartCallback((bool started) =>
		{
			if (!started && requestId == m_FlowStoryRequestId)
			{
				m_CurPlayStoryData = default;
				PlayStoryToStack();
			}
			data.storyStartCallback?.Invoke(started);
		});
		PlayStoryInternal(data.storyId, data.isContinuous, data.loadCompleteCallback, PlayStoryBegin, data.playEndCallback, data.playParam, storyStartCallback, data.canStartCallback);
	}

	private void PlayStoryBegin(StoryReturnParam param)
	{
		m_isWaitPlay = false;
		m_CurPlayStoryData.playBeginCallback?.Invoke(param);
		PlayStory();
	}

	private void PlayStory()
	{
		if (TryGetNextPlayableStoryData(out var data))
		{
			PlayStoryInternal(data.storyId, data.isContinuous, data.loadCompleteCallback, data.playBeginCallback, data.playEndCallback, data.playParam, data.storyStartCallback, data.canStartCallback);
			m_CurPlayStoryData = default;
		}
	}

	public PlayStoryData GetCurPlayStoryData()
	{
		if (m_StoryIdS.Count > 0)
		{
			m_CurPlayStoryData = m_StoryIdS.Pop();
		}
		else
		{
			m_CurPlayStoryData = default;
		}
		return m_CurPlayStoryData;
	}

	private bool GetStoryCache()
	{
		return m_StoryIdS.Count > 0;
	}

	private bool TryGetNextPlayableStoryData(out PlayStoryData data)
	{
		while (GetStoryCache())
		{
			data = GetCurPlayStoryData();
			Func<bool> canStartCallback = data.canStartCallback;
			if (canStartCallback == null || canStartCallback())
			{
				return true;
			}
			data.storyStartCallback?.Invoke(obj: false);
			m_CurPlayStoryData = default;
		}
		data = default;
		m_isWaitPlay = false;
		return false;
	}

	public bool IsWaitPlayStory()
	{
		return m_isWaitPlay;
	}
}
