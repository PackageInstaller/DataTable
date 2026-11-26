using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class DialogClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public DialogAsset dialogAsset = new DialogAsset();

	public ClipCaps clipCaps => ClipCaps.ClipIn;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DialogAsset>.Create(graph, dialogAsset);
	}
}
