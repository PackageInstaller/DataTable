using Framework.Helper;
using UnityEngine;
using UnityEngine.Playables;

public class TLC_MaterialChange : PlayableAsset
{
	public string MatModifier;

	public float Duration = 1f;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<TLC_MaterialChangeBehaviour> scriptPlayable = ScriptPlayable<TLC_MaterialChangeBehaviour>.Create(graph);
		TLC_MaterialChangeBehaviour behaviour = scriptPlayable.GetBehaviour();
		if (!MatModifier.IsNullOrEmpty())
		{
			behaviour.MatModifier = MatModifier;
			behaviour.Model = owner.GetComponentInParent<CommonModel>();
		}
		return scriptPlayable;
	}
}
