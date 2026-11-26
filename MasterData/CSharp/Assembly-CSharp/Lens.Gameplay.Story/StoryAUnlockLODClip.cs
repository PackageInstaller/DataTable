using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryAUnlockLODClip : PlayableAsset, ITimelineClipAsset
{
	public StoryAUnLockLODClipBehaviour config = new StoryAUnLockLODClipBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryAUnLockLODClipBehaviour>.Create(graph, config);
	}
}
