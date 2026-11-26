using System.ComponentModel;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryAUnlockLODClip))]
[TrackBindingType(typeof(BiologyAvatar))]
[DisplayName("剧情编辑器/A类剧情解锁LOD")]
public class StoryALODTrack : TrackAsset
{
	protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
	{
		if (clip.asset is StoryAUnlockLODClip storyAUnlockLODClip)
		{
			storyAUnlockLODClip.config.clip = clip;
		}
		return base.CreatePlayable(graph, gameObject, clip);
	}
}
