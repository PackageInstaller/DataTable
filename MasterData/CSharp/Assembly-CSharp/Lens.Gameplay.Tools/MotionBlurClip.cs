using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
[Obsolete("旧MotionBlurClip,无法K帧，请使用MotionBlurClipV2")]
public class MotionBlurClip : PlayableAsset, ITimelineClipAsset
{
	[Header("旧MotionBlurClip,无法K帧，请使用MotionBlurClipV2")]
	[SerializeField]
	public MotionBlurAsset Asset = new MotionBlurAsset();

	private bool _IsClipPlaying;

	public ClipCaps clipCaps => ClipCaps.Blending;

	public bool IsClipPlaying
	{
		get
		{
			return _IsClipPlaying;
		}
		private set
		{
			_IsClipPlaying = value;
		}
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<MotionBlurAsset>.Create(graph, Asset);
	}

	public void Play()
	{
		IsClipPlaying = true;
	}

	public void Stop()
	{
		IsClipPlaying = false;
	}
}
[Serializable]
public class MotionblurClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public MotionblurAsset config = new MotionblurAsset();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<MotionblurAsset>.Create(graph, config);
	}
}
