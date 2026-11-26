using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class AudioPlayClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public AudioPlayPlayable AssetPlayabel = new AudioPlayPlayable();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<AudioPlayPlayable>.Create(graph, AssetPlayabel);
	}
}
