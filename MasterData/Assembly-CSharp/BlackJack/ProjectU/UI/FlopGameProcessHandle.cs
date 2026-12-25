using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameProcessHandle
{
	private FlopGameUITask m_belongTask;

	private Action<TearlessGateGridInfo> m_actionOnEnd;

	private List<FlopGameAction> m_cachedProcessList = new List<FlopGameAction>();

	private int m_curIndex;

	private bool m_isRunning;

	private int m_initParameter;

	private TearlessGateGridInfo m_curGridInfo;

	public bool IsRunning
	{
		get
		{
			if (m_isRunning)
			{
				return m_cachedProcessList.Count == 0;
			}
			return false;
		}
	}

	public void Init(FlopGameUITask p1)
	{
		m_belongTask = p1;
		m_curGridInfo = null;
		m_isRunning = false;
		m_curIndex = 0;
		m_actionOnEnd = null;
		m_cachedProcessList.Clear();
	}

	public void StartEvent(TearlessGateGridInfo p1, Action<TearlessGateGridInfo> p2, int p3 = int.MinValue, bool p4 = false)
	{
		SetEventGrid(p1, p2, p3);
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1.EventId);
		if (configDataTearlessGateEventInfo == null)
		{
			Debug.LogError("in conf error!!!");
		}
		else if (configDataTearlessGateEventInfo.PreDialogId != 0 && p1.GridState != TearlessGateGridState.WaitForComplete && !p4)
		{
			DialogUITask.StartDialogUITask(configDataTearlessGateEventInfo.PreDialogId, DialogCallType.Normal, (int num) =>
			{
				StartEventInternal();
			}, p4: true);
		}
		else
		{
			StartEventInternal();
		}
	}

	public void StartBattleAction(TearlessGateGridInfo p1, Action<TearlessGateGridInfo> p2 = null, List<int> p3 = null)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1.EventId);
		if (configDataTearlessGateEventInfo == null)
		{
			Debug.LogError("in conf error!!!");
			return;
		}
		SetEventGrid(p1, p2);
		if (configDataTearlessGateEventInfo.PreDialogId != 0 && !m_belongTask.GameContext.m_flopGameSkip)
		{
			DialogUITask.StartDialogUITask(configDataTearlessGateEventInfo.PreDialogId, DialogCallType.Normal, (int num) =>
			{
				StartBattleActionInternal(p1.Pos, p3);
			}, p4: true);
		}
		else
		{
			StartBattleActionInternal(p1.Pos, p3);
		}
	}

	private void SetEventGrid(TearlessGateGridInfo p1, Action<TearlessGateGridInfo> p2, int p3 = int.MinValue)
	{
		m_curGridInfo = p1;
		m_actionOnEnd = p2;
		m_initParameter = p3;
		m_curIndex = 0;
		m_cachedProcessList.Clear();
	}

	public void StartResultAction(TearlessGateGridInfo p1, int p2, List<TearlessGateResultInfo> p3, Action<TearlessGateGridInfo> p4)
	{
		SetEventGrid(p1, p4);
		foreach (TearlessGateResultInfo item in p3)
		{
			FlopGameAction flopGameAction = FlopGameProcessFactory.CreateActionByResultType(item.ResultType);
			if (flopGameAction == null)
			{
				Debug.LogError("result action is null");
			}
			else if (item.ResultType != TearlessGateResultType.Dialog || !LocalUserConfig.Instance.Data.m_flopSkipDialgue)
			{
				flopGameAction.SetParam("TearlessGateResultInfo", item);
				flopGameAction.SetParam("TearlessGateGridInfo", p1);
				flopGameAction.SetParam("ItemId", p2);
				m_cachedProcessList.Add(flopGameAction);
			}
		}
		m_isRunning = true;
		StartAction();
	}

	public void StartFaBaoResultAction(TearlessGateGridInfo p1, ConfigDataTearlessGateFaBaoFacultyInfo p2, List<TearlessGateResultInfo> p3, Action<TearlessGateGridInfo> p4)
	{
		m_curGridInfo = p1;
		m_actionOnEnd = p4;
		m_curIndex = 0;
		m_cachedProcessList.Clear();
		FlopGameFaBaoCutInAction flopGameFaBaoCutInAction = FlopGameProcessFactory.CreateFaBaoCutInAction();
		flopGameFaBaoCutInAction.SetParam("ConfigDataTearlessGateFaBaoFacultyInfo", p2);
		m_cachedProcessList.Add(flopGameFaBaoCutInAction);
		foreach (TearlessGateResultInfo item in p3)
		{
			FlopGameAction flopGameAction = FlopGameProcessFactory.CreateActionByResultType(item.ResultType);
			if (flopGameAction == null)
			{
				Debug.LogError("damage action is null");
				continue;
			}
			flopGameAction.SetParam("TearlessGateResultInfo", item);
			flopGameAction.SetParam("TearlessGateGridInfo", p1);
			flopGameAction.SetParam("ConfigDataTearlessGateFaBaoFacultyInfo", p2);
			m_cachedProcessList.Add(flopGameAction);
		}
		m_isRunning = true;
		StartAction();
	}

	public void Stop()
	{
		m_isRunning = false;
		m_curIndex = 0;
		m_curGridInfo = null;
		m_actionOnEnd = null;
		m_cachedProcessList.Clear();
	}

	public void Tick(float p1)
	{
		if (m_isRunning)
		{
			if (m_cachedProcessList.Count == 0)
			{
				m_isRunning = false;
			}
			if (m_cachedProcessList.Count > 0 && m_curIndex < m_cachedProcessList.Count)
			{
				m_cachedProcessList.get_Item(m_curIndex).Tick(p1);
			}
		}
	}

	private void StartEventInternal()
	{
		if (m_curGridInfo.GridType == TearlessGateGridType.Choose)
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(m_curGridInfo.EventId);
			int p = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventInfo(configDataTearlessGateEventInfo.Param1).ChooseEffectList.get_Item(m_initParameter);
			ConfigDataTearlessGateChooseEventEffectInfo configDataTearlessGateChooseEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventEffectInfo(p);
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(configDataTearlessGateChooseEventEffectInfo.P1);
			if (configDataTearlessGateEventInfo2 != null && configDataTearlessGateEventInfo2.EventType == TearlessGateEventType.TearlessGateEventType_Battle && m_curGridInfo.GridState != TearlessGateGridState.WaitForComplete)
			{
				StartBattleActionInternal(m_curGridInfo.Pos, null);
			}
			else
			{
				FlopGameUtils.StartEventNetTask(m_curGridInfo, m_initParameter, StartEventActionInternal);
			}
		}
		else
		{
			FlopGameUtils.StartEventNetTask(m_curGridInfo, m_initParameter, StartEventActionInternal);
		}
	}

	private void StartEventActionInternal(Grid2D p1, TearlessGateGridType p2, int p3, List<TearlessGateResultInfo> p4, int p5)
	{
		m_curGridInfo = GameStaticVar.gamePlayer._0024Bde(p1);
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p3);
		int num = 0;
		m_cachedProcessList.Clear();
		foreach (TearlessGateResultInfo item in p4)
		{
			if (item.ResultType != TearlessGateResultType.Dialog || !LocalUserConfig.Instance.Data.m_flopSkipDialgue)
			{
				num++;
				FlopGameAction flopGameAction = FlopGameProcessFactory.CreateActionByResultType(item.ResultType);
				if (flopGameAction == null)
				{
					Debug.LogError("in OnEventCompleteAction, gridType is " + p2);
					continue;
				}
				flopGameAction.SetParam("TearlessGateGridInfo", m_curGridInfo);
				flopGameAction.SetParam("EventConf", configDataTearlessGateEventInfo);
				flopGameAction.SetParam("TearlessGateResultInfo", item);
				flopGameAction.SetParam("IsLast", num == p4.Count);
				m_cachedProcessList.Add(flopGameAction);
			}
		}
		if (!m_belongTask.GameContext.m_flopGameSkip)
		{
			AddPostDialogueId(p3);
		}
		m_isRunning = true;
		StartAction();
	}

	private void StartBattleActionInternal(Grid2D p1, List<int> p2)
	{
		FlopGameAction flopGameAction = FlopGameProcessFactory.CreateActionByType(TearlessGateGridType.Battle);
		if (flopGameAction == null)
		{
			Debug.LogError("in OnEventCompleteAction, gridType is " + TearlessGateGridType.Battle);
			return;
		}
		m_curGridInfo = GameStaticVar.gamePlayer._0024Bde(p1);
		flopGameAction.SetParam("TearlessGateGridInfo", m_curGridInfo);
		flopGameAction.SetParam("ItemIds", p2);
		flopGameAction.SetParam("Index", m_initParameter);
		m_cachedProcessList.Add(flopGameAction);
		m_isRunning = true;
		StartAction();
	}

	private void AddPostDialogueId(int p1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1);
		if (configDataTearlessGateEventInfo != null && configDataTearlessGateEventInfo.PostDialogId != 0)
		{
			FlopGameDialogueAfterAction item = FlopGameProcessFactory.CreateDialogueAfterAction();
			m_cachedProcessList.Add(item);
		}
	}

	private void StartAction()
	{
		if (m_curIndex >= m_cachedProcessList.Count)
		{
			Debug.LogError("in FlopGame, m_curIndex is over range" + m_curIndex);
			Stop();
			return;
		}
		FlopGameAction flopGameAction = m_cachedProcessList.get_Item(m_curIndex);
		if (flopGameAction is FlopGamePerfectRevealAction)
		{
			Debug.LogWarning("StartAction FlopGamePerfectRevealAction ： " + m_curIndex);
		}
		if (flopGameAction == null)
		{
			Debug.LogError("in FlopGame, Action is null ~~");
			Stop();
		}
		else
		{
			flopGameAction.Start(OnActionEnd);
		}
	}

	private void OnActionEnd()
	{
		m_curIndex++;
		Debug.LogWarning("  OnActionEnd  is " + m_curIndex);
		if (m_curIndex >= m_cachedProcessList.Count)
		{
			Debug.LogWarning("Process end");
			Action<TearlessGateGridInfo> actionOnEnd = m_actionOnEnd;
			Stop();
			actionOnEnd?.Invoke(m_curGridInfo);
		}
		else
		{
			StartAction();
		}
	}
}
