using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class UICutInClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public UICutInAsset UiCutInAsset = new UICutInAsset();

	public ClipCaps clipCaps => ClipCaps.ClipIn;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<UICutInAsset>.Create(graph, UiCutInAsset);
	}
}
