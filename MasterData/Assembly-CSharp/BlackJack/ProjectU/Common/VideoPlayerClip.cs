using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class VideoPlayerClip : PlayableAsset, ITimelineClipAsset
{
	public VideoPlayerBehaviour template = new VideoPlayerBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		return ScriptPlayable<VideoPlayerBehaviour>.Create(_1, template);
	}
}
