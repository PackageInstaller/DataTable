using System;
using Azur.Gameplay.Struct;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaClothColliderHashList : HashListBase<int, MagicaClothCollider>
{
	public override int ToKey(MagicaClothCollider value)
	{
		return value.nameHash;
	}
}
