using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryFollowTargetClip))]
[TrackBindingType(typeof(StoryActorFollowTarget))]
[TrackColor(0.2f, 0.8f, 0.4f)]
[DisplayName("剧情编辑器/跟随目标")]
public class StoryFollowTargetTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return ScriptPlayable<StoryFollowTargetMixer>.Create(graph, inputCount);
	}
}
