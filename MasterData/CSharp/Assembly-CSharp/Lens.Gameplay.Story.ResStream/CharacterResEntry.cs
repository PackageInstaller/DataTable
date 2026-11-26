using System;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public class CharacterResEntry : StoryResEntry
{
	public bool isMainPlayer;

	public override ResCategory Category => ResCategory.Character;
}
