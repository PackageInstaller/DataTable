using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackBindingType(typeof(Camera))]
[TrackClipType(typeof(VisiableLayerClip))]
public class VisiableLayerTrack : TrackAsset
{
	private GameObject currObj;

	protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
	{
		currObj = gameObject;
		return base.CreatePlayable(graph, gameObject, clip);
	}

	public GameObject GetOwnerObj()
	{
		return currObj;
	}
}
