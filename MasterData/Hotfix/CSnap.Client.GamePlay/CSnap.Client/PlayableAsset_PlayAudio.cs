using UnityEngine;
using UnityEngine.Playables;

namespace CSnap.Client;

public class PlayableAsset_PlayAudio : PlayableAssetBase
{
	public int AudioId;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<PlayableBehavior_PlayAudio> scriptPlayable = ScriptPlayable<PlayableBehavior_PlayAudio>.Create(graph);
		PlayableBehavior_PlayAudio behaviour = scriptPlayable.GetBehaviour();
		behaviour._World = _World;
		behaviour.SetAudioId(AudioId);
		return scriptPlayable;
	}
}
