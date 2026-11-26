using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class DoShakeClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public DoShakeAsset doShakeAsset = new DoShakeAsset();

	public ClipCaps clipCaps => ClipCaps.ClipIn;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		PlayableDirector component = owner.GetComponent<PlayableDirector>();
		doShakeAsset.mPd = component;
		return ScriptPlayable<DoShakeAsset>.Create(graph, doShakeAsset);
	}
}
