using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleCamera(GameObject p1) : SingleCamera(p1)
{
	private CinemachineTargetGroup m_battleTargetGroup;

	private float m_battleCameraFieldOfView = 55f;

	private float m_battleCameraElevationAngel = 40f;

	private float m_battleCameraDutch;

	private float m_battleCameraBestAngel;

	public override void Initialize()
	{
		base.Initialize();
		m_battleTargetGroup = m_root.GetComponentInChildren<CinemachineTargetGroup>();
		m_virtualCamera.m_Lens.FieldOfView = m_battleCameraFieldOfView;
		m_virtualCamera.m_Lens.Dutch = m_battleCameraDutch;
	}

	public override void Tick(float p1)
	{
		base.Tick(p1);
		if (MainCamera != null)
		{
			AudioPlayUtility.Set3DListener(MainCamera.transform.position, MainCamera.transform.rotation);
		}
	}

	public void InitBattleVirtualCamera(float p1, Transform p2, CharacterLookAtBinder p3, float p4, Transform p5, CharacterLookAtBinder p6, float p7)
	{
		m_battleCameraBestAngel = p1;
		m_virtualCamera.transform.localEulerAngles = new Vector3(m_battleCameraElevationAngel, m_battleCameraBestAngel, 0f);
		if (p2 == null || p5 == null)
		{
			m_battleTargetGroup.m_Targets = null;
			return;
		}
		CinamachineCameraSettingData.BattleCameraTargetGroup battleCameraTargetGroup = CinamachineCameraSettingData.Instance.SettingData.m_battleCameraTargetGroup;
		int num = 2;
		List<Transform> list = null;
		if (p3 != null && p3.OtherLookAtBinders.Length != 0)
		{
			list = new List<Transform>();
			Transform[] otherLookAtBinders = p3.OtherLookAtBinders;
			foreach (Transform transform in otherLookAtBinders)
			{
				if (transform != null)
				{
					num++;
					list.Add(transform);
				}
			}
		}
		List<Transform> list2 = null;
		if (p6 != null && p6.OtherLookAtBinders.Length != 0)
		{
			list2 = new List<Transform>();
			Transform[] otherLookAtBinders = p6.OtherLookAtBinders;
			foreach (Transform transform2 in otherLookAtBinders)
			{
				if (transform2 != null)
				{
					num++;
					list2.Add(transform2);
				}
			}
		}
		m_battleTargetGroup.m_Targets = new CinemachineTargetGroup.Target[num];
		int num2 = 0;
		m_battleTargetGroup.m_Targets[num2].weight = ((battleCameraTargetGroup != null && battleCameraTargetGroup.m_targets.Length != 0) ? battleCameraTargetGroup.m_targets[0].m_weight : 1f);
		m_battleTargetGroup.m_Targets[num2].target = p2.transform;
		m_battleTargetGroup.m_Targets[num2++].radius = p4;
		if (list != null)
		{
			foreach (Transform item in list)
			{
				m_battleTargetGroup.m_Targets[num2].weight = ((battleCameraTargetGroup != null && battleCameraTargetGroup.m_targets.Length != 0) ? battleCameraTargetGroup.m_targets[0].m_weight : 1f);
				m_battleTargetGroup.m_Targets[num2].target = item;
				m_battleTargetGroup.m_Targets[num2++].radius = p4;
			}
		}
		m_battleTargetGroup.m_Targets[num2].weight = ((battleCameraTargetGroup != null && battleCameraTargetGroup.m_targets.Length > 1) ? battleCameraTargetGroup.m_targets[1].m_weight : 1f);
		m_battleTargetGroup.m_Targets[num2].target = p5.transform;
		m_battleTargetGroup.m_Targets[num2++].radius = p7;
		if (list2 == null)
		{
			return;
		}
		foreach (Transform item2 in list2)
		{
			m_battleTargetGroup.m_Targets[num2].weight = ((battleCameraTargetGroup != null && battleCameraTargetGroup.m_targets.Length > 1) ? battleCameraTargetGroup.m_targets[1].m_weight : 1f);
			m_battleTargetGroup.m_Targets[num2].target = item2;
			m_battleTargetGroup.m_Targets[num2++].radius = p7;
		}
	}

	[Obsolete("测试使用")]
	public void InitBattleVirtualCamera(float p1, params Transform[] p2)
	{
		m_battleCameraBestAngel = p1;
		m_virtualCamera.transform.localEulerAngles = new Vector3(m_battleCameraElevationAngel, m_battleCameraBestAngel, 0f);
		if (p2 == null || p2.Length == 0)
		{
			m_battleTargetGroup.m_Targets = null;
			return;
		}
		m_battleTargetGroup.m_Targets = new CinemachineTargetGroup.Target[p2.Length];
		CinamachineCameraSettingData.BattleCameraTargetGroup battleCameraTargetGroup = CinamachineCameraSettingData.Instance.SettingData.m_battleCameraTargetGroup;
		for (int i = 0; i < p2.Length; i++)
		{
			m_battleTargetGroup.m_Targets[i] = new CinemachineTargetGroup.Target
			{
				target = p2[i],
				weight = 1f,
				radius = 0f
			};
			if (battleCameraTargetGroup != null && battleCameraTargetGroup.m_targets.Length > i)
			{
				m_battleTargetGroup.m_Targets[i].weight = battleCameraTargetGroup.m_targets[i].m_weight;
				m_battleTargetGroup.m_Targets[i].radius = battleCameraTargetGroup.m_targets[i].m_radius;
			}
		}
	}

	public Vector3 GetTargetGroupCenter()
	{
		return m_battleTargetGroup.BoundingBox.center;
	}

	public void InitializeDefaultValue(CinamachineCameraSettingData.BattleCameraPositionSetting p1)
	{
		CinamachineCameraSettingData.CameraSettingData settingData = CinamachineCameraSettingData.Instance.SettingData;
		m_battleCameraFieldOfView = settingData?.m_cameraBasicSetting.m_battleCameraFieldOfView ?? 55f;
		m_battleCameraElevationAngel = 20f;
		m_battleCameraDutch = 0f;
		if (settingData != null)
		{
			m_battleCameraElevationAngel = p1.m_battleCameraElevationAngel;
			m_battleCameraDutch = p1.m_battleCameraDutch;
			if (m_virtualCamera != null)
			{
				m_virtualCamera.m_Lens.FieldOfView = m_battleCameraFieldOfView;
				m_virtualCamera.m_Lens.Dutch = m_battleCameraDutch;
			}
		}
	}
}
