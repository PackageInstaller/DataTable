using System;
using Azur.Gameplay.Struct;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaClothDataHashList : HashListBase<int, MagicaClothData>
{
	public override int ToKey(MagicaClothData value)
	{
		return value.nameHash;
	}
}
