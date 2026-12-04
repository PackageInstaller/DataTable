using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidFullBodyMontageLayerFSM : IAnimationLayerFSM, IResetable
{
	[Header("归属的主状态机")]
	public HumanoidAnimationFSM OwnerFSM;

	[Header("角色状态机参数")]
	public HumanoidFsmParameter Parameter;

	[Header("当前FullBodyMontage层状态")]
	private IState currentState;

	[Header("当前FullBodyMontage层状态名称")]
	[SerializeField]
	private EHumanoidFullBodyMontageLayerState currentStateType;

	[Header("FullBodyMontage层状态注册列表")]
	private Dictionary<EHumanoidFullBodyMontageLayerState, IState> states = new Dictionary<EHumanoidFullBodyMontageLayerState, IState>();

	public EHumanoidFullBodyMontageLayerState CurrentStateType => currentStateType;

	public int GetCurrentStateType()
	{
		return (int)currentStateType;
	}

	public HumanoidFullBodyMontageLayerFSM(HumanoidAnimationFSM ownerFsm, HumanoidFsmParameter parameter)
	{
		OwnerFSM = ownerFsm;
		Parameter = parameter;
	}

	public HumanoidFullBodyMontageLayerFSM()
	{
	}

	public void Init(HumanoidAnimationFSM ownerFsm, HumanoidFsmParameter parameter)
	{
		OwnerFSM = ownerFsm;
		Parameter = parameter;
	}

	public void SetStates(Dictionary<EHumanoidFullBodyMontageLayerState, IState> _states)
	{
		states = _states;
	}

	public void AddStates(EHumanoidFullBodyMontageLayerState type, IState state)
	{
		states.set_Item(type, state);
	}

	public void SetCapacity(int capacity)
	{
		states.EnsureCapacity(capacity);
	}

	public void Start()
	{
		Parameter.bIsDieStateOnInit = Parameter.bIsDead;
		if (Parameter.bIsDieStateOnInit)
		{
			TransitionState(EHumanoidFullBodyMontageLayerState.Death, 0f);
		}
		else
		{
			TransitionState(EHumanoidFullBodyMontageLayerState.None, 0f);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (currentState != null)
		{
			currentState.OnUpdate(deltaTime);
		}
	}

	public void ClearState()
	{
		TransitionState(EHumanoidFullBodyMontageLayerState.None);
	}

	public void ShutDown()
	{
		CommonObjectPool.Instance().RecycleContainerAllToPool(states);
		states.Clear();
	}

	public void TransitionState(EHumanoidFullBodyMontageLayerState state, float FadeInTime = 0.25f)
	{
		if (currentState != null)
		{
			currentState.OnExit();
		}
		if (states.TryGetValue(state, out var value))
		{
			currentStateType = state;
			currentState = value;
			OwnerFSM.SetCurrentFullBodyMontageLayerState(state);
			currentState.OnEnter(FadeInTime);
		}
	}

	public void Reset()
	{
		currentState = null;
		currentStateType = EHumanoidFullBodyMontageLayerState.None;
	}
}
