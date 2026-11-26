using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldCameraAnimTacticsManager : NewCameraTacticsBase
{
	private CameraAnimInfo m_RunTimeInfo = new CameraAnimInfo();

	private CinemachineBlendDefinition m_DefaultBlend;

	public Vector3 CurrentPosition
	{
		get
		{
			return cineMachineCamera.transform.position;
		}
		private set
		{
			cineMachineCamera.transform.position = value;
		}
	}

	public Quaternion CurrentRotation
	{
		get
		{
			return cineMachineCamera.transform.rotation;
		}
		private set
		{
			cineMachineCamera.transform.rotation = value;
		}
	}

	public float CurrentFOV
	{
		get
		{
			return cineMachineCamera.m_Lens.FieldOfView;
		}
		private set
		{
			cineMachineCamera.m_Lens.FieldOfView = value;
		}
	}

	public CameraAnimInfo RunTimeInfo => m_RunTimeInfo;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		m_DefaultBlend = CameraManager.GetMainCameraBrain().m_DefaultBlend;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_RunTimeInfo.Clear();
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.ReSetDefaultListenerTransformation, null);
	}

	public override bool CanFlotGunFollow()
	{
		return false;
	}

	public override void OnSwitchEnterFinish()
	{
		base.OnSwitchEnterFinish();
		CameraManager.SetBrainBlendStyle(m_DefaultBlend.m_Style);
		CameraManager.SetBrainBlendTime(m_DefaultBlend.m_Time);
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
		if (CameraManager.GetLastTactics() == this)
		{
			m_RunTimeInfo.Clear();
		}
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		if (CameraManager.GetLastTactics() == this)
		{
			CameraManager.SetBrainBlendStyle(m_DefaultBlend.m_Style);
			CameraManager.SetBrainBlendTime(m_DefaultBlend.m_Time);
		}
		AzurWorld.WorldCameraMgr.Dispatch(EWorlcCameraEvent.CameraAnimExit);
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.SetDefaultListenerTransformation, null);
	}

	public bool PlayTraceCameraAnim(object trace, float duration, CommonArgs args)
	{
		if (IsPlaying())
		{
			return false;
		}
		if (trace is CinemachineVirtualCamera tracedCamera)
		{
			m_RunTimeInfo.tracedCamera = tracedCamera;
		}
		else
		{
			if (!(trace is Transform tracedBone))
			{
				return false;
			}
			m_RunTimeInfo.tracedBone = tracedBone;
		}
		m_RunTimeInfo.duration = duration;
		m_RunTimeInfo.time = 0f;
		m_RunTimeInfo.stayEnd = args.GetValueOrDefault("StayEnd", defaultT: false);
		m_RunTimeInfo.enterDuration = args.GetValueOrDefault("EnterDuration", 0f);
		m_RunTimeInfo.enterBlendStyle = args.GetValueOrDefault("EnterBlendStyle", WorldCameraConst.EBlendStyle.CutIn);
		m_RunTimeInfo.exitDuration = args.GetValueOrDefault("ExitDuration", 0f);
		m_RunTimeInfo.exitBlendStyle = args.GetValueOrDefault("ExitBlendStyle", WorldCameraConst.EBlendStyle.CutIn);
		m_RunTimeInfo.isPlaying = true;
		CameraManager.SetBrainBlendStyle(WorldCameraConst.ToCinemachineBlendType(m_RunTimeInfo.enterBlendStyle));
		CameraManager.SetBrainBlendTime(m_RunTimeInfo.enterDuration);
		if (CameraManager.mainCamera != null)
		{
			CurrentPosition = CameraManager.mainCamera.transform.position;
			CurrentRotation = CameraManager.mainCamera.transform.rotation;
		}
		WorldUpdate(0f);
		return true;
	}

	public bool PlayCameraAnim(int configId)
	{
		if (IsPlaying())
		{
			return false;
		}
		m_RunTimeInfo.isPlaying = true;
		return true;
	}

	public bool IsPlaying()
	{
		return m_RunTimeInfo.isPlaying;
	}

	public void WorldUpdate(float deltaTime)
	{
		if (IsPlaying())
		{
			m_RunTimeInfo.time += deltaTime;
			if (m_RunTimeInfo.tracedCamera != null)
			{
				Transform transform = m_RunTimeInfo.tracedCamera.transform;
				CurrentRotation = transform.rotation;
				CurrentPosition = transform.position;
				CurrentFOV = m_RunTimeInfo.tracedCamera.m_Lens.FieldOfView;
			}
			else if (m_RunTimeInfo.tracedBone != null)
			{
				Transform tracedBone = m_RunTimeInfo.tracedBone;
				CurrentRotation = tracedBone.rotation;
				CurrentPosition = tracedBone.position;
			}
			else
			{
				_ = m_RunTimeInfo.configId;
				_ = 0;
			}
			CheckComplete();
		}
	}

	private void CheckComplete()
	{
		if (m_RunTimeInfo.duration >= 0f && m_RunTimeInfo.time >= m_RunTimeInfo.duration && !m_RunTimeInfo.stayEnd)
		{
			AzurWorld.WorldCameraMgr.StopCameraAnim(m_RunTimeInfo.exitDuration, m_RunTimeInfo.exitBlendStyle);
			m_RunTimeInfo.Clear();
		}
	}
}
