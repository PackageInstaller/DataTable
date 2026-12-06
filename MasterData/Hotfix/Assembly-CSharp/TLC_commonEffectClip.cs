using UnityEngine;
using UnityEngine.Playables;

public class TLC_commonEffectClip : PlayableAsset
{
	public CommonEffect EffectPrefab;

	public string BindPoint;

	public bool InScene;

	public override double duration => 1.0;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<TLC_commonEffectBehaviour> scriptPlayable = ScriptPlayable<TLC_commonEffectBehaviour>.Create(graph);
		TLC_commonEffectBehaviour behaviour = scriptPlayable.GetBehaviour();
		if (EffectPrefab != null)
		{
			behaviour.EffectPath = ActionEvent_bullet.EFF_SRC_PATH + EffectPrefab.name;
			behaviour.BindPoint = BindPoint;
			behaviour.InScene = InScene;
			behaviour.Model = owner.GetComponentInParent<CommonModel>();
		}
		return scriptPlayable;
	}
}
