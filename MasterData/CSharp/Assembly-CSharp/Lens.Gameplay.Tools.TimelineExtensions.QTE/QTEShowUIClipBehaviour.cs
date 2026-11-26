using System;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions.QTE;

[Serializable]
public class QTEShowUIClipBehaviour : PlayableBehaviour
{
	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		if (Application.isPlaying)
		{
			CameraManager.SetUIVisibleByCameraCulling(b: true);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		_ = Application.isPlaying;
	}
}
