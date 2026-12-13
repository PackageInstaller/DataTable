using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class BattleResultProcessSequence : IBattleResultProcess
{
	private List<IBattleResultProcess> m_processList = new List<IBattleResultProcess>();

	private IBattleResultProcess m_curProcess;

	protected bool m_isPaused;

	public BattleResultProcessSequence sequecne { get; set; }

	public Action<IBattleResultProcess> actionOnEnd { get; set; }

	public bool isStart => m_curProcess != null;

	public bool canStart
	{
		get
		{
			for (int i = 0; i < m_processList.Count; i++)
			{
				if (m_processList.get_Item(i).canStart)
				{
					return true;
				}
			}
			return false;
		}
	}

	public void StartProcess()
	{
		ProcessNext();
	}

	public void SkipProcess()
	{
	}

	public void PauseProcess()
	{
		m_isPaused = true;
	}

	public void AddProcess(IBattleResultProcess _1)
	{
		_1.actionOnEnd = OnProcessEnd;
		_1.sequecne = this;
		m_processList.Add(_1);
	}

	public bool CheckLast(IBattleResultProcess _1)
	{
		for (int i = m_processList.IndexOf(_1) + 1; i < m_processList.Count; i++)
		{
			if (m_processList.get_Item(i).canStart)
			{
				return false;
			}
		}
		return true;
	}

	private void ProcessNext()
	{
		if (m_isPaused)
		{
			return;
		}
		m_curProcess = null;
		while (m_processList.Count > 0)
		{
			IBattleResultProcess battleResultProcess = m_processList.get_Item(0);
			m_processList.RemoveAt(0);
			battleResultProcess.BeforeStartProcess();
			if (battleResultProcess.canStart)
			{
				battleResultProcess.StartProcess();
				if (battleResultProcess.isStart)
				{
					m_curProcess = battleResultProcess;
					break;
				}
			}
		}
		if (m_processList.Count == 0 && m_curProcess == null)
		{
			End();
		}
	}

	private void OnProcessEnd(IBattleResultProcess _1)
	{
		if (_1 == m_curProcess)
		{
			ProcessNext();
		}
	}

	private void End()
	{
		if (actionOnEnd != null)
		{
			actionOnEnd(this);
		}
	}

	public void BeforeStartProcess()
	{
	}
}
