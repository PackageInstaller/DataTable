using Cinemachine;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Framework.Managers;

public class PlayableCameraTacticsManager : NewCameraTacticsBase
{
	public const string CAMERA_PREFAB_PATH = "Program/Camera/pre_playableCamera.prefab";

	private CameraFixedFollow m_FixedFollow;

	private float m_MaxDistance = 10f;

	private float m_MinDistance = 1f;

	private float m_CustomMax = -1f;

	private float m_CustomMin = -1f;

	private float m_CustomDis = -1f;

	public CameraFixedFollow FixedFollow => m_FixedFollow;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = true)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		m_FixedFollow = cineMachineCamera.GetComponent<CameraFixedFollow>();
	}

	public override void SetEnabled(bool isEnable)
	{
		base.SetEnabled(isEnable);
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.Follow = followNode.transform;
		cineMachineCamera.LookAt = followNode.transform;
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		ApplySettings();
	}

	public void SetFollowDistance(float minDix, float maxDix, float dis)
	{
		m_CustomMax = maxDix;
		m_CustomMin = minDix;
		m_CustomDis = dis;
		ApplySettings();
	}

	private float GetValidValue(float val1, float baseVal)
	{
		if (val1 > -1f)
		{
			return val1;
		}
		return baseVal;
	}

	private void ApplySettings()
	{
		if (m_FixedFollow != null)
		{
			float validValue = GetValidValue(m_CustomMin, m_MinDistance);
			float validValue2 = GetValidValue(m_CustomMax, m_MaxDistance);
			m_FixedFollow.distanceMax = validValue2;
			m_FixedFollow.distanceMin = validValue;
			if (m_CustomDis >= 0f)
			{
				SetCameraDis(m_CustomDis);
			}
		}
	}

	public void TriggerFocusEffect(Transform target, Vector3 focusOffset)
	{
		if (!(target == null))
		{
			CinemachineVirtualCamera cinemachineVirtualCamera = cineMachineCamera;
			CinemachinePOV cinemachineComponent = cinemachineVirtualCamera.GetCinemachineComponent<CinemachinePOV>();
			if (cinemachineComponent != null)
			{
				Object.Destroy(cinemachineComponent);
			}
			if (cinemachineVirtualCamera.GetCinemachineComponent<CinemachineComposer>() == null)
			{
				cinemachineVirtualCamera.AddCinemachineComponent<CinemachineComposer>().m_TrackedObjectOffset = focusOffset;
			}
			cineMachineCamera.LookAt = target;
		}
	}

	public void PlayZoomInAnim(float focusFOV, float animTime, Vector3 focusOffset, float focusDistance)
	{
		if (m_FixedFollow != null)
		{
			m_FixedFollow.PlayZoomInAnim(focusFOV, animTime, focusOffset, 0f, 0f, focusDistance);
		}
	}
}
