using Animancer;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyMontageSkillState : IState, IResetable
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState skillState;

	private int currentMontageType = 3;

	public HumanoidFullBodyMontageSkillState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		UpdateAnimation();
	}

	public void OnUpdate(float deltaTime)
	{
		CheckStateTransition();
	}

	public void OnExit()
	{
		skillState = null;
	}

	public bool CheckStateTransition()
	{
		if (Parameter.bIsDead)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.Death);
			return true;
		}
		if (Parameter.bIsStun)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.Stun);
			return true;
		}
		if (!skillState.IsPlaying || (!skillState.Clip.isLooping && skillState.NormalizedTime >= 1f))
		{
			Fsm.OwnerFSM.PlayMontage("", Parameter.currentMontageAnimInfo[currentMontageType].TargetLayer);
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
			return true;
		}
		return false;
	}

	private void UpdateAnimation()
	{
		ERoleAnimLayer targetLayer = Parameter.currentMontageAnimInfo[currentMontageType].TargetLayer;
		MotionTransition abilityAnimClip = Parameter.currentMontageAnimInfo[currentMontageType].AbilityAnimClip;
		if (abilityAnimClip != null && abilityAnimClip.IsValid)
		{
			float fadeDuration = abilityAnimClip.FadeDuration;
			skillState = Parameter.AnimancerComponent.Layers.get_Item((int)targetLayer).Play(abilityAnimClip, fadeDuration, FadeMode.NormalizedFromStart);
			skillState.Speed = Parameter.currentMontageAnimInfo[currentMontageType].Speed;
		}
	}

	public void Reset()
	{
		skillState = null;
	}
}
