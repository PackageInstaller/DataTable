using System.Collections.Generic;
using Animancer;
using CSnap.Core;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidUpperBodyLayerFSM : IAnimationLayerFSM, IResetable
{
	[Header("归属的主状态机")]
	public HumanoidAnimationFSM OwnerFSM;

	[Header("角色状态机参数")]
	public HumanoidFsmParameter Parameter;

	[Header("当前UpperBody层状态")]
	private IState currentState;

	[Header("当前UpperBody层状态名称")]
	[SerializeField]
	private EHumanoidUpperBodyLayerState currentStateType;

	[Header("UpperBody层状态注册列表")]
	private Dictionary<EHumanoidUpperBodyLayerState, IState> states = new Dictionary<EHumanoidUpperBodyLayerState, IState>();

	private AnimancerState baseCloneState;

	private AnimancerState baseMontageCloneState;

	private AnimancerState stackRecoilState;

	public HumanoidUpperBodyLayerFSM(HumanoidAnimationFSM ownerFsm, HumanoidFsmParameter parameter)
	{
		OwnerFSM = ownerFsm;
		Parameter = parameter;
	}

	public HumanoidUpperBodyLayerFSM()
	{
	}

	public void Init(HumanoidAnimationFSM ownerFsm, HumanoidFsmParameter parameter)
	{
		OwnerFSM = ownerFsm;
		Parameter = parameter;
	}

	public void SetStates(Dictionary<EHumanoidUpperBodyLayerState, IState> _states)
	{
		states = _states;
	}

	public void AddStates(EHumanoidUpperBodyLayerState type, IState state)
	{
		states.set_Item(type, state);
	}

	public void SetCapacity(int capacity)
	{
		states.EnsureCapacity(capacity);
	}

	public void Start()
	{
		TransitionState(EHumanoidUpperBodyLayerState.None);
	}

	public void OnUpdate(float deltaTime)
	{
		if (currentState == null)
		{
			return;
		}
		currentState.OnUpdate(deltaTime);
		if (OwnerFSM.BoneLeanController != null)
		{
			OwnerFSM.BoneLeanController.SetAimLeanActive(Parameter.bIsGeneralAimOrAdsState || Parameter.bIsFireOrEnterADSState);
			OwnerFSM.BoneLeanController.SetRaiseGunLeanActive(Parameter.bIsRaisingGun);
		}
		if (Parameter.UpperLayerShouldPlayFullBody && Parameter.BaseLayerCanBeOverride)
		{
			AnimancerState animancerState = Parameter.UpperBodyLayer.CurrentState;
			if (animancerState != null && animancerState.IsValid && animancerState.IsPlaying)
			{
				baseCloneState = Parameter.OverridableFullBodyMontageLayer_01.Play(animancerState, 0.25f);
				baseCloneState.Speed = animancerState.Speed;
				baseCloneState.NormalizedTime = animancerState.NormalizedTime;
			}
		}
		else if (baseCloneState != null && baseCloneState.IsPlaying && baseCloneState.Clip != null)
		{
			Parameter.OverridableFullBodyMontageLayer_01.StartFade(0f);
			baseCloneState = null;
		}
		if (Parameter.UpperMontageLayer01ShouldPlayFullBody && Parameter.BaseLayerCanBeOverride)
		{
			AnimancerState animancerState2 = Parameter.UpperBodyMontageLayer_01.CurrentState;
			if (animancerState2 != null && animancerState2.IsValid && animancerState2.IsPlaying)
			{
				baseMontageCloneState = Parameter.OverridableFullBodyMontageLayer_02.Play(animancerState2, 0.25f);
				baseMontageCloneState.Speed = animancerState2.Speed;
				baseMontageCloneState.NormalizedTime = animancerState2.NormalizedTime;
			}
		}
		else if (baseMontageCloneState != null && baseMontageCloneState.IsPlaying && baseMontageCloneState.Clip != null)
		{
			Parameter.OverridableFullBodyMontageLayer_02.StartFade(0f);
			baseMontageCloneState = null;
		}
	}

	public void ClearState()
	{
		TransitionState(EHumanoidUpperBodyLayerState.None);
	}

	public void ShutDown()
	{
		stackRecoilState = null;
		baseCloneState = null;
		baseMontageCloneState = null;
		CommonObjectPool.Instance().RecycleContainerAllToPool(states);
		states.Clear();
	}

	public int GetCurrentStateType()
	{
		return (int)currentStateType;
	}

	public void TransitionState(EHumanoidUpperBodyLayerState state, float FadeInTime = 0.25f)
	{
		if (currentState != null)
		{
			currentState.OnExit();
		}
		currentStateType = state;
		currentState = states.get_Item(state);
		OwnerFSM.SetCurrentUpperBodyLayerState(state);
		currentState.OnEnter(FadeInTime);
	}

	public void Reset()
	{
		currentStateType = EHumanoidUpperBodyLayerState.None;
		currentState = null;
	}
}
