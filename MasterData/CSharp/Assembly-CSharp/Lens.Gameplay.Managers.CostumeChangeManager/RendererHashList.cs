using System;
using Azur.Gameplay.Struct;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class RendererHashList : HashListBase<string, SkinnedMeshRenderer>
{
	public override string ToKey(SkinnedMeshRenderer value)
	{
		return value.name;
	}
}
