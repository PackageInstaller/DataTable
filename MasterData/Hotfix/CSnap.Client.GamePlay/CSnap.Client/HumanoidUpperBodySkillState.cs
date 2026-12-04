using Animancer;
using Entitas;

namespace CSnap.Client;

public class HumanoidUpperBodySkillState : IState, IResetable
{
	private HumanoidUpperBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState skillState;

	private int currentMontageType = 2;

	public HumanoidUpperBodySkillState Init(HumanoidUpperBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		if (Parameter.currentMontageAnimInfo[currentMontageType].TargetLayer == ERoleAnimLayer.UpperBodyMontage_01)
		{
			Parameter.UpperMontageLayer01ShouldPlayFullBody = true;
		}
		else
		{
			Parameter.UpperLayerShouldPlayFullBody = true;
		}
		UpdateAnimation();
	}

	public void OnUpdate(float deltaTime)
	{
		CheckStateTransition();
	}

	public void OnExit()
	{
		if (Parameter.currentMontageAnimInfo[currentMontageType].TargetLayer == ERoleAnimLayer.UpperBodyMontage_01)
		{
			Parameter.UpperMontageLayer01ShouldPlayFullBody = false;
		}
		else
		{
			Parameter.UpperLayerShouldPlayFullBody = false;
		}
		skillState = null;
	}

	public bool CheckStateTransition()
	{
		if (!skillState.IsPlaying || (!skillState.Clip.isLooping && skillState.NormalizedTime >= 1f))
		{
			Fsm.OwnerFSM.PlayMontage("", Parameter.currentMontageAnimInfo[currentMontageType].TargetLayer);
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.None);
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
