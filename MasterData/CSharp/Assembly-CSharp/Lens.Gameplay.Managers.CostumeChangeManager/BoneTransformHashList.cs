using System;
using Azur.Gameplay.Struct;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class BoneTransformHashList : HashListBase<int, BoneTransform>
{
	public override int ToKey(BoneTransform value)
	{
		return value.nameHash;
	}
}
