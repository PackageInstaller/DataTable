using System;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryNpcCharacterAnimationConfig
{
	public string AnimationStateName = string.Empty;

	public bool IsLoop;

	public int NpcId;
}
