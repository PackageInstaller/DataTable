using UnityEngine;
using UnityEngine.Playables;

namespace CSnap.Client;

public class PlayableAsset_MonsterAnimationClip : PlayableAssetBase
{
	public int monsterInstanceId;

	public string eventName = string.Empty;

	public AnimationClip AnimationClip;

	public bool StopWhenFinish;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<PlayableBehavior_MonsterAnimationClip> scriptPlayable = ScriptPlayable<PlayableBehavior_MonsterAnimationClip>.Create(graph);
		PlayableBehavior_MonsterAnimationClip behaviour = scriptPlayable.GetBehaviour();
		behaviour._World = _World;
		behaviour.monsterInstanceId = monsterInstanceId;
		behaviour.eventName = eventName;
		behaviour.AnimationClip = AnimationClip;
		behaviour.StopWhenFinish = StopWhenFinish;
		return scriptPlayable;
	}
}
