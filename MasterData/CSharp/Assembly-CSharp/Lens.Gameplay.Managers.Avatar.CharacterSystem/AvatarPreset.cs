using System;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

[Serializable]
public class AvatarPreset
{
	public PredefinedDNA PredefinedDNA;

	public DynamicCharacterAvatar.WardrobeRecipeList DefaultWardrobe;

	public DynamicCharacterAvatar.ColorValueList DefaultColors;
}
