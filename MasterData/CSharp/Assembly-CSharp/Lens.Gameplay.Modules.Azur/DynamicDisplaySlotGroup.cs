using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public struct DynamicDisplaySlotGroup
{
	public int index;

	public float radius;

	public List<DynamicDisplaySlot> slots;
}
