using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class CameraEnhanceHelpClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public CameraEnhanceHelpPlayable AssetPlayabel = new CameraEnhanceHelpPlayable();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<CameraEnhanceHelpPlayable>.Create(graph, AssetPlayabel);
	}
}
