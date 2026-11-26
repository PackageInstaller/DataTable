using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

public class DormProcessSingleQteClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessSingleQteConfig singleQteConfig = new DormProcessSingleQteConfig();

	public double startTime;

	public double clipTime;

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

	public string GetClipType()
	{
		return "DormProcessSingleQteClip";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<DormProcessQteUIBehaviour> scriptPlayable = ScriptPlayable<DormProcessQteUIBehaviour>.Create(graph);
		DormProcessQteUIBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.singleQteConfig = singleQteConfig;
		behaviour.startTime = startTime;
		behaviour.clipTime = clipTime;
		return scriptPlayable;
	}
}
