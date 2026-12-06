using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleStateCtrl
{
	private Dictionary<BattleStateType, BattleBaseState> _battleStateDic = new Dictionary<BattleStateType, BattleBaseState>();

	private bool _battleFinish;

	private Queue<BattleStateEventType> _eventTypeQueue = new Queue<BattleStateEventType>();

	private Queue<BattleStateEventParam> _eventParamQueue = new Queue<BattleStateEventParam>();

	private Queue<BattleStateTypeData> _stateParamQueue = new Queue<BattleStateTypeData>();

	private BattleCompleteEventParam _battleFinishparam;

	private BattleBaseState _currentState;

	private Queue<BattleStateTypeData> _tempDataQueue = new Queue<BattleStateTypeData>();

	public BattleStateType StateType { get; private set; }

	public BattleStateCtrl()
	{
		StateType = BattleStateType.NoneState;
		for (BattleStateType battleStateType = BattleStateType.NoneState; battleStateType < BattleStateType.End; battleStateType++)
		{
			BattleBaseState value = Activator.CreateInstance(Type.GetType("Battle" + battleStateType)) as BattleBaseState;
			_battleStateDic.Add(battleStateType, value);
		}
	}

	public IEnumerator BattleStateLoop()
	{
		while (true)
		{
			if (_stateParamQueue.Count == 0)
			{
				Debug.LogError("状态队列为空，不能前往下一个状态");
			}
			while (_stateParamQueue.Count == 0)
			{
				yield return new WaitForEndOfFrame();
			}
			BattleStateTypeData stateParam = _stateParamQueue.Dequeue();
			SetBattleState(stateParam.Type, stateParam.StateParam);
			while (_currentState.RunType == StateRunType.Running)
			{
				yield return new WaitForEndOfFrame();
			}
			if (_battleFinish)
			{
				break;
			}
			yield return new WaitForEndOfFrame();
		}
		if (StateType != BattleStateType.CompleteState)
		{
			SetBattleState(BattleStateType.CompleteState, _battleFinishparam);
		}
	}

	public void SetBattleStateEvent(BattleStateEventType type, BattleStateEventParam param)
	{
		_battleStateDic.get_Item(StateType).OnStateEvent(type, param);
	}

	private void SetBattleState(BattleStateType state, BattleStateEventParam param)
	{
		StateType = state;
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("战场状态切换 -> " + state);
			LogState("战场状态切换 -> " + state);
		}
		CreateBattleState(state);
		_currentState = _battleStateDic.get_Item(StateType);
		_currentState.Begin(param);
	}

	private void OnChangeState()
	{
		BattleStateTypeData battleStateTypeData = _stateParamQueue.Dequeue();
		SetBattleState(battleStateTypeData.Type, battleStateTypeData.StateParam);
	}

	public void ClearQueue()
	{
		_stateParamQueue.Clear();
	}

	public void ClearAndAddStateToQueue(BattleStateType type, BattleStateEventParam param)
	{
		if (!_battleFinish)
		{
			_stateParamQueue.Clear();
			AddStateToQueue(type, param);
		}
	}

	public void AddStateToQueue(BattleStateType type, BattleStateEventParam param)
	{
		BattleStateTypeData battleStateTypeData = new BattleStateTypeData();
		battleStateTypeData.Type = type;
		battleStateTypeData.TypeKey = type;
		battleStateTypeData.StateParam = param;
		_stateParamQueue.Enqueue(battleStateTypeData);
	}

	public void RemoveStateInQueue(BattleStateType typeKey)
	{
		_tempDataQueue.Clear();
		int count = _stateParamQueue.Count;
		for (int i = 0; i < count; i++)
		{
			BattleStateTypeData battleStateTypeData = _stateParamQueue.Dequeue();
			if (battleStateTypeData.TypeKey != typeKey)
			{
				_tempDataQueue.Enqueue(battleStateTypeData);
			}
		}
		int count2 = _tempDataQueue.Count;
		for (int j = 0; j < count2; j++)
		{
			_stateParamQueue.Enqueue(_tempDataQueue.Dequeue());
		}
	}

	public void InsetStateToQueue(BattleStateTypeData data, int index)
	{
		_tempDataQueue.Clear();
		int count = _stateParamQueue.Count;
		for (int i = 0; i < count; i++)
		{
			BattleStateTypeData item = _stateParamQueue.Dequeue();
			_tempDataQueue.Enqueue(item);
		}
		int num = _tempDataQueue.Count + 1;
		for (int j = 0; j < num; j++)
		{
			if (j == index)
			{
				_stateParamQueue.Enqueue(data);
			}
			else
			{
				_stateParamQueue.Enqueue(_tempDataQueue.Dequeue());
			}
		}
		_tempDataQueue.Clear();
	}

	public void SetBattleFinish(BattleCompleteEventParam param)
	{
		_battleFinish = true;
		_battleFinishparam = param;
	}

	public void EndCurrentState()
	{
		_battleStateDic.get_Item(StateType).End();
	}

	public void ForceBattleComplete()
	{
		BaseBattleScene.inst.StopAllCoroutines();
		_battleStateDic.get_Item(StateType).End();
		SetBattleState(BattleStateType.CompleteState, _battleFinishparam);
	}

	private void CreateBattleState(BattleStateType state)
	{
		if (!_battleStateDic.ContainsKey(state))
		{
			_battleStateDic.Add(state, Activator.CreateInstance(Type.GetType("Battle" + state)) as BattleBaseState);
		}
	}

	public BattleBaseState GetBattleState(BattleStateType state)
	{
		if (_battleStateDic.ContainsKey(state))
		{
			return _battleStateDic.get_Item(state);
		}
		EditorDebug.LogError("尝试获取不存在的状态，检查是否有错误，state:", state);
		return null;
	}

	public void OnDestroy()
	{
	}

	public void LogState(string log)
	{
		if (!(MapCtrl.inst == null))
		{
			LogStackManager.Log(MapCtrl.inst.gameObject, LogType.BattlefieldState, log);
		}
	}
}
