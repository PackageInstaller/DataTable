using System;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryNpcCharacterRotateConfig
{
	public float RotateTime = 0.55f;

	public CharacterActor TargetCharacter;

	public int TargetCharacterId = -1;
}
