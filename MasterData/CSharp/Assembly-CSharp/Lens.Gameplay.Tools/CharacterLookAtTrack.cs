using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(CharacterLookAtClip))]
[TrackBindingType(typeof(Transform))]
public class CharacterLookAtTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return ScriptPlayable<CharacterLookAtMixerPlayable>.Create(graph, inputCount);
	}

	public Transform GetBinding(PlayableDirector director)
	{
		if (director == null)
		{
			return null;
		}
		Object key = this;
		if (isSubTrack)
		{
			key = parent;
		}
		Object obj = null;
		if (director != null)
		{
			obj = director.GetGenericBinding(key);
		}
		Transform transform = null;
		if (obj != null)
		{
			transform = obj as Transform;
			GameObject gameObject = obj as GameObject;
			if (transform == null && gameObject != null)
			{
				transform = gameObject.transform;
			}
		}
		return transform;
	}
}
