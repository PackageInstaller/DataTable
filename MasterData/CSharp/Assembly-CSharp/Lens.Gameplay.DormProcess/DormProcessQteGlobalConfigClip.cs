using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

public class DormProcessQteGlobalConfigClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	[InspectorName("QTE全局配置")]
	public DormProcessQteGlobalConfig config = new DormProcessQteGlobalConfig();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public string GetClipType()
	{
		return "DormProcessQteGlobalConfigClip";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<DormProcessQteBehaviour> scriptPlayable = ScriptPlayable<DormProcessQteBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().config = config;
		return scriptPlayable;
	}
}
