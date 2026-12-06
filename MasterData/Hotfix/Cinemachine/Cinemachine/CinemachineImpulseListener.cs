using UnityEngine;

namespace Cinemachine;

[SaveDuringPlay]
[AddComponentMenu("")]
[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
[ExecuteAlways]
public class CinemachineImpulseListener : CinemachineExtension
{
	[Tooltip("Impulse events on channels not included in the mask will be ignored.")]
	[CinemachineImpulseChannelProperty]
	public int m_ChannelMask = 1;

	[Tooltip("Gain to apply to the Impulse signal.  1 is normal strength.  Setting this to 0 completely mutes the signal.")]
	public float m_Gain = 1f;

	[Tooltip("Enable this to perform distance calculation in 2D (ignore Z)")]
	public bool m_Use2DDistance;

	private Vector3 _aimImpulsePosition;

	private Quaternion _aimRemoveWorldRotation = Quaternion.identity;

	public CameraState WithoutImpulse(CameraState state)
	{
		state.PositionCorrection -= _aimImpulsePosition;
		state.OrientationCorrection = Quaternion.Inverse(state.RawOrientation) * _aimRemoveWorldRotation * state.RawOrientation * state.OrientationCorrection;
		return state;
	}

	public static CameraState StableAimState(ICinemachineCamera camera)
	{
		if (camera == null || !camera.IsValid)
		{
			return CameraState.Default;
		}
		if (camera is BlendSourceVirtualCamera { Blend: not null } blendSourceVirtualCamera)
		{
			return StableAimState(blendSourceVirtualCamera.Blend);
		}
		CameraState state = camera.State;
		GameObject virtualCameraGameObject = camera.VirtualCameraGameObject;
		CinemachineImpulseListener cinemachineImpulseListener = ((virtualCameraGameObject == null) ? null : virtualCameraGameObject.GetComponent<CinemachineImpulseListener>());
		if (!(cinemachineImpulseListener != null) || !cinemachineImpulseListener.isActiveAndEnabled)
		{
			return state;
		}
		return cinemachineImpulseListener.WithoutImpulse(state);
	}

	public static CameraState StableAimState(CinemachineBlend blend)
	{
		if (blend.CamA == null || !blend.CamA.IsValid)
		{
			return StableAimState(blend.CamB);
		}
		if (blend.CamB == null || !blend.CamB.IsValid)
		{
			return StableAimState(blend.CamA);
		}
		return CameraState.Lerp(StableAimState(blend.CamA), StableAimState(blend.CamB), blend.BlendWeight);
	}

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		if (stage == CinemachineCore.Stage.Aim)
		{
			_aimImpulsePosition = Vector3.zero;
			_aimRemoveWorldRotation = Quaternion.identity;
			Quaternion quaternion = state.RawOrientation * state.OrientationCorrection;
			Vector3 pos = Vector3.zero;
			Quaternion rot = Quaternion.identity;
			if (CinemachineImpulseManager.Instance.GetImpulseAt(state.FinalPosition, m_Use2DDistance, m_ChannelMask, out pos, out rot))
			{
				state.PositionCorrection += pos * (0f - m_Gain);
				rot = Quaternion.SlerpUnclamped(Quaternion.identity, rot, 0f - m_Gain);
				state.OrientationCorrection *= rot;
				_aimImpulsePosition = pos * (0f - m_Gain);
				_aimRemoveWorldRotation = quaternion * Quaternion.Inverse(rot) * Quaternion.Inverse(quaternion);
			}
		}
	}
}
