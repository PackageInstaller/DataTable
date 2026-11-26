using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DefaultBoneControl : MonoBehaviour
{
	public bool isDefalut;

	public Quaternion defaultRot;

	public GameObject obj;

	public bool forceUpdateEveryFrame;

	private bool m_CanUpdate;

	private Transform m_objTransform;

	private Transform m_defaultTransform;

	private static List<DefaultBoneControl> s_ActiveControls = new List<DefaultBoneControl>();

	private static bool s_IsUpdateRegistered = false;

	private static int s_CurrentBatchIndex = 0;

	private static float BATCH_PERCENTAGE = -1f;

	private static int s_CurrentBatchSize = 1;

	private void Awake()
	{
		if (obj != null)
		{
			m_CanUpdate = true;
			m_objTransform = obj.transform;
			m_defaultTransform = transform;
			if (defaultRot.Equals(default))
			{
				defaultRot = Quaternion.identity;
			}
		}
		if (!isDefalut)
		{
			enabled = false;
		}
		CheckAndSetForceUpdateFlag();
		if (BATCH_PERCENTAGE == -1f)
		{
			BATCH_PERCENTAGE = 1f;
			switch (DeviceGradingManager.deviceGrade)
			{
			case DeviceGradingManager.EDeviceGrade.Ultra:
				BATCH_PERCENTAGE = 1f;
				break;
			case DeviceGradingManager.EDeviceGrade.High:
				BATCH_PERCENTAGE = 0.5f;
				break;
			case DeviceGradingManager.EDeviceGrade.Medium:
				BATCH_PERCENTAGE = 0.3f;
				break;
			case DeviceGradingManager.EDeviceGrade.Low:
				BATCH_PERCENTAGE = 0.1f;
				break;
			}
		}
	}

	private void CheckAndSetForceUpdateFlag()
	{
		forceUpdateEveryFrame = transform.childCount > 0;
	}

	private void OnEnable()
	{
		if (isDefalut && m_CanUpdate)
		{
			if (!s_ActiveControls.Contains(this))
			{
				s_ActiveControls.Add(this);
			}
			s_CurrentBatchSize = Mathf.Max(1, Mathf.CeilToInt((float)s_ActiveControls.Count * BATCH_PERCENTAGE));
			if (!s_IsUpdateRegistered)
			{
				UpdateSource.AddLateUpdateEventHandler(OnGlobalUpdate, "DefaultBoneControl_Global");
				s_IsUpdateRegistered = true;
			}
		}
		CheckAndSetForceUpdateFlag();
	}

	private void OnDisable()
	{
		if (s_ActiveControls.Contains(this))
		{
			s_ActiveControls.Remove(this);
		}
		if (s_ActiveControls.Count == 0 && s_IsUpdateRegistered)
		{
			UpdateSource.RemoveLateUpdateEventHandler(OnGlobalUpdate);
			s_IsUpdateRegistered = false;
		}
		else
		{
			s_CurrentBatchSize = Mathf.Max(1, Mathf.CeilToInt((float)s_ActiveControls.Count * BATCH_PERCENTAGE));
		}
	}

	public void UpdateTransform()
	{
		m_defaultTransform.rotation = m_objTransform.rotation * defaultRot;
	}

	private static void OnGlobalUpdate()
	{
		if (BATCH_PERCENTAGE == -1f)
		{
			return;
		}
		int num = s_CurrentBatchIndex;
		for (int i = num; i < s_CurrentBatchSize + num; i++)
		{
			if (s_CurrentBatchIndex >= s_ActiveControls.Count)
			{
				break;
			}
			s_ActiveControls.get_Item(s_CurrentBatchIndex).CheckAndSetForceUpdateFlag();
			s_ActiveControls.get_Item(s_CurrentBatchIndex).UpdateTransform();
			s_CurrentBatchIndex++;
		}
		for (int j = 0; j < s_ActiveControls.Count; j++)
		{
			if ((j < num || j >= s_CurrentBatchIndex) && s_ActiveControls.get_Item(j).forceUpdateEveryFrame)
			{
				s_ActiveControls.get_Item(j).UpdateTransform();
			}
		}
		if (s_CurrentBatchIndex >= s_ActiveControls.Count)
		{
			s_CurrentBatchIndex = 0;
		}
	}

	private void OnDestroy()
	{
		if (s_ActiveControls.Contains(this))
		{
			s_ActiveControls.Remove(this);
		}
		if (s_ActiveControls.Count == 0 && s_IsUpdateRegistered)
		{
			UpdateSource.RemoveLateUpdateEventHandler(OnGlobalUpdate);
			s_IsUpdateRegistered = false;
		}
	}

	public void OnChildrenChanged()
	{
		CheckAndSetForceUpdateFlag();
	}
}
