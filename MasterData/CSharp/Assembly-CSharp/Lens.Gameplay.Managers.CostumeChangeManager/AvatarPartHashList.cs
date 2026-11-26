using System;
using Azur.Gameplay.Struct;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class AvatarPartHashList : HashListBase<string, AvatarPart>
{
	public override string ToKey(AvatarPart value)
	{
		return value.partName;
	}
}
