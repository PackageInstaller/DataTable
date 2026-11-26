using System;
using Lens.Framework.Managers;
using UnityEngine;

[Serializable]
public class LUICameraCtrl : MonoBehaviour
{
	private CameraStatus oldStatus = new CameraStatus();

	public CameraStatus newStatus = new CameraStatus();

	[Range(0.01f, 180f)]
	public float FOV_AnimRefer = 10f;

	private bool isDirty = true;

	private Camera m_Camera;

	private Camera Camera
	{
		get
		{
			if (m_Camera == null && CameraManager.uiCamera != null)
			{
				m_Camera = CameraManager.uiCamera;
			}
			return m_Camera;
		}
	}

	private void UpdateCamera()
	{
		newStatus.SetCamera(Camera);
	}

	private void ResetCamera()
	{
		oldStatus.SetCamera(Camera);
	}

	private void OnEnable()
	{
		oldStatus.SetValue(Camera);
		newStatus.FOV = FOV_AnimRefer;
		UpdateCamera();
		isDirty = false;
	}

	private void OnValidate()
	{
		if (!isDirty)
		{
			newStatus.FOV = FOV_AnimRefer;
			UpdateCamera();
		}
	}

	private void OnDidApplyAnimationProperties()
	{
		if (!isDirty)
		{
			newStatus.FOV = FOV_AnimRefer;
			UpdateCamera();
		}
	}

	private void OnDisable()
	{
		ResetCamera();
		isDirty = true;
	}
}
