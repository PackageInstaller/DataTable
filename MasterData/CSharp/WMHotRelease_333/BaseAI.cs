using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class BaseAI
{
	protected BaseUnitCtrl _unit;

	protected Dictionary<AIState, AIBaseState> _subStateDic = new Dictionary<AIState, AIBaseState>();

	protected Dictionary<AIState, AIBaseState> _originStateDic = new Dictionary<AIState, AIBaseState>();

	protected Queue<AIStateEventType> _setEventQueue = new Queue<AIStateEventType>();

	protected Queue<AIEventParam> _eventParamQueue = new Queue<AIEventParam>();

	protected Queue<AIStateParam> _stateParamQueue = new Queue<AIStateParam>();

	protected Dictionary<string, AIBaseState> _readyIssueStateDic = new Dictionary<string, AIBaseState>();

	protected string _currentReadyIssueState;

	private AIBaseState _currentState;

	private Coroutine _loop;

	private StringBuilder _sb;

	public AIState State { get; private set; }

	public AIState LastState { get; protected set; }

	public AIType AIType { get; protected set; }

	public bool enable { get; protected set; }

	public bool AlreadyActed { get; protected set; }

	public static BaseAI GetAI(AIType type, BaseUnitCtrl unit, bool alreadyActed = false)
	{
		BaseAI baseAI = Activator.CreateInstance(Type.GetType(type.ToString())) as BaseAI;
		baseAI.AIType = type;
		baseAI.AlreadyActed = alreadyActed;
		baseAI.InitAI(unit);
		return baseAI;
	}

	protected virtual void InitAI(BaseUnitCtrl unitCtrl)
	{
		enable = true;
		_unit = unitCtrl;
		InitState();
		SetNextState(AIEventParam.GetSetAIStateParam(AIState.AIIdleState));
		_loop = BaseBattleScene.inst.StartCoroutine(AIStateLoop());
	}

	private void InitState()
	{
		_subStateDic.Clear();
		for (int i = 0; i < 2; i++)
		{
			AIState state = (AIState)i;
			AIAddState(state);
		}
		AddSpecialState();
	}

	protected virtual void AddSpecialState()
	{
		AIAddState(AIState.AIIdleState);
		AIAddState(AIState.AITeleportState);
		AIAddState(AIState.AIStaticSelectState);
		AIAddState(AIState.AIVirtualMoveState);
		AIAddState(AIState.AIReadyAttackState);
	}

	protected void AddIssueReadyState(string name)
	{
		AIBaseState aIBaseState = Activator.CreateInstance(Type.GetType(name)) as AIBaseState;
		aIBaseState.InitState(this, _unit, AIState.AIReadyIssueState);
		_readyIssueStateDic.Add(name, aIBaseState);
	}

	public void AIAddState(AIState state)
	{
		AIAddState(state, Type.GetType(state.ToString()));
	}

	public void AIAddState(AIState state, Type type)
	{
		AIBaseState aIBaseState = Activator.CreateInstance(type) as AIBaseState;
		aIBaseState.InitState(this, _unit, state);
		_subStateDic.set_Item(state, aIBaseState);
	}

	public void SetNextState(AIStateParam stateParam)
	{
		_stateParamQueue.Enqueue(stateParam);
		if (_currentState != null)
		{
			_currentState.End();
		}
	}

	public IEnumerator AIStateLoop()
	{
		while (true)
		{
			if (_stateParamQueue.Count == 0)
			{
				Debug.LogError("AI状态队列为空，不能前往下一个状态");
			}
			while (_stateParamQueue.Count == 0)
			{
				yield return new WaitForEndOfFrame();
			}
			ChangeState();
			while (_currentState.RunType == StateRunType.Running)
			{
				yield return new WaitForEndOfFrame();
			}
		}
	}

	private void ChangeState()
	{
		AIStateParam aIStateParam = _stateParamQueue.Dequeue();
		State = aIStateParam.TargetState;
		try
		{
			if (State == AIState.AIReadyIssueState)
			{
				SetReadyIssueState(aIStateParam);
			}
			else if (!_subStateDic.ContainsKey(State))
			{
				AIAddState(State);
			}
			_currentState = _subStateDic.get_Item(State);
			_currentState.Begin(aIStateParam);
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new object[4]
			{
				"AI 状态",
				State,
				"Begin出错,直接进入待机状态,错误信息: ",
				ex.ToString()
			}));
			BattleUI.inst.SelectUnitUIAnim.HideReadyAttackUI();
			SetActed();
			_stateParamQueue.Clear();
			BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
			_unit.SetPosTeleportEnd();
			AIEventParam.SetIdlePerformProcessParam(_unit);
		}
	}

	private void SetReadyIssueState(AIStateParam param)
	{
		Dictionary<string, object> dictionary = param.TargetStateParam as Dictionary<string, object>;
		SkillInfo skillInfo = dictionary.get_Item("SkillInfo") as SkillInfo;
		string skillReadyState = skillInfo.skBase.SkillReadyState;
		if (!(skillReadyState == _currentReadyIssueState))
		{
			if (!_readyIssueStateDic.ContainsKey(skillReadyState))
			{
				AddIssueReadyState(skillReadyState);
			}
			_currentReadyIssueState = skillReadyState;
			_subStateDic.set_Item(AIState.AIReadyIssueState, _readyIssueStateDic.get_Item(skillReadyState));
		}
	}

	public void SetAIStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (enable)
		{
			DispatchEvent(eventType, param);
		}
	}

	protected void DispatchEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (EditorDebug.NeedShowLog())
		{
			LogState("执行事件：", eventType.ToString());
		}
		if (!_subStateDic.ContainsKey(State))
		{
			Debug.LogError(State.ToString());
			return;
		}
		BattleVideoManager.Inst.Recorder.RecordAIEvent(_unit, eventType, param);
		_subStateDic.get_Item(State).OnStateEvent(eventType, param);
	}

	public void SetNotActed()
	{
		if (enable)
		{
			UpdateAlreadyActedSign(acted: false);
			_unit.EntryNewRound();
		}
	}

	public void SetActed(bool hasExtraAction = false)
	{
		UpdateAlreadyActedSign(acted: true);
		SetNextState(AIEventParam.GetSetAIStateParam(AIState.AIIdleState));
		if (!hasExtraAction)
		{
			_unit.EntryToRest();
		}
		_unit.model.UpdateClickState(canClick: true);
		BattleEventParam.BattleUnitActEndEvtParam.dynamicId = _unit.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(87, BattleEventParam.BattleUnitActEndEvtParam);
	}

	public void SetActedExceptEvent()
	{
		UpdateAlreadyActedSign(acted: true);
		SetNextState(AIEventParam.GetSetAIStateParam(AIState.AIIdleState));
		_unit.EntryToRest();
		_unit.model.UpdateClickState(canClick: true);
	}

	public void SetAIEnable(bool isEnable)
	{
		if (enable != isEnable)
		{
			enable = isEnable;
		}
	}

	public void UpdateAlreadyActedSign(bool acted)
	{
		AlreadyActed = acted;
	}

	public virtual void ShowSelectGrid()
	{
		_unit.ShowSelectGrids(needSearchTarget: true);
	}

	public virtual void FindVirtualTargets()
	{
		UnitSignCtrl.inst.ResetCanBeAttakedRightNowState();
		if (_unit.model.AttackDisabled)
		{
			return;
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchVirtualAttackTargets(_unit.model);
		foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
		{
			item.Value.MarkCanBeAttackRightNow(_unit, item.Key);
		}
		UnitSignCtrl.inst.SetCanBeAttackUnitsHPBarState(show: true);
	}

	public void CancelSearchAttackTargets()
	{
		UnitSignCtrl.inst.ResetCanBeAttakedState();
		UnitSignCtrl.inst.ResetCanBeAttakedRightNowState();
		UnitSignCtrl.inst.ResetCannotBeAttackedState();
	}

	public virtual void PlaySelectAnimation()
	{
		if ((int)_unit.model.MoveValue > 0)
		{
			_unit.view.PlayAnim(AnimState.run);
		}
		else
		{
			_unit.view.PlayAnim(AnimState.idle);
		}
	}

	public virtual void PlayIdleAnimation()
	{
		_unit.view.PlayDefaultAnim();
	}

	public virtual WeaponShootWay GetWeaponShootWay(bool isAttackBack)
	{
		return _unit.model.MainWeaponShootWay;
	}

	public virtual int GetWeaponForcePercent(bool isAttackBack)
	{
		return _unit.model.MainWeaponForcePercent;
	}

	public virtual bool CheckCanAttackBack()
	{
		return true;
	}

	public virtual void DestroyAI()
	{
		if (_loop != null)
		{
			BaseBattleScene.inst?.StopCoroutine(_loop);
		}
	}

	public void ChangeAIState(AIState stateType, Type logicType)
	{
		if (!_subStateDic.ContainsKey(stateType))
		{
			AIAddState(stateType);
		}
		_originStateDic.set_Item(stateType, _subStateDic.get_Item(stateType));
		AIBaseState aIBaseState = Activator.CreateInstance(logicType) as AIBaseState;
		aIBaseState.InitState(this, _unit, stateType);
		_subStateDic.set_Item(stateType, aIBaseState);
	}

	public void RevertAIState(AIState stateType)
	{
		if (_subStateDic.ContainsKey(stateType))
		{
			if (stateType == AIState.AISearchState && !_originStateDic.ContainsKey(stateType))
			{
				ChangeAIState(AIState.AISearchState, typeof(AISearchState));
			}
			else if (stateType == AIState.AITeleportState && !_originStateDic.ContainsKey(stateType))
			{
				ChangeAIState(AIState.AITeleportState, typeof(AITeleportState));
			}
			_subStateDic.set_Item(stateType, _originStateDic.get_Item(stateType));
			_originStateDic.Remove(stateType);
		}
	}

	public void LogState(params string[] log)
	{
		if (_sb == null)
		{
			_sb = new StringBuilder();
		}
		_sb.Clear();
		for (int i = 0; i < log.Length; i++)
		{
			_sb.Append(log[i]);
		}
		LogStackManager.Log(_unit.gameObject, LogType.UnitAIState, _sb.ToString());
	}
}
