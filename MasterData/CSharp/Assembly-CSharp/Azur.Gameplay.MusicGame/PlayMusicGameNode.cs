using Azur.Gameplay.Core;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

[Name("音乐节奏游戏", 0)]
[Category("世界/玩法")]
[Description("音乐节奏游戏 启动!")]
public class PlayMusicGameNode : WorldFlowNode
{
	private ValueInput<string> m_TrackName;

	private ValueInput<string> m_MusicName;

	private FlowOutput m_TrackStart;

	private FlowOutput m_TrackPause;

	private FlowOutput m_TrackResume;

	private FlowOutput m_TrackStop;

	private FlowOutput m_AllNoteComplete;

	private FlowOutput m_ComboStart;

	private FlowOutput m_ComboInterrupt;

	private FlowOutput m_ComboReachCertainAmount;

	private FlowOutput m_FeverTimeStart;

	private FlowOutput m_ResultUIOpen;

	private FlowOutput m_GameInterrupted;

	private FlowOutput m_MusicGameEnd;

	private FlowOutput m_MusicGameRestart;

	private FlowOutput m_WholeGameCompleted;

	private FlowOutput m_UIOpened;

	protected override void RegisterPorts()
	{
		AddFlowInput("Start", StartGame);
		AddFlowInput("Interrupt", InterruptGame);
		m_TrackName = AddValueInput<string>("谱面名");
		m_MusicName = AddValueInput<string>("音乐名");
		m_TrackStart = AddFlowOutput("轨道开始");
		AddValueOutput("当前谱面BPM", GetCurrentTrackBPM);
		m_TrackPause = AddFlowOutput("轨道暂停");
		m_TrackResume = AddFlowOutput("轨道继续");
		m_TrackStop = AddFlowOutput("轨道结束");
		m_AllNoteComplete = AddFlowOutput("所有音符完成");
		m_ComboStart = AddFlowOutput("COMBO: 连段开始");
		m_ComboInterrupt = AddFlowOutput("COMBO: 连段中断");
		m_ComboReachCertainAmount = AddFlowOutput("COMBO: 连段达到指定数量");
		m_FeverTimeStart = AddFlowOutput("FeverTime开始");
		m_ResultUIOpen = AddFlowOutput("结算UI打开");
		m_GameInterrupted = AddFlowOutput("游戏中断");
		m_MusicGameEnd = AddFlowOutput("游戏结束");
		m_MusicGameRestart = AddFlowOutput("游戏重开");
		m_WholeGameCompleted = AddFlowOutput("完全结束");
		m_UIOpened = AddFlowOutput("UIOpened");
		AddValueOutput("得分百分比(*10000)", GetScorePercentage);
		AddValueOutput("历史最大得分百分比(*10000)", GetHistoryMaxScorePercentage);
		AddValueOutput("得分评价", GetScoreRate);
	}

	private void StartGame(Flow flow)
	{
		if (string.IsNullOrEmpty(m_TrackName.value) || string.IsNullOrEmpty(m_MusicName.value))
		{
			status = Status.Failure;
			m_WholeGameCompleted.Call(default);
			MJLog.LogError("音乐节奏游戏启动失败: 谱面名或音乐名为空");
		}
		else
		{
			RegisterEvents();
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			AzurWorld.MusicGameMgr.StartMusicGame(m_TrackName.value, m_MusicName.value, playableUnit?.id ?? 0, OnUIOpened);
			status = Status.Running;
		}
	}

	private void OnUIOpened(bool success)
	{
		if (success && flowGraph != null && flowGraph.isRunning)
		{
			m_UIOpened.Call(Flow.New);
		}
	}

	private void InterruptGame(Flow flow)
	{
		AzurWorld.MusicGameMgr.ExitMusicGame();
		status = Status.Failure;
		m_GameInterrupted.Call(default);
	}

	private int GetScorePercentage()
	{
		return (int)(AzurWorld.MusicGameMgr.GetCurrentScorePercentage() * 10000f);
	}

	private int GetHistoryMaxScorePercentage()
	{
		float currentMaxScorePercentage = AzurWorld.MusicGameMgr.GetCurrentMaxScorePercentage();
		float historyHighestPercentage = AzurWorld.MusicGameMgr.GetHistoryHighestPercentage();
		int a = (int)(currentMaxScorePercentage * 10000f);
		int b = (int)(historyHighestPercentage * 10000f);
		return Mathf.Max(a, b);
	}

