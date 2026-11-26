using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

[DisplayName("连线特效轨")]
public class PetCatchLinerEffectClip : PlayableAsset, ITimelineClipAsset
{
	public GameObject linerEffect;

	private PetCatchLinerEffectClipBehaviour m_clip = new PetCatchLinerEffectClipBehaviour();

	public ClipCaps clipCaps { get; }

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<PetCatchLinerEffectClipBehaviour> scriptPlayable = ScriptPlayable<PetCatchLinerEffectClipBehaviour>.Create(graph, m_clip);
		scriptPlayable.GetBehaviour().clipAsset = this;
		return scriptPlayable;
	}
}
