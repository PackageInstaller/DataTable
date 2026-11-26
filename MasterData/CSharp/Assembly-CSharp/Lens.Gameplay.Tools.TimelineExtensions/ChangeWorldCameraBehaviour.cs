using System;
using System.ComponentModel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[Serializable]
[DisplayName("切镜头")]
public class ChangeWorldCameraBehaviour : TimelineSpanBehaviour
{
	[WorldCameraPopup]
	public int configId;

	public float cutInTime;

	public bool exit = true;

	public float cutOutTime;

	private bool exited;

	public override void OnActionStart()
	{
		if (Application.isPlaying && AzurWorld.WorldCameraMgr != null)
		{
			AzurWorld.WorldCameraMgr.ChangeToCamera(m_Binding as Transform, configId, cutInTime);
		}
	}

	public override void PrepareFrame(Playable playable, FrameData info)
	{
		base.PrepareFrame(playable, info);
		if (playable.GetTime() > playable.GetDuration() - (double)cutOutTime)
		{
			OnActionStop();
		}
	}

	public override void OnActionStop()
	{
		if (Application.isPlaying && AzurWorld.WorldCameraMgr != null && exit)
		{
			AzurWorld.WorldCameraMgr.ExitCamera(cutOutTime);
		}
	}
}
