using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[DisplayName("大世界物件/物件特效渐出")]
public class WorldItemEffectFadeOutClip : PlayableAsset, ITimelineClipAsset
{
	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<WorldItemEffectFadeOutBehaviour> scriptPlayable = ScriptPlayable<WorldItemEffectFadeOutBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().clipAsset = this;
		return scriptPlayable;
	}
}
