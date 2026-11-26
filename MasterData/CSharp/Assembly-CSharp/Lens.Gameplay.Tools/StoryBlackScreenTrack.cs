using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(StoryBlackScreenClip))]
[TrackBindingType(typeof(GameObject))]
public class StoryBlackScreenTrack : TrackAsset
{
	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
