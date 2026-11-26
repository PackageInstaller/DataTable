using System;
using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessDormCameraActor : DormProcessActor, IDormProcessActorDynaPara
{
	[Range(1f, 120f)]
	public float fov = 23f;

	public float dof_near = 0.1f;

	public float dof_far = 5000f;

	public CinemachineVirtualCamera VirtualCamera;

	private Action m_OnLoadComplete;

	public DormProcessCameraAnimancerControl control { get; private set; }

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
		m_OnLoadComplete?.Invoke();
		control = gameObject.GetOrAddComponent<DormProcessCameraAnimancerControl>();
		control.CheckActorLoaded();
	}

	public override void Destroy()
	{
		if (!m_IsDestroy)
		{
			m_IsDestroy = true;
			m_OnLoadComplete = null;
			RemoveBrainCameraListener();
		}
	}

	private void AddBrainCameraListener()
	{
		CinemachineBrain component = Camera.main.GetComponent<CinemachineBrain>();
		if (component != null)
		{
			component.m_CameraActivatedEvent.RemoveListener(OnChangeCameraActive);
			component.m_CameraActivatedEvent.AddListener(OnChangeCameraActive);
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

	public void OnDynaBindTrackPara(IDormProcessTrackParam trackParams)
	{
		if (trackParams.TrackType == EDormProcessTrackType.DormCamera)
		{
			DormProcessDormCameraTrackParam dormProcessDormCameraTrackParam = (DormProcessDormCameraTrackParam)(object)trackParams;
			if (dormProcessDormCameraTrackParam.IsHasPos)
			{
				transform.parent.position = dormProcessDormCameraTrackParam.CameraPos;
				transform.parent.rotation = Quaternion.Euler(dormProcessDormCameraTrackParam.CameraRot);
			}
		}
	}

	public void OnChangeCameraActive(bool isActive)
	{
		if (isActive && CameraManager.IsCurrentCamera(ECameraType.Story))
		{
			CameraManager.DeactivateTactics(ECameraType.Story);
		}
		VirtualCamera.enabled = isActive;
	}

	public void AddLoadCompleteAction(Action cb)
	{
		m_OnLoadComplete = (Action)Delegate.Combine(m_OnLoadComplete, cb);
	}

	public void RemoveLoadCompleteAction(Action cb)
	{
		m_OnLoadComplete = (Action)Delegate.Remove(m_OnLoadComplete, cb);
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
		control = gameObject.GetOrAddComponent<DormProcessCameraAnimancerControl>();
	}
}
