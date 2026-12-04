using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyMontageResurrectedState : IState, IResetable
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidFullBodyMontageResurrectedState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Parameter.IKController?.SetFootIkOpenState(Parameter.AnimationData.IkSetting.IdleState_IKSetting);
		Parameter.FullBodyMontageLayer_01.Play(Parameter.HumanAnimData.Anims.ChaAnim.Resurrected, fadeinTime);
		Parameter.bShouldLocomotionStart = true;
		Parameter.IKController?.SetFootIkOpenState(newState: true);
		Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
	}

	public void OnUpdate(float deltaTime)
	{
	}

	private void PostResurrectedEvent()
	{
		if (Parameter.bIsLocalPlayer)
		{
			string resurrectedSound = AudioSetting.GetResurrectedSound(Parameter.mWorld, Parameter.mSoundEffectIndex);
			if (resurrectedSound != "")
			{
				AudioUtil.PostGlobalVFXEvent(Parameter.mWorld, resurrectedSound);
			}
		}
	}

	public void OnExit()
	{
	}

	public void Reset()
	{
	}
}
