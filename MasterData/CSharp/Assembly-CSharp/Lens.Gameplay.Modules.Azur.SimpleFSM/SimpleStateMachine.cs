using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.SimpleFSM;

public class SimpleStateMachine : IClass
{
	private SimpleBaseState m_CurrentState;

	private SimpleBlackBoard m_BlackBoard;

	private Dictionary<int, SimpleBaseState> m_StateDict = new Dictionary<int, SimpleBaseState>();

	private Dictionary<int, List<SimpleTransition>> m_StateTransitionDict = new Dictionary<int, List<SimpleTransition>>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int CurrentStateID
	{
		get
		{
			if (m_CurrentState == null)
			{
				return -1;
			}
			return m_CurrentState.StateID;
		}
	}

	public SimpleBlackBoard BlackBoard
	{
		get
		{
			if (m_BlackBoard == null)
			{
				m_BlackBoard = new SimpleBlackBoard();
			}
			return m_BlackBoard;
		}
	}

	public void RegisterState<TStateType>(int stateID, VarList varList = null) where TStateType : SimpleBaseState
	{
		if (!m_StateDict.TryGetValue(stateID, out var value))
		{
			value = ClassManager.Get<TStateType>();
			value.Init(stateID, BlackBoard, varList);
			m_StateDict.Add(stateID, value);
		}
		else
		{
			MJLog.LogError(StringTool.Format("已有ID为{0}的状态{1}", stateID, value));
		}
	}

	public void RegisterTransition(SimpleTransition transition)
	{
		if (!m_StateTransitionDict.TryGetValue(transition.StartStateID, out var value))
		{
			value = AzurCollectionPool<List<SimpleTransition>, SimpleTransition>.Get();
			value.Clear();
			m_StateTransitionDict.Add(transition.StartStateID, value);
		}
		value.Add(transition);
	}

	public bool ChangeState(int stateID)
	{
		if (stateID == CurrentStateID)
		{
			return false;
		}
		if (!m_StateDict.TryGetValue(stateID, out var value))
		{
			return false;
		}
		if (m_CurrentState != null)
		{
			m_CurrentState.Leave(force: true);
		}
		m_CurrentState = value;
		m_CurrentState.Enter();
		return true;
	}

	public void Update(float deltaTime)
	{
		if (m_CurrentState.NeedUpdate())
		{
			m_CurrentState.Update(deltaTime);
		}
		CheckStateTransition();
	}

	private void CheckStateTransition()
	{
		if (!m_CurrentState.CanLeave() || !m_StateTransitionDict.TryGetValue(m_CurrentState.StateID, out var value))
		{
			return;
		}
		foreach (SimpleTransition item in value)
		{
			if (m_StateDict.TryGetValue(item.TargetStateID, out var value2) && item.CheckCondition(BlackBoard) && value2.CanEnter())
			{
				m_CurrentState.Leave();
				m_CurrentState = value2;
				m_CurrentState.Enter();
				break;
			}
		}
	}

	public void OnReset()
	{
		foreach (SimpleBaseState value in m_StateDict.Values)
		{
			ClassManager.Free(value);
		}
		m_StateDict.Clear();
		foreach (List<SimpleTransition> value2 in m_StateTransitionDict.Values)
		{
			foreach (SimpleTransition item in value2)
			{
				ClassManager.Free(item);
			}
			value2.Clear();
			AzurCollectionPool<List<SimpleTransition>, SimpleTransition>.Release(value2);
		}
		m_StateTransitionDict.Clear();
		BlackBoard.ClearAll();
	}
}