	private EMusicGameScoreRate GetScoreRate()
	{
		float currentScorePercentage = AzurWorld.MusicGameMgr.GetCurrentScorePercentage();
		return AzurWorld.MusicGameMgr.GetScoreRate(currentScorePercentage);
	}

	private void OnTrackStart(EMusicGameEvents eventName, VarList args)
	{
		m_TrackStart.Call(default);
	}

	private void OnTrackPause(EMusicGameEvents eventName, VarList args)
	{
		m_TrackPause.Call(default);
	}

	private void OnTrackResume(EMusicGameEvents eventName, VarList args)
	{
		m_TrackResume.Call(default);
	}

	private void OnTrackStop(EMusicGameEvents eventName, VarList args)
	{
		m_TrackStop.Call(default);
	}

	private void OnMusicGameEnd(EMusicGameEvents eventName, VarList args)
	{
		status = Status.Running;
		m_MusicGameEnd.Call(default);
	}

	private void OnMusicGameRestart(EMusicGameEvents eventName, VarList args)
	{
		status = Status.Running;
		m_MusicGameRestart.Call(default);
	}

	private void OnGameInterrupted(EMusicGameEvents eventName, VarList args)
	{
		DeregisterEvents();
		status = Status.Failure;
		m_TrackStop.Call(default);
		m_GameInterrupted.Call(default);
	}

	private void OnGameCompleted(EMusicGameEvents eventName, VarList args)
	{
		DeregisterEvents();
		status = Status.Success;
		m_WholeGameCompleted.Call(default);
	}

	private void OnComboStart(EMusicGameEvents eventName, VarList args)
	{
		m_ComboStart.Call(default);
	}

	private void OnComboInterrupt(EMusicGameEvents eventName, VarList args)
	{
		m_ComboInterrupt.Call(default);
	}

	private void OnComboReachCertainAmount(EMusicGameEvents eventName, VarList args)
	{
		m_ComboReachCertainAmount.Call(default);
	}

	private void OnAllNoteComplete(EMusicGameEvents eventName, VarList args)
	{
		m_AllNoteComplete.Call(default);
	}

	private void OnFeverTimeStart(EMusicGameEvents eventName, VarList args)
	{
		m_FeverTimeStart.Call(default);
	}

	private void OnResultUIOpen(EMusicGameEvents eventName, VarList args)
	{
		m_ResultUIOpen.Call(default);
	}

	private float GetCurrentTrackBPM()
	{
		return AzurWorld.MusicGameMgr.GetCurrentTrackBPM();
	}

	private void RegisterEvents()
	{
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.TrackStart, OnTrackStart);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.TrackPause, OnTrackPause);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.TrackResume, OnTrackResume);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.TrackStop, OnTrackStop);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.GameEnd, OnMusicGameEnd);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.GameRestart, OnMusicGameRestart);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.GameInterrupted, OnGameInterrupted);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.WholeCompleted, OnGameCompleted);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.AllNoteComplete, OnAllNoteComplete);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.FeverTimeStart, OnFeverTimeStart);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.ResultUIOpen, OnResultUIOpen);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.ComboStart, OnComboStart);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.ComboInterrupted, OnComboInterrupt);
		AzurWorld.MusicGameMgr.RegisterEvent(EMusicGameEvents.ComboReachCertainAmount, OnComboReachCertainAmount);
	}

	private void DeregisterEvents()
	{
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.TrackStart, OnTrackStart);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.TrackPause, OnTrackPause);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.TrackResume, OnTrackResume);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.TrackStop, OnTrackStop);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.GameEnd, OnMusicGameEnd);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.GameRestart, OnMusicGameRestart);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.GameInterrupted, OnGameInterrupted);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.WholeCompleted, OnGameCompleted);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.AllNoteComplete, OnAllNoteComplete);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.FeverTimeStart, OnFeverTimeStart);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.ResultUIOpen, OnResultUIOpen);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.ComboStart, OnComboStart);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.ComboInterrupted, OnComboInterrupt);
		AzurWorld.MusicGameMgr.DeregisterEvent(EMusicGameEvents.ComboReachCertainAmount, OnComboReachCertainAmount);
	}
}
