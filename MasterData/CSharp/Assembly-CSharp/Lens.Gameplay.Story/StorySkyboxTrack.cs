using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[DisplayName("剧情编辑器/天空盒轨道")]
[TrackClipType(typeof(StorySkyboxClip))]
public class StorySkyboxTrack : TrackAsset, IStoryStretchableTrack
{
	public FragStretchMode FragStretchMode => FragStretchMode.EndAligned;

	public ControlStretchMode ControlStretchMode => ControlStretchMode.Participate;

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return ScriptPlayable<StorySkyboxMixer>.Create(graph, inputCount);
	}
}
