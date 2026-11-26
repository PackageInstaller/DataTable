using System;
using Azur.Gameplay.Struct;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaCloth2DataHashList : HashListBase<int, MagicaCloth2Data>
{
	public override int ToKey(MagicaCloth2Data value)
	{
		return value.nameHash;
	}
}
