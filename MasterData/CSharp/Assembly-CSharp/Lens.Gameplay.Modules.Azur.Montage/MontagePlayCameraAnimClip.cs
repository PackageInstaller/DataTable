using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontagePlayCameraAnimClip : MontageClip
{
	public override void OnEnter()
	{
		AzurWorld.MultiTeamMgr.BlockAcceptInviteByTimeline(block: true);
		MontagePlayCameraAnimClipData montagePlayCameraAnimClipData = m_clipData as MontagePlayCameraAnimClipData;
		CinemachineVirtualCamera cinemachineVirtualCamera = Track.Binding as CinemachineVirtualCamera;
		cinemachineVirtualCamera.gameObject.SetActive(value: true);
		if (!Application.isPlaying || AzurWorld.WorldCameraMgr == null)
		{
			cinemachineVirtualCamera.enabled = true;
			return;
		}
		cinemachineVirtualCamera.enabled = false;
		AzurWorld.WorldCameraMgr.PlayTraceCameraAnim(cinemachineVirtualCamera, -1f, montagePlayCameraAnimClipData.cutInTime, montagePlayCameraAnimClipData.cutOutTime);
	}

	public override void OnLeave()
	{
		MontagePlayCameraAnimClipData montagePlayCameraAnimClipData = m_clipData as MontagePlayCameraAnimClipData;
		CinemachineVirtualCamera cinemachineVirtualCamera = Track.Binding as CinemachineVirtualCamera;
		cinemachineVirtualCamera.gameObject.SetActive(value: false);
		if (!Application.isPlaying || AzurWorld.WorldCameraMgr == null)
		{
			cinemachineVirtualCamera.enabled = false;
		}
		else
		{
			cinemachineVirtualCamera.enabled = false;
			AzurWorld.WorldCameraMgr.StopCameraAnim(montagePlayCameraAnimClipData.cutOutTime, WorldCameraConst.EBlendStyle.EaseInOut);
		}
		AzurWorld.MultiTeamMgr.BlockAcceptInviteByTimeline(block: false);
	}
}
