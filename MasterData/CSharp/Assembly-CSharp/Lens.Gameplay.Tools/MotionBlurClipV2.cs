using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class MotionBlurClipV2 : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public MotionBlurAssetV2 Asset = new MotionBlurAssetV2();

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
		return ScriptPlayable<MotionBlurAssetV2>.Create(graph, Asset);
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
public class MotionblurClipV2 : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public MotionblurAssetV2 Asset = new MotionblurAssetV2();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<MotionblurAssetV2>.Create(graph, Asset);
	}
}
