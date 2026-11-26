using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class BlackScreenClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public BlackScreenAsset Asset = new BlackScreenAsset();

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
		return ScriptPlayable<BlackScreenAsset>.Create(graph, Asset);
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
