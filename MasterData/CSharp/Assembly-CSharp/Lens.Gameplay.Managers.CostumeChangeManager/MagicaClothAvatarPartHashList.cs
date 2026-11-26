using System;
using Azur.Gameplay.Struct;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaClothAvatarPartHashList : HashListBase<string, MagicaClothAvatarPart>
{
	public override string ToKey(MagicaClothAvatarPart value)
	{
		return value.partName;
	}
}
