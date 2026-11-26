using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.DormProcess;

public class DormProcessWaitFlowPlayStoryHandler : DormProcessBaseHandler
{
	public struct PlayStoryData
	{
		public string storyId;

		public Action<DormProcessReturnParam> playBeginCallback;

		public Action<DormProcessReturnParam> playEndCallback;

		public Action<DormProcessReturnParam> loadCompleteCallback;

		public bool isContinuous;

		public DormProcessCallPlayParam playParam;
	}

	private Stack<PlayStoryData> m_StoryIdS;

	private PlayStoryData m_CurPlayStoryData;

	private bool m_isWaitPlay;

	protected override void OnCreate()
	{
		m_StoryIdS = new Stack<PlayStoryData>();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
	}

	protected override void OnDispose()
	{
		m_StoryIdS.Clear();
		m_CurPlayStoryData = default;
		m_isWaitPlay = false;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	public void PlayStory(string storyId, bool isContinuous = false, Action<DormProcessReturnParam> loadCompleteCb = null, Action<DormProcessReturnParam> playBeginCallback = null, Action<DormProcessReturnParam> playEndCallback = null, DormProcessCallPlayParam playParam = null)
	{
		if (GameFlow.inLoading || EntityManager.ControllingEntity == null || !EntityManager.ControllingEntity.IsValid())
		{
			m_isWaitPlay = true;
			PlayStoryData playStoryData = new PlayStoryData
			{
				storyId = storyId,
				playBeginCallback = playBeginCallback,
				playEndCallback = playEndCallback,
				loadCompleteCallback = loadCompleteCb,
				isContinuous = isContinuous,
				playParam = playParam
			};
			m_StoryIdS.Push(playStoryData);
		}
		else
		{
			PlayStoryInternal(storyId, isContinuous, loadCompleteCb, playBeginCallback, playEndCallback, playParam);
		}
	}

	private void PlayStoryInternal(string storyId, bool isContinuous = false, Action<DormProcessReturnParam> loadCompleteCb = null, Action<DormProcessReturnParam> playBeginCallback = null, Action<DormProcessReturnParam> playEndCallback = null, DormProcessCallPlayParam playParam = null)
	{
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(int.Parse(storyId));
		if (!(data == null))
		{
			_ = data.storyType;
			_ = 2;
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
		if (GetStoryCache())
		{
			PlayStoryData curPlayStoryData = GetCurPlayStoryData();
			TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(int.Parse(curPlayStoryData.storyId));
			if (data == null || data.inBlack <= 0)
			{
				m_StoryIdS.Push(curPlayStoryData);
				m_isWaitPlay = false;
			}
			else
			{
				PlayStoryInternal(curPlayStoryData.storyId, curPlayStoryData.isContinuous, curPlayStoryData.loadCompleteCallback, PlayStoryBegin, curPlayStoryData.playEndCallback, curPlayStoryData.playParam);
			}
		}
	}

	private void PlayStoryToStack()
	{
		if (GetStoryCache())
		{
			PlayStoryData curPlayStoryData = GetCurPlayStoryData();
			PlayStoryInternal(curPlayStoryData.storyId, curPlayStoryData.isContinuous, curPlayStoryData.loadCompleteCallback, PlayStoryBegin, curPlayStoryData.playEndCallback, curPlayStoryData.playParam);
		}
	}

	private void PlayStoryBegin(DormProcessReturnParam param)
	{
		m_isWaitPlay = false;
		m_CurPlayStoryData.playBeginCallback?.Invoke(param);
		PlayStory();
	}

	private void PlayStory()
	{
		if (GetStoryCache())
		{
			PlayStoryData curPlayStoryData = GetCurPlayStoryData();
			PlayStoryInternal(curPlayStoryData.storyId, curPlayStoryData.isContinuous, curPlayStoryData.loadCompleteCallback, curPlayStoryData.playBeginCallback, curPlayStoryData.playEndCallback, curPlayStoryData.playParam);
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

	public bool IsWaitPlayStory()
	{
		return m_isWaitPlay;
	}
}
