using Cinemachine;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class CameraActor : StoryActor
{
	[Range(1f, 120f)]
	public float fov = 35f;

	public float dof_near = 0.01f;

	public float dof_far = 4000f;

	public CinemachineVirtualCamera VirtualCamera;

	public void Awake()
	{
		AddBrainCameraListener();
	}

	public override void Init()
	{
		base.Init();
		if (VirtualCamera == null)
		{
			VirtualCamera = gameObject.GetOrAddComponent<CinemachineVirtualCamera>();
		}
		VirtualCamera.Priority = 100;
		VirtualCamera.m_Lens.NearClipPlane = dof_near;
		VirtualCamera.m_Lens.FarClipPlane = dof_far;
		VirtualCamera.m_Lens.FieldOfView = fov;
		VirtualCamera.enabled = true;
		IsLoadCompleted = true;
	}

	public override void Destroy()
	{
		if (!m_IsDestroy)
		{
			m_IsDestroy = true;
			RemoveBrainCameraListener();
		}
	}

	private void AddBrainCameraListener()
	{
		Camera main = Camera.main;
		if (!(main == null))
		{
			CinemachineBrain component = main.GetComponent<CinemachineBrain>();
			if (component != null)
			{
				component.m_CameraActivatedEvent.RemoveListener(OnChangeCameraActive);
				component.m_CameraActivatedEvent.AddListener(OnChangeCameraActive);
			}
		}
	}

	private void RemoveBrainCameraListener()
	{
		Camera main = Camera.main;
		if (!(main == null))
		{
			CinemachineBrain component = main.GetComponent<CinemachineBrain>();
			if (component != null)
			{
				component.m_CameraActivatedEvent.RemoveListener(OnChangeCameraActive);
			}
		}
	}

	private void OnChangeCameraActive(ICinemachineCamera incoming_vcam, ICinemachineCamera outgoing_vcam)
	{
		if (outgoing_vcam != null)
		{
			if (incoming_vcam == VirtualCamera)
			{
				VirtualCamera.Priority = 1000;
			}
			else
			{
				VirtualCamera.Priority = 5;
			}
		}
	}

	public override void OnBeforeSave()
	{
		base.OnBeforeSave();
		if (VirtualCamera != null)
		{
			VirtualCamera.enabled = false;
		}
	}

	public override void OnAfterSave()
	{
		base.OnAfterSave();
		if (VirtualCamera != null)
		{
			VirtualCamera.enabled = true;
		}
	}

	public override string ToString()
	{
		return $"镜头{id}";
	}

	public override void UpdateSetting()
	{
		base.UpdateSetting();
		Tran.localPosition = position;
		Tran.localEulerAngles = eulerAngles;
		VirtualCamera.m_Lens.FieldOfView = fov;
		VirtualCamera.m_Lens.NearClipPlane = dof_near;
		VirtualCamera.m_Lens.FarClipPlane = dof_far;
	}

	public override void Editor_Init()
	{
		base.Editor_Init();
		CinemachineVirtualCamera cinemachineVirtualCamera = CinemachineBrain.SoloCamera as CinemachineVirtualCamera;
		if (cinemachineVirtualCamera != null)
		{
			fov = cinemachineVirtualCamera.m_Lens.FieldOfView;
			dof_near = cinemachineVirtualCamera.m_Lens.NearClipPlane;
			dof_far = cinemachineVirtualCamera.m_Lens.FarClipPlane;
			position = cinemachineVirtualCamera.transform.position;
			eulerAngles = cinemachineVirtualCamera.transform.rotation.eulerAngles;
		}
		else
		{
			fov = 60f;
			dof_near = 1f;
			dof_far = 1000f;
		}
		UpdateSetting();
	}
}
