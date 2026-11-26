using UnityEngine;
using UnityEngine.Playables;

public class VisibleControllerPlayableAsset : PlayableAsset
{
	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<VisibleControllerBehaviour>.Create(graph);
	}
}
