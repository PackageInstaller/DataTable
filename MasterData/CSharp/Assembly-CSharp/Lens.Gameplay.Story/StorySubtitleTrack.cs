using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StorySubtitleClip))]
[TrackColor(0.55f, 0.72f, 0.1f)]
[DisplayName("剧情编辑器/剧情字幕轨道")]
public class StorySubtitleTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return ScriptPlayable<StorySubtitleTrackMixer>.Create(graph, inputCount);
	}
}
