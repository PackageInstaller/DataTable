using System.ComponentModel;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryOpenBookClip))]
[TrackColor(0.55f, 0.22f, 0.1f)]
[DisplayName("剧情编辑器/书信界面")]
public class StoryOpenBookTrack : TrackAsset
{
	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
		base.OnCreateTrack(playableDirector);
	}
}
