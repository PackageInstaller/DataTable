using System;
using Azur.Gameplay.Struct;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaCloth2ColliderHashList : HashListBase<int, MagicaCloth2Collider>
{
	public override int ToKey(MagicaCloth2Collider value)
	{
		return value.nameHash;
	}
}
