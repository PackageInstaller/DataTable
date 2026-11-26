using System;
using System.ComponentModel;
using Cinemachine;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[Serializable]
[DisplayName("镜头动画")]
public class PlayCameraAnimBehaviour : TimelineSpanBehaviour
{
	public float cutInTime;

	public float cutOutTime;

	public override void OnActionStart()
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = m_Binding as CinemachineVirtualCamera;
		cinemachineVirtualCamera.gameObject.SetActive(value: true);
		if (!Application.isPlaying || AzurWorld.WorldCameraMgr == null)
		{
			cinemachineVirtualCamera.enabled = true;
			return;
		}
		cinemachineVirtualCamera.enabled = false;
		AzurWorld.MultiTeamMgr.BlockAcceptInviteByTimeline(block: true);
		AzurWorld.WorldCameraMgr.PlayTraceCameraAnim(m_Binding, -1f, cutInTime, cutOutTime);
	}

	public override void OnActionStop()
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = m_Binding as CinemachineVirtualCamera;
		cinemachineVirtualCamera.gameObject.SetActive(value: false);
		if (!Application.isPlaying || AzurWorld.WorldCameraMgr == null)
		{
			cinemachineVirtualCamera.enabled = false;
			return;
		}
		cinemachineVirtualCamera.enabled = false;
		AzurWorld.WorldCameraMgr.StopCameraAnim(cutOutTime, WorldCameraConst.EBlendStyle.EaseInOut);
		AzurWorld.MultiTeamMgr.BlockAcceptInviteByTimeline(block: false);
	}

	public override void OnActionUpdate(float curTime)
	{
	}
}
