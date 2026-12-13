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
		public bool Equals(PauseType _1, PauseType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(PauseType _1)
		{
			return (int)_1;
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

	public void Pause(PauseType _1)
	{
		if (!m_pauseSet.Contains(_1))
		{
			m_pauseSet.Add(_1);
		}
	}

	public void Resume(PauseType _1)
	{
		if (m_pauseSet.Contains(_1))
		{
			m_pauseSet.Remove(_1);
		}
		if (m_curCmd == null)
		{
			HandleNextCommand();
		}
	}

	public void Tick(float _1)
	{
		if (IsPaused)
		{
			return;
		}
		if (m_curState != null)
		{
			m_curState.Tick(_1);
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

	public void AddBattleState(BattleStateBase _1)
	{
		_1.Init(this);
		if (!m_stateMap.ContainsKey((int)_1.battleStateType))
		{
			m_stateMap.Add((int)_1.battleStateType, _1);
		}
	}

	public void EnterState(EBattleStateType _1, Action<BattleStateBase> _1, params object[] _1)
	{
		InputCmd(_1, EBattleStateCommandType.Enter, _1, _1);
	}

	public void ExitState(EBattleStateType _1, Action<BattleStateBase> _1, params object[] _1)
	{
		InputCmd(_1, EBattleStateCommandType.Exit, _1, _1);
	}

	public void Reset(Action _1)
	{
		m_pauseSet.Clear();
		m_cmdList.Clear();
		if (m_curState != null)
		{
			ExitState(m_curState.battleStateType, delegate
			{
				HandleReset(_1);
			});
		}
		else
		{
			HandleReset(_1);
		}
	}

	private void HandleReset(Action _1)
	{
		foreach (KeyValuePair<int, BattleStateBase> item in m_stateMap)
		{
			item.Value.Reset();
		}
		m_curState = null;
		m_cmdList.Clear();
		m_curCmd = null;
		_1?.Invoke();
	}

	private void InputCmd(EBattleStateType _1, EBattleStateCommandType _1, Action<BattleStateBase> _1, params object[] _1)
	{
		Debug.Log($"[BattleStateMachine]InputCmd: {_1} {_1}");
		BattleStateCommand battleStateCommand = new BattleStateCommand();
		battleStateCommand.stateType = _1;
		battleStateCommand.cmdType = _1;
		battleStateCommand.prms = _1;
		battleStateCommand.actionOnEnd = _1;
		m_cmdList.Add(battleStateCommand);
		if (m_curCmd == null && !IsPaused)
		{
			HandleNextCommand();
		}
	}

	public BattleStateBase GetState(EBattleStateType _1)
	{
		if (m_stateMap.TryGetValue((int)_1, out var value))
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

	private void EnterStateInternal(BattleStateCommand _1)
	{
		Debug.Log("[BattleStateMachine]EnterStateInternal:" + _1.stateType);
		if (m_curState != null)
		{
			Debug.LogError("当前状态有执行的状态，不能执行新状态");
			m_curCmd = null;
			return;
		}
		(m_curState = GetState(_1.stateType)).Enter(_1.prms, (BattleStateBase obj) =>
		{
			if (_1.actionOnEnd != null)
			{
				_1.actionOnEnd(obj);
			}
			HandleNextCommand();
		});
	}

	private void ExitStateInternal(BattleStateCommand _1)
	{
		Debug.Log("[BattleStateMachine]ExitStateInternal:" + _1.stateType);
		if (GetState(_1.stateType) != m_curState)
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
		m_curState.Exit(_1.prms, (BattleStateBase obj) =>
		{
			m_curState = null;
			if (_1.actionOnEnd != null)
			{
				_1.actionOnEnd(obj);
			}
			HandleNextCommand();
		});
	}
}
