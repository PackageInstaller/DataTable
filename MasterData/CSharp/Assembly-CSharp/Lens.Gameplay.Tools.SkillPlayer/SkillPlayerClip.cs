using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.SkillPlayer;

public class SkillPlayerClip : PlayableAsset, ITimelineClipAsset
{
	public SkillPlayerPlayable template = new SkillPlayerPlayable();

	public AnimationClip clip;

	private Playable playable;

	private GameObject model;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<SkillPlayerPlayable> scriptPlayable = ScriptPlayable<SkillPlayerPlayable>.Create(graph, template);
		scriptPlayable.GetBehaviour().clipAsset = this;
		return scriptPlayable;
	}

	public void AssignClip(AnimationClip _clip)
	{
		clip = _clip;
	}
}
