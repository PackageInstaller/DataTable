using Cinemachine;
using UnityEngine;

namespace CSnap.Client;

public class CinemachineStateDrivenCameraHandle : CinemachineVirtualCameraHandle, IStateDrivenVirtualCamera, IVirtualCamera
{
	private CinemachineStateDrivenCamera _internalStateVCam => (CinemachineStateDrivenCamera)_internalVcam;

	public override ICinemachineCamera activeChild => _internalStateVCam.LiveChild;

	public int state { get; private set; }

	public CinemachineStateDrivenCameraHandle(CinemachineVirtualCameraBase cmVirtualCam)
		: base(cmVirtualCam)
	{
		Animator animatedTarget = (cmVirtualCam as CinemachineStateDrivenCamera).m_AnimatedTarget;
		if ((bool)animatedTarget)
		{
			animatedTarget.logWarnings = false;
		}
	}

	public void SetState(int stateName, int value)
	{
		if (_internalStateVCam.m_AnimatedTarget != null)
		{
			_internalStateVCam.m_AnimatedTarget.SetInteger(stateName, value);
		}
		state = state;
	}

	public void ForceUpdateAnimator(float dt)
	{
		_internalStateVCam.m_AnimatedTarget.Update(dt);
	}

	public void SetParameter(int nameHash, float value, int type)
	{
		Animator animatedTarget = _internalStateVCam.m_AnimatedTarget;
		if (animatedTarget != null)
		{
			switch ((AnimatorControllerParameterType)type)
			{
			case AnimatorControllerParameterType.Bool:
				animatedTarget.SetBool(nameHash, value > 0f);
				break;
			case AnimatorControllerParameterType.Float:
				animatedTarget.SetFloat(nameHash, value);
				break;
			case AnimatorControllerParameterType.Int:
				animatedTarget.SetInteger(nameHash, (int)value);
				break;
			case AnimatorControllerParameterType.Trigger:
				animatedTarget.SetTrigger(nameHash);
				break;
			default:
				animatedTarget.SetInteger(nameHash, (int)value);
				break;
			}
		}
	}

	public void SetBool(int nameHash, bool value)
	{
		Animator animatedTarget = _internalStateVCam.m_AnimatedTarget;
		if (animatedTarget != null)
		{
			animatedTarget.SetBool(nameHash, value);
		}
	}

	public void SetFloat(int nameHash, float value)
	{
		Animator animatedTarget = _internalStateVCam.m_AnimatedTarget;
		if (animatedTarget != null)
		{
			animatedTarget.SetFloat(nameHash, value);
		}
	}

	public void SetInt(int nameHash, int value)
	{
		Animator animatedTarget = _internalStateVCam.m_AnimatedTarget;
		if (animatedTarget != null)
		{
			animatedTarget.SetInteger(nameHash, value);
		}
	}

	public void SetTrigger(int nameHash)
	{
		Animator animatedTarget = _internalStateVCam.m_AnimatedTarget;
		if (animatedTarget != null)
		{
			animatedTarget.SetTrigger(nameHash);
		}
	}

	public override void UpdateCameraState(float dt)
	{
		if (activeChild != null)
		{
			activeChild.UpdateCameraState(Vector3.up, dt);
		}
		base.UpdateCameraState(dt);
	}

	public override void ForceCameraPosition(Vector3 position, Quaternion rotation)
	{
		base.ForceCameraPosition(position, rotation);
		_internalStateVCam.UpdateCameraState(Vector3.up, 0f);
	}

	public override void OnTransitionFromCamera(IVirtualCamera fromCam)
	{
	}
}
