using System;
using Lens.Gameplay.Story;
using UnityEngine.Playables;

namespace Azur.Gameplay.Story;

[Serializable]
public class StoryFirstPersonBehaviour : PlayableBehaviour
{
	public bool hideFace = true;

	public bool hideHair = true;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		CharacterActor characterActor = info.output.GetUserData() as CharacterActor;
		if (!(characterActor == null))
		{
			characterActor.SetHideFaceHair(hideFace, hideHair);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
	}
}
