using System;
using Azur.Gameplay.Struct;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaCloth2AvatarPartHashList : HashListBase<string, MagicaCloth2AvatarPart>
{
	public override string ToKey(MagicaCloth2AvatarPart value)
	{
		return value.partName;
	}
}
