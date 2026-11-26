using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

public class DormProcessQteInputCheckClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessQteInputCheckConfig config = new DormProcessQteInputCheckConfig();

	public double startTime;

	public double clipDuration;

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public string GetClipType()
	{
		return "DormProcessQteInputCheckClip";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<DormProcessQteInputCheckBehaviour> scriptPlayable = ScriptPlayable<DormProcessQteInputCheckBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().config = config;
		scriptPlayable.GetBehaviour().startTime = startTime;
		scriptPlayable.GetBehaviour().clipDuration = clipDuration;
		return scriptPlayable;
	}
}
