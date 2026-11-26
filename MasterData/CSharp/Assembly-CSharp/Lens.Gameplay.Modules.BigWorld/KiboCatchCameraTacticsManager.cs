using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiboCatchCameraTacticsManager : NewCameraTacticsBase
{
	private KiboCatchAdsorbExtension m_adsorbExtension;

	private bool m_adsorbActive;

	private bool m_adsorbAngleInit;

	private bool m_adsorbEntering;

	private Vector3 m_adsorbTargetPos;

	private float m_adsorbFollowDamp;

	private float m_adsorbEnterDuration;

	private float m_adsorbEnterElapsed;

	private float m_adsorbEnterStartYaw;

	private float m_adsorbEnterStartPitch;

	private float m_adsorbYaw;

	private float m_adsorbPitch;

	private bool m_attractionActive;

	private Vector3 m_attractionTargetPos;

	private float m_attractionStrength;

	private bool hasHandTarget;

	private Transform m_handTarget;

	private Vector3 m_targetOffset;

	internal bool HasAdsorbCameraTarget
	{
		get
		{
			if (!m_adsorbActive)
			{
				return m_attractionActive;
			}
			return true;
		}
	}

	public Transform handTarget => m_handTarget;

	public void SetAdsorbTarget(Vector3 worldPos, float followDamp)
	{
		m_adsorbTargetPos = worldPos;
		m_adsorbFollowDamp = followDamp;
		if (!m_adsorbActive)
		{
			EnterAdsorbTarget(worldPos, followDamp, 0f);
		}
	}

	public void EnterAdsorbTarget(Vector3 worldPos, float followDamp, float enterDuration)
	{
		m_adsorbTargetPos = worldPos;
		m_adsorbFollowDamp = followDamp;
		m_adsorbEnterDuration = Mathf.Max(0f, enterDuration);
		m_adsorbEnterElapsed = 0f;
		m_adsorbEntering = m_adsorbEnterDuration > 0.0001f;
		if (!m_adsorbActive)
		{
			m_adsorbActive = true;
			if (pov != null)
			{
				pov.m_HorizontalAxis.Reset();
				pov.m_VerticalAxis.Reset();
				pov.m_HorizontalAxis.m_MaxSpeed = 0f;
				pov.m_VerticalAxis.m_MaxSpeed = 0f;
			}
		}
		if (!(pov == null))
		{
			m_adsorbEnterStartYaw = pov.m_HorizontalAxis.Value;
			m_adsorbEnterStartPitch = pov.m_VerticalAxis.Value;
			m_adsorbYaw = m_adsorbEnterStartYaw;
			m_adsorbPitch = m_adsorbEnterStartPitch;
			m_adsorbAngleInit = m_adsorbEntering;
		}
	}

	private bool TryGetTargetAngles(Vector3 worldPos, Vector3 cameraPosition, out float targetYaw, out float targetPitch)
	{
		targetYaw = 0f;
		targetPitch = 0f;
		if (pov == null)
		{
			return false;
		}
		Vector3 vector = worldPos - cameraPosition;
		if (vector.sqrMagnitude <= 0.0001f)
		{
			return false;
		}
		Vector3 normalized = vector.normalized;
		targetYaw = Mathf.Atan2(normalized.x, normalized.z) * 57.29578f;
		targetPitch = (0f - Mathf.Asin(Mathf.Clamp(normalized.y, -1f, 1f))) * 57.29578f;
		return true;
	}

	public void SetAttractionTarget(Vector3 worldPos, float strength)
	{
		m_attractionActive = true;
		m_attractionTargetPos = worldPos;
		m_attractionStrength = Mathf.Max(0f, strength);
	}

	public void ClearAttractionTarget()
	{
		m_attractionActive = false;
		m_attractionStrength = 0f;
	}

	public void ClearAdsorbTarget()
	{
		if (m_adsorbActive)
		{
			m_adsorbActive = false;
			m_adsorbEntering = false;
			if (pov != null)
			{
				pov.m_HorizontalAxis.Reset();
				pov.m_VerticalAxis.Reset();
				pov.m_HorizontalAxis.m_MaxSpeed = DefaultHorizontalMaxSpeed;
				pov.m_VerticalAxis.m_MaxSpeed = DefaultVerticalMaxSpeed;
			}
		}
	}

	private void ForwardRawInputToPetCatch()
	{
		if (!(inputProvider == null))
		{
			RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
			if (realTimePetCatchInstance != null && realTimePetCatchInstance.IsActive)
			{
				realTimePetCatchInstance.OnAimAssistRawInput(inputProvider.LastAxisValue.x, inputProvider.LastAxisValue.y);
			}
		}
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		m_adsorbExtension = cineMachineCamera.GetComponent<KiboCatchAdsorbExtension>();
		if (m_adsorbExtension == null)
		{
			m_adsorbExtension = cineMachineCamera.gameObject.AddComponent<KiboCatchAdsorbExtension>();
		}
		m_adsorbExtension.Bind(this);
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
		LoadKiboCatchCameraSpeedAndDampingSettings();
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
		ClearAdsorbTarget();
		ClearAttractionTarget();
	}

	public void LoadKiboCatchCameraSpeedAndDampingSettings()
	{
		int settingValue = GameSettingManager.GetSettingValue(SettingType.CameraSpeed, 0);
		IReadOnlyList<int> readOnlyList = NewCameraTacticsBase.QueryCameraSpeedList(GameClientConstType.CATCH_CAMERA_SPEED, GameClientConstType.CATCH_CAMERA_SPEED_GAMEPAD);
		if (settingValue < 1)
		{
			MJLog.LogError("相机速度档位异常");
			return;
		}
		if (readOnlyList == null || settingValue > readOnlyList.Count)
		{
			MJLog.LogError("相机速度数值配置异常");
			return;
		}
		float num = (float)readOnlyList.get_Item(settingValue - 1) * 0.01f;
		SetCameraSpeed(num, isDefalut: true);
		int settingValue2 = GameSettingManager.GetSettingValue(SettingType.SoftCamera, 0);
		IReadOnlyList<IReadOnlyList<int>> readOnlyList2 = TDGameClientTable.GetData("SOFT_CAMERA_SET").listListVal();
		IReadOnlyList<IReadOnlyList<int>> readOnlyList3 = TDGameClientTable.GetData("SOFT_CAMERA_TIME").listListVal();
		IReadOnlyList<int> readOnlyList4 = readOnlyList2.get_Item(settingValue2);
		IReadOnlyList<int> readOnlyList5 = readOnlyList3.get_Item(settingValue2);
		SetDamping((float)readOnlyList4.get_Item(0) * 0.01f, (float)readOnlyList4.get_Item(1) * 0.01f, (float)readOnlyList4.get_Item(2) * 0.01f, (float)readOnlyList5.get_Item(0) * 0.01f, (float)readOnlyList5.get_Item(1) * 0.01f);
	}

	public void SetHandTarget(Transform handTarget, Vector3 targetOffset)
	{
		hasHandTarget = handTarget != null;
		m_handTarget = handTarget;
		m_targetOffset = targetOffset;
	}

	public void SetHandTargetOffset(Vector3 targetOffset)
	{
		m_targetOffset = targetOffset;
	}

	internal bool UpdateAdsorbAfterBody(Vector3 cameraPosition, float deltaTime)
	{
		if (pov == null)
		{
			return false;
		}
		bool result = false;
		float num = Mathf.Max(0f, deltaTime);
		if (m_attractionActive && TryGetTargetAngles(m_attractionTargetPos, cameraPosition, out var targetYaw, out var targetPitch))
		{
			float t = 1f - Mathf.Exp((0f - m_attractionStrength) * num);
			pov.m_HorizontalAxis.Value = Mathf.LerpAngle(pov.m_HorizontalAxis.Value, targetYaw, t);
			pov.m_VerticalAxis.Value = Mathf.Lerp(pov.m_VerticalAxis.Value, targetPitch, t);
			result = true;
		}
		if (!m_adsorbActive || !TryGetTargetAngles(m_adsorbTargetPos, cameraPosition, out var targetYaw2, out var targetPitch2))
		{
			return result;
		}
		if (m_adsorbEntering)
		{
			m_adsorbEnterElapsed += num;
			float num2 = Mathf.Clamp01(m_adsorbEnterElapsed / m_adsorbEnterDuration);
			float num3 = 1f - num2;
			float t2 = 1f - num3 * num3 * num3;
			m_adsorbYaw = Mathf.LerpAngle(m_adsorbEnterStartYaw, targetYaw2, t2);
			m_adsorbPitch = Mathf.Lerp(m_adsorbEnterStartPitch, targetPitch2, t2);
			if (num2 >= 1f)
			{
				m_adsorbEntering = false;
			}
		}
		else
		{
			if (!m_adsorbAngleInit)
			{
				m_adsorbYaw = targetYaw2;
				m_adsorbPitch = targetPitch2;
				m_adsorbAngleInit = true;
			}
			float t3 = ((m_adsorbFollowDamp <= 0.0001f) ? 1f : (1f - Mathf.Exp((0f - num) / m_adsorbFollowDamp)));
			m_adsorbYaw = Mathf.LerpAngle(m_adsorbYaw, targetYaw2, t3);
			m_adsorbPitch = Mathf.Lerp(m_adsorbPitch, targetPitch2, t3);
		}
		pov.m_HorizontalAxis.Value = m_adsorbYaw;
		pov.m_VerticalAxis.Value = m_adsorbPitch;
		return true;
	}

	internal Quaternion GetAdsorbPovOrientation(Vector3 referenceUp)
	{
		Quaternion quaternion = Quaternion.Euler(pov.m_VerticalAxis.Value, pov.m_HorizontalAxis.Value, 0f);
		Transform parent = cineMachineCamera.transform.parent;
		if (!(parent != null))
		{
			return Quaternion.FromToRotation(Vector3.up, referenceUp) * quaternion;
		}
		return parent.rotation * quaternion;
	}

	public override void Update()
	{
		base.Update();
		ForwardRawInputToPetCatch();
		if (hasHandTarget)
		{
			m_handTarget.position = cineMachineCamera.State.FinalPosition + cineMachineCamera.State.FinalOrientation * m_targetOffset;
		}
	}
}
