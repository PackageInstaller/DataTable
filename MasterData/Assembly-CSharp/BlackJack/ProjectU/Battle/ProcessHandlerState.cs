using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public abstract class ProcessHandlerState : BattleStateBase
{
	public enum EPauseId
	{
		Main,
		BattleMenu
	}

	private ProcessHandler m_processHandler;

	private List<ActionProcess> m_processList = new List<ActionProcess>();

	private List<int> m_pauseList = new List<int>();

	private bool m_isPaused;

	public ProcessHandler processHandler => m_processHandler;

	public override bool isBusy
	{
		get
		{
			if (!base.isBusy)
			{
				if (m_processHandler != null)
				{
					return m_processHandler.isStart;
				}
				return false;
			}
			return true;
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		Singleton<EventManager>.Instance._0024wob(EventID.BattleStateLogRunningProcess, OnLogRunningProcess);
	}

	protected override void OnUninit()
	{
		base.OnUninit();
		m_processList.Clear();
		Singleton<EventManager>.Instance._0024Yob(EventID.BattleStateLogRunningProcess, OnLogRunningProcess);
		if (m_processHandler != null)
		{
			m_processHandler.Clear();
			m_processHandler = null;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		m_processList.Clear();
		if (m_processHandler != null)
		{
			m_processHandler.Clear();
			m_processHandler = null;
		}
	}

	protected override void OnSetBattle()
	{
		base.OnSetBattle();
		m_processHandler = new ProcessHandler(m_battleInstance);
		Pause(EPauseId.Main);
	}

	protected override void OnLoadEnd()
	{
		base.OnLoadEnd();
		Resume(EPauseId.Main);
	}

	protected override void OnTick(float p1)
	{
		base.OnTick(p1);
		if (m_processList.Count > 0 && !m_isPaused)
		{
			RemoveReviveDeadProcess(m_processList);
			for (int i = 0; i < m_processList.Count; i++)
			{
				m_processHandler.HandleProcess(m_processList.get_Item(i));
			}
			m_processHandler.HandleEnd();
			m_processList.Clear();
		}
		if (m_processHandler != null)
		{
			m_processHandler.Update(p1);
		}
	}

	private void OnLogRunningProcess()
	{
		if (m_processHandler != null)
		{
			m_processHandler.LogRunningProcess();
		}
	}

	public void HandleProcessList(List<ActionProcess> p1)
	{
		if (m_processHandler == null)
		{
			Debug.LogError("ProcessHandler还没有初始化");
		}
		else
		{
			m_processList.AddRange(p1);
		}
	}

	public void AddEndClip(ProcessClip p1)
	{
		if (m_processHandler == null)
		{
			Debug.LogError("ProcessHandler还没有初始化");
		}
		else if (m_processHandler.isStart)
		{
			m_processHandler.AddEndClip(p1);
		}
		else
		{
			m_processHandler.Start(p1);
		}
	}

	public void StartProcessClip(ProcessClip p1)
	{
		if (m_processHandler == null)
		{
			Debug.LogError("ProcessHandler还没有初始化");
		}
		else
		{
			m_processHandler.Start(p1);
		}
	}

	private void RemoveReviveDeadProcess(List<ActionProcess> p1)
	{
		List<int> list = new List<int>();
		for (int num = p1.Count - 1; num >= 0; num--)
		{
			if (p1.get_Item(num) is ActionProcessRevive actionProcessRevive)
			{
				list.Add(actionProcessRevive.m_owner._0024wgC());
				m_battleInstance._0024YWA(actionProcessRevive);
				p1.RemoveAt(num);
			}
			if (p1.get_Item(num) is ActionProcessDead { m_finalDead: false } actionProcessDead && list.Contains(actionProcessDead.m_owner._0024wgC()))
			{
				m_battleInstance._0024YWA(actionProcessDead);
				p1.RemoveAt(num);
			}
		}
	}

	public void TryClearClip()
	{
		if (m_processHandler == null)
		{
			return;
		}
		m_processList.Clear();
		if (m_processHandler.curAdapter is WrapProcessAdapter && m_processHandler.curAdapter is SceneActionProcessAdapter sceneActionProcessAdapter)
		{
			foreach (ProcessAdapter child in sceneActionProcessAdapter.childList)
			{
				if (child is WrapProcessAdapter { openType: not ProcessType.ProcessType_SummonGroupStart })
				{
					return;
				}
			}
		}
		m_processHandler.Clear();
	}

	public void Pause(EPauseId p1)
	{
		if (m_pauseList.Count == 0)
		{
			m_isPaused = true;
			m_processHandler.Pause();
		}
		if (!m_pauseList.Contains((int)p1))
		{
			m_pauseList.Add((int)p1);
		}
	}

	public void Resume(EPauseId p1)
	{
		if (m_pauseList.Count != 0)
		{
			m_pauseList.Remove((int)p1);
			if (m_pauseList.Count == 0)
			{
				m_isPaused = false;
				m_processHandler.Resume();
			}
		}
	}
}
