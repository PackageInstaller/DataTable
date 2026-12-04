using Animancer;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class HumanoidFallingState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState jumpingState;

	private AnimancerState fallingState;

	public HumanoidFallingState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.05f)
	{
		UpdateBaseLayer(fadeinTime);
		Parameter.IKController?.SetFootIkOpenState(Parameter.AnimationData.IkSetting.FallingState_IKSetting);
	}

	private void PostJumpEvent()
	{
		string jumpSound = AudioSetting.GetJumpSound(Parameter.mWorld, Parameter.mEntityId, Parameter.mSoundEffectIndex);
		if (jumpSound != "")
		{
			AudioUtil.PostEvent(Parameter.mWorld, Parameter.mEntityId, jumpSound);
		}
		CameraUtil.PostJumpEvent(Parameter.mWorld, Parameter.mEntityId);
		PlayJumpRoleAudio(Parameter.mWorld, Parameter.mEntityId);
	}

	private void PlayJumpRoleAudio(World world, uint entityId)
	{
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		if (service != null)
		{
			Entity entity = world.GetEntity(entityId);
			service.PostVoiceEx(world, entity.ID, VoiceType.Jump);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			UpdateBaseLayer();
		}
	}

	public void OnExit()
	{
		jumpingState = null;
		fallingState = null;
	}

	public bool CheckTransition()
	{
		if (Fsm.BaseCheckTransition())
		{
			return true;
		}
		if (Parameter.bAirStateIsLanding)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseLanding);
			return true;
		}
		if (Parameter.AirState == EAirState.Grounded)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			return true;
		}
		return false;
	}

	public void UpdateBaseLayer(float fadeInTime = 0.05f)
	{
		if (jumpingState == null && Parameter.bIsJumpCurrentFrame)
		{
			if (Parameter.bShouldMove)
			{
				jumpingState = Parameter.BaseLayer.Play(Parameter.HumanAnimData.GetWeaponAndChaAnim().Jump_Sprint, 0f, FadeMode.FromStart);
			}
			else
			{
				jumpingState = Parameter.BaseLayer.Play(Parameter.HumanAnimData.GetWeaponAndChaAnim().Jump_Start, 0f, FadeMode.FromStart);
			}
			PostJumpEvent();
		}
		if (fallingState == null && (((Parameter.AirState == EAirState.Falling || Parameter.AirState == EAirState.Rising) && jumpingState == null) || (jumpingState != null && jumpingState.IsValid && jumpingState.NormalizedTime >= 0.999f)))
		{
			fallingState = Parameter.BaseLayer.Play(Parameter.HumanAnimData.GetWeaponAndChaAnim().Air, fadeInTime, FadeMode.NormalizedFromStart);
		}
	}

	public void Reset()
	{
		jumpingState = null;
		fallingState = null;
	}
}
