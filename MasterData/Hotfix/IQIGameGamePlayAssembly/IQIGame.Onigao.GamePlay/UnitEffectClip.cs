using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class UnitEffectClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public string effectPath;

	[SerializeField]
	public string effectName;

	[SerializeField]
	public int dummy;

	[SerializeField]
	public Vector3 shifting;

	[SerializeField]
	public bool playBySimulate = true;

	[SerializeField]
	public EVFXSpace followType = EVFXSpace.Local;

	[SerializeField]
	public float defaultLength;

	private UnitEffectBehaviour behavior;

	public override double duration => 2.0;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<UnitEffectBehaviour> scriptPlayable = UnitEffectBehaviour.Create(graph, owner);
		behavior = scriptPlayable.GetBehaviour();
		behavior.selfDummy = dummy;
		behavior.effectPath = effectPath;
		behavior.defaultLength = defaultLength;
		behavior.shifting = shifting;
		behavior.playBySimulate = playBySimulate;
		behavior.followType = followType;
		return scriptPlayable;
	}
}
