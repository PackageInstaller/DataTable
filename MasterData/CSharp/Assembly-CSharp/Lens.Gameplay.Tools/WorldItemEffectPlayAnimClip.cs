using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[DisplayName("大世界物件/物件特效播放动画")]
public class WorldItemEffectPlayAnimClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	private string m_AnimName;

	public string animName => m_AnimName;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<WorldItemEffectPlayAnimBehaviour> scriptPlayable = ScriptPlayable<WorldItemEffectPlayAnimBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().clipAsset = this;
		scriptPlayable.GetBehaviour().owner = owner;
		return scriptPlayable;
	}
}
