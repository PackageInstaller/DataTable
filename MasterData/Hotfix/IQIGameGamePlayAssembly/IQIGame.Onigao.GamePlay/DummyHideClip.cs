using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class DummyHideClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public int dummy;

	[SerializeField]
	public bool onlyChild = true;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<DummyHideBehaviour> scriptPlayable = ScriptPlayable<DummyHideBehaviour>.Create(graph);
		DummyHideBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.dummy = dummy;
		behaviour.onlyChild = onlyChild;
		return scriptPlayable;
	}
}
