using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Battle;

public class BattleStateMachine
{
	public enum PauseType
	{
		MainBattle,
		Guide,
		SouShenFirstHand
	}

	public class PauseTypeComparer : IEqualityComparer<PauseType>
	{
		public bool Equals(PauseType p1, PauseType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(PauseType p1)
		{
			return (int)p1;
		}
	}

	private Dictionary<int, BattleStateBase> m_stateMap = new Dictionary<int, BattleStateBase>();

	private BattleStateBase m_curState;

	private List<BattleStateCommand> m_cmdList = new List<BattleStateCommand>();

	private BattleStateCommand m_curCmd;

	private bool m_isCurCmdBlocked;

	private HashSet<PauseType> m_pauseSet = new HashSet<PauseType>(new PauseTypeComparer());

	public BattleStateBase curState => m_curState;

	public bool IsPaused => m_pauseSet.Count > 0;

	public void Clear()
	{
		foreach (KeyValuePair<int, BattleStateBase> item in m_stateMap)
		{
			item.Value.Uninit();
		}
		m_stateMap.Clear();
	}

	public void Pause(PauseType p1)
	{
		if (!m_pauseSet.Contains(p1))
		{
			m_pauseSet.Add(p1);
		}
	}

	public void Resume(PauseType p1)
	{
		if (m_pauseSet.Contains(p1))
		{
			m_pauseSet.Remove(p1);
		}
		if (m_curCmd == null)
		{
			HandleNextCommand();
		}
	}

	public void Tick(float p1)
	{
		if (IsPaused)
		{
			return;
		}
		if (m_curState != null)
		{
			m_curState.Tick(p1);
		}
		if (!m_isCurCmdBlocked)
		{
			return;
		}
		if (m_curCmd.cmdType == EBattleStateCommandType.Exit)
		{
			if (m_curState != null)
			{
				if (!m_curState.isBusy)
				{
					m_isCurCmdBlocked = false;
					ExitStateInternal(m_curCmd);
				}
			}
			else
			{
				Debug.LogError("不应该出现这个log");
			}
		}
		else
		{
			Debug.LogError("不应该出现这个log");
		}
	}

	public void AddBattleState(BattleStateBase p1)
	{
		p1.Init(this);
		if (!m_stateMap.ContainsKey((int)p1.battleStateType))
		{
			m_stateMap.Add((int)p1.battleStateType, p1);
		}
	}

	public void EnterState(EBattleStateType p1, Action<BattleStateBase> p2, params object[] p3)
	{
		InputCmd(p1, EBattleStateCommandType.Enter, p2, p3);
	}

	public void ExitState(EBattleStateType p1, Action<BattleStateBase> p2, params object[] p3)
	{
		InputCmd(p1, EBattleStateCommandType.Exit, p2, p3);
	}

	public void Reset(Action p1)
	{
		m_pauseSet.Clear();
		m_cmdList.Clear();
		if (m_curState != null)
		{
			ExitState(m_curState.battleStateType, (BattleStateBase battleStateBase) =>
			{
				HandleReset(p1);
			});
		}
		else
		{
			HandleReset(p1);
		}
	}

	private void HandleReset(Action p1)
	{
		foreach (KeyValuePair<int, BattleStateBase> item in m_stateMap)
		{
			item.Value.Reset();
		}
		m_curState = null;
		m_cmdList.Clear();
		m_curCmd = null;
		p1?.Invoke();
	}

	private void InputCmd(EBattleStateType p1, EBattleStateCommandType p2, Action<BattleStateBase> p3, params object[] p4)
	{
		Debug.Log($"[BattleStateMachine]InputCmd: {p2} {p1}");
		BattleStateCommand battleStateCommand = new BattleStateCommand();
		battleStateCommand.stateType = p1;
		battleStateCommand.cmdType = p2;
		battleStateCommand.prms = p4;
		battleStateCommand.actionOnEnd = p3;
		m_cmdList.Add(battleStateCommand);
		if (m_curCmd == null && !IsPaused)
		{
			HandleNextCommand();
		}
	}

	public BattleStateBase GetState(EBattleStateType p1)
	{
		if (m_stateMap.TryGetValue((int)p1, out var value))
		{
			return value;
		}
		return null;
	}

	private void HandleNextCommand()
	{
		m_curCmd = null;
		if (m_cmdList.Count != 0)
		{
			m_curCmd = m_cmdList.get_Item(0);
			m_cmdList.RemoveAt(0);
			switch (m_curCmd.cmdType)
			{
			case EBattleStateCommandType.Enter:
				EnterStateInternal(m_curCmd);
				break;
			case EBattleStateCommandType.Exit:
				ExitStateInternal(m_curCmd);
				break;
			}
		}
	}

	private void EnterStateInternal(BattleStateCommand p1)
	{
		Debug.Log("[BattleStateMachine]EnterStateInternal:" + p1.stateType);
		if (m_curState != null)
		{
			Debug.LogError("当前状态有执行的状态，不能执行新状态");
			m_curCmd = null;
			return;
		}
		(m_curState = GetState(p1.stateType)).Enter(p1.prms, (BattleStateBase obj) =>
		{
			if (p1.actionOnEnd != null)
			{
				p1.actionOnEnd(obj);
			}
			HandleNextCommand();
		});
	}

	private void ExitStateInternal(BattleStateCommand p1)
	{
		Debug.Log("[BattleStateMachine]ExitStateInternal:" + p1.stateType);
		if (GetState(p1.stateType) != m_curState)
		{
			Debug.LogError("要退出的状态不是当前状态");
			m_curCmd = null;
			return;
		}
		if (m_curState.isBusy)
		{
			m_isCurCmdBlocked = true;
			Debug.Log("当前状态忙，不能退出，加入等待队列");
			return;
		}
		m_curState.Exit(p1.prms, (BattleStateBase obj) =>
		{
			m_curState = null;
			if (p1.actionOnEnd != null)
			{
				p1.actionOnEnd(obj);
			}
			HandleNextCommand();
		});
	}
}
