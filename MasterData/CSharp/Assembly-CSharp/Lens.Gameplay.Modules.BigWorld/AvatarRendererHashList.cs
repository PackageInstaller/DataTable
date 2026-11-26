using System;
using Azur.Gameplay.Struct;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class AvatarRendererHashList : HashListBase<string, Renderer>
{
	public override string ToKey(Renderer value)
	{
		return value.name;
	}
}
