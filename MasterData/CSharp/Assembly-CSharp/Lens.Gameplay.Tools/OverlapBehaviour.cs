using System;
using Lens.Gameplay.World;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class OverlapBehaviour : PlayableBehaviour
{
	public AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f, 1f, 1f));

	private RenderTexture rt;

	public override void OnPlayableCreate(Playable playable)
	{
		rt = RenderTexture.GetTemporary(Screen.width, Screen.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Default);
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		RenderTexture.ReleaseTemporary(rt);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		OverlapManager.Initialize(info.output.GetUserData() as VolumeProfile);
		CameraCaptureUtil.CaptureFrameToRT(Camera.main, rt);
		OverlapManager.SetTexture(rt);
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		OverlapManager.Release();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		double num = playable.GetTime() / playable.GetDuration();
		OverlapManager.SetBlend(curve.Evaluate((float)num));
	}
}
