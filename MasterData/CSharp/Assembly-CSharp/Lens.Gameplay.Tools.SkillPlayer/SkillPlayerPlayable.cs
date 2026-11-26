using System;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.SkillPlayer;

[Serializable]
public class SkillPlayerPlayable : PlayableBehaviour
{
	public SkillPlayerClip clipAsset;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		_ = clipAsset.clip;
	}
}
