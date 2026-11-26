using System.ComponentModel;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryOpenUIClip))]
[TrackColor(0.55f, 0.22f, 0.1f)]
[DisplayName("剧情编辑器/UI界面")]
public class StoryOpenUITrack : TrackAsset
{
	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
		base.OnCreateTrack(playableDirector);
	}
}
