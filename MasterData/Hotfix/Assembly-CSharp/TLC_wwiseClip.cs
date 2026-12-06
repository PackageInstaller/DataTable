using Framework.Helper;
using UnityEngine;
using UnityEngine.Playables;

public class TLC_wwiseClip : PlayableAsset
{
	public CUWwiseEvent WwisePrefab;

	public string WwisePath;

	[SerializeField]
	private double wwiseDuration = 0.10000000149011612;

	public override double duration => wwiseDuration;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<TLC_wwiseBehaviour> scriptPlayable = ScriptPlayable<TLC_wwiseBehaviour>.Create(graph);
		TLC_wwiseBehaviour behaviour = scriptPlayable.GetBehaviour();
		if (WwisePrefab != null && WwisePrefab.bank != null && WwisePrefab.@event != null)
		{
			behaviour.WwiseBank = WwisePrefab.bank.Name;
			behaviour.WwiseEvent = WwisePrefab.@event.Name;
		}
		else if (!WwisePath.IsNullOrEmpty())
		{
			string[] array = WwisePath.Split("/");
			if (array.Length == 2)
			{
				behaviour.WwiseBank = array[0];
				behaviour.WwiseEvent = array[1];
			}
		}
		return scriptPlayable;
	}
}
