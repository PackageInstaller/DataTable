using UnityEngine;
using UnityEngine.Playables;

namespace CSnap.Client;

public class PlayableAsset_Camera : PlayableAssetBase
{
	public PlayableAsset_Camera_Params param;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<PlayableBehavior_Camera> scriptPlayable = ScriptPlayable<PlayableBehavior_Camera>.Create(graph);
		PlayableBehavior_Camera behaviour = scriptPlayable.GetBehaviour();
		behaviour._World = _World;
		behaviour.param = param;
		return scriptPlayable;
	}
}
