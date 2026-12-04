using Animancer;
using Entitas;

namespace CSnap.Client;

public class HumanoidBaseLayerMontageSkillState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState skillState;

	private int currentMontageType = 1;

	public HumanoidBaseLayerMontageSkillState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Parameter.BaseLayerCanBeOverride = false;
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
		if (Fsm.BaseCheckTransition())
		{
			return true;
		}
		if (!skillState.IsPlaying || (!skillState.Clip.isLooping && skillState.NormalizedTime >= 1f))
		{
			Fsm.OwnerFSM.PlayMontage("", Parameter.currentMontageAnimInfo[currentMontageType].TargetLayer);
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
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
