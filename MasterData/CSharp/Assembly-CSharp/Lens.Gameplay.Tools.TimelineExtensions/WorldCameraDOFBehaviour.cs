using System;
using System.ComponentModel;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[Serializable]
[DisplayName("相机虚化")]
public class WorldCameraDOFBehaviour : TimelineSpanBehaviour
{
	[Min(0.1f)]
	public float focusDistance;

	[Range(1f, 300f)]
	public float blurStrength = 1f;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
	}

	public override void OnActionStop()
	{
		if (Application.isPlaying && AzurWorld.WorldCameraMgr != null)
		{
			AzurWorld.WorldCameraMgr.ClearDOFInfo();
		}
	}
}
