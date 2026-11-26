using System;
using Azur.Gameplay.Struct;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class LODIntervalHashList : HashListBase<LODInterval.ELodType, LODInterval>
{
	public override LODInterval.ELodType ToKey(LODInterval value)
	{
		return value.lodType;
	}
}
