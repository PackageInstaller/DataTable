using System.Collections.Generic;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.WorldCommonCamera;

public class MultiSequenceComponent : CameraComponent
{
	private WorldCameraContext Ctx;

	private WorldCommonCameraTacticsManager m_Host;

	private readonly Queue<WorldCameraInfo> m_CameraQueue = new Queue<WorldCameraInfo>();

	private bool m_BeginMulti;

	public bool IsBegun => m_BeginMulti;

	public int Count => m_CameraQueue.Count;

	public void SetHost(WorldCommonCameraTacticsManager host)
	{
		m_Host = host;
	}

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		if (option is WorldCameraContext ctx)
		{
			Ctx = ctx;
		}
		m_BeginMulti = false;
		m_CameraQueue.Clear();
	}

	public WorldCameraInfo PeekCurrent()
	{
		if (m_CameraQueue.Count <= 0)
		{
			return null;
		}
		return m_CameraQueue.Peek();
	}

	public void Enqueue(WorldCameraInfo info)
	{
		m_CameraQueue.Enqueue(info);
	}

	public void Clear()
	{
		m_CameraQueue.Clear();
		m_BeginMulti = false;
	}

	public bool TryGoToNext()
	{
		if (m_CameraQueue.Count == 0)
		{
			m_BeginMulti = false;
			return false;
		}
		m_BeginMulti = true;
		return true;
	}

	public void ResetState()
	{
		m_CameraQueue.Clear();
		m_BeginMulti = false;
	}

	public override void WorldUpdate(float dt)
	{
		if (Ctx != null && Ctx.Enable)
		{
			TryNextCamera(dt);
		}
	}

	private void TryNextCamera(float deltaTime)
	{
		if (!m_BeginMulti || m_CameraQueue.Count == 0 || Ctx.lookAtBlending || Ctx.followResult.IsBlending)
		{
			return;
		}
		WorldCameraInfo worldCameraInfo = m_CameraQueue.Peek();
		worldCameraInfo.waitTime -= deltaTime;
		if (worldCameraInfo.waitTime > 0f)
		{
			return;
		}
		m_CameraQueue.Dequeue();
		if (m_CameraQueue.Count > 0)
		{
			WorldCameraInfo worldCameraInfo2 = m_CameraQueue.Peek();
			float num = worldCameraInfo2.blendInTime + worldCameraInfo.blendOutTime;
			if (worldCameraInfo2.cameraMode == EWorldCameraMode.DollyTrack)
			{
				m_Host.ChangeDollyTrack(worldCameraInfo2, num);
				return;
			}
			m_Host.StopDollyTrack();
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("BlendStyle", new List<WorldCameraConst.EBlendStyle> { worldCameraInfo2.blendStyle });
			commonArgs.SetValue("cameraArmDirType", new List<ECameraArmDirType> { worldCameraInfo2.cameraArmDirType });
			commonArgs.SetValue("cameraArmRotation", new List<Quaternion> { worldCameraInfo2.cameraDirOffset });
			if (worldCameraInfo2.cameraMode == EWorldCameraMode.Free)
			{
				Vector3 vector = worldCameraInfo2.cameraRotation * Vector3.forward;
				m_Host.ChangeFollowTarget(null, worldCameraInfo2.cameraPosition, 0.001f, num, commonArgs);
				m_Host.ChangeLookAtTarget(null, worldCameraInfo2.cameraPosition + vector, num, commonArgs);
			}
			else
			{
				m_Host.ChangeFollowTarget(Ctx.Follow, worldCameraInfo2.targetOffset, worldCameraInfo2.sight, num, commonArgs);
				m_Host.ChangeLookAtTarget(Ctx.LookAt, worldCameraInfo2.lookAtOffset, num, commonArgs);
			}
			m_Host.ChangeFov(worldCameraInfo2.fov, num);
			if (num > 0f)
			{
				CameraManager.SetBrainBlendStyle(WorldCameraConst.ToCinemachineBlendType(worldCameraInfo2.blendStyle));
				CameraManager.SetBrainBlendTime(num);
			}
			else
			{
				CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
			}
		}
		else if (!CameraManager.IsBlending)
		{
			AzurWorld.WorldCameraMgr.Dispatch(EWorlcCameraEvent.CameraChangeFinished);
		}
	}
}
