using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidAdditiveUpperBodyLayerFSM : IAnimationLayerFSM
{
	[Header("归属的主状态机")]
	public HumanoidAnimationFSM OwnerFSM;

	[Header("角色状态机参数")]
	public HumanoidFsmParameter Parameter;

	[Header("当前FullBodyMontage层状态")]
	private IState currentState;

	[Header("当前FullBodyMontage层状态名称")]
	[SerializeField]
	private EHumanoidAdditiveUpperBodyLayerState currentStateType;

	[Header("FullBodyMontage层状态注册列表")]
	private Dictionary<EHumanoidAdditiveUpperBodyLayerState, IState> states = new Dictionary<EHumanoidAdditiveUpperBodyLayerState, IState>();

	public EHumanoidAdditiveUpperBodyLayerState CurrentStateType => currentStateType;

	public int GetCurrentStateType()
	{
		return (int)currentStateType;
	}

	public HumanoidAdditiveUpperBodyLayerFSM(HumanoidAnimationFSM ownerFsm, HumanoidFsmParameter parameter)
	{
		OwnerFSM = ownerFsm;
		Parameter = parameter;
	}

	public void SetStates(Dictionary<EHumanoidAdditiveUpperBodyLayerState, IState> _states)
	{
		states = _states;
	}

	public void Start()
	{
		TransitionState(EHumanoidAdditiveUpperBodyLayerState.None, 0f);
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
		TransitionState(EHumanoidAdditiveUpperBodyLayerState.None);
	}

	public void ShutDown()
	{
		CommonObjectPool.Instance().RecycleContainerAllToPool(states);
		states.Clear();
	}

	public void TransitionState(EHumanoidAdditiveUpperBodyLayerState state, float FadeInTime = 0.25f)
	{
		if (currentState != null)
		{
			currentState.OnExit();
		}
		currentStateType = state;
		currentState = states.get_Item(state);
		OwnerFSM.SetCurrentAdditiveUpperBodyMontageLayerState(state);
		currentState.OnEnter(FadeInTime);
	}
}
