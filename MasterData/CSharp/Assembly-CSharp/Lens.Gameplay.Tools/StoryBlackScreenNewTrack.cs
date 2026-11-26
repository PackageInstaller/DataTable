using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(StoryBlackScreenNewClip))]
public class StoryBlackScreenNewTrack : TrackAsset
{
	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
