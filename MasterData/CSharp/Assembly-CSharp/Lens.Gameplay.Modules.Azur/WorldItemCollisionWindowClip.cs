using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.Azur;

[DisplayName("大世界物件/碰撞生效窗口")]
public class WorldItemCollisionWindowClip : PlayableAsset, ITimelineClipAsset
{
	public ClipCaps clipCaps => ClipCaps.None;

	public override UnityEngine.Playables.Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<WorldItemCollisionWindowBehaviour>.Create(graph);
	}
}
