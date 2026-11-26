using System;
using Azur.Gameplay.Struct;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class AdditionHashListList : HashListBase<string, AdditionMaterialData>
{
	public override string ToKey(AdditionMaterialData value)
	{
		return value.rendererName;
	}
}
