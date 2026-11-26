using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[DisplayName("宿舍编辑器—DOF")]
public class DormProcessDepthOfFieldClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	[SerializeField]
	public DormProcessDepthOfFieldAsset Asset = new DormProcessDepthOfFieldAsset();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessDepthOfFieldAsset>.Create(graph, Asset);
	}

	public string GetClipType()
	{
		return "DormProcessDepthOfFieldClip";
	}
}
