using System.ComponentModel;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[DisplayName("剧情编辑器—DOF")]
public class StoryDepthOfFieldClip : DepthOfFieldClip
{
	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		StoryDepthOfFieldAsset template = new StoryDepthOfFieldAsset(Asset);
		return ScriptPlayable<StoryDepthOfFieldAsset>.Create(graph, template);
	}
}
