using UnityEngine;
using UnityEngine.Playables;

namespace CSnap.Client;

public class PlayableAsset_BossTitle : PlayableAssetBase
{
	public PlayableAsset_BossTitle_Params Params;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<PlayableBehavior_BossTitle> scriptPlayable = ScriptPlayable<PlayableBehavior_BossTitle>.Create(graph);
		PlayableBehavior_BossTitle behaviour = scriptPlayable.GetBehaviour();
		behaviour._World = _World;
		behaviour.Params = Params;
		return scriptPlayable;
	}
}
