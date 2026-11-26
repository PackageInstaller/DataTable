using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessBlackScreenClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	[SerializeField]
	public DormProcessBlackScreenAsset Asset = new DormProcessBlackScreenAsset();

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
		return ScriptPlayable<DormProcessBlackScreenAsset>.Create(graph, Asset);
	}

	public void Play()
	{
		IsClipPlaying = true;
	}

	public void Stop()
	{
		IsClipPlaying = false;
	}

	public string GetClipType()
	{
		return "DormProcessBlackScreenClip";
	}
}
