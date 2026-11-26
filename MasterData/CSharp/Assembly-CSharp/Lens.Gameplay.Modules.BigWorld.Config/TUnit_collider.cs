using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TUnit_collider
{
	public int id { get; private set; }

	public List<List<MyFloat>> colliderList { get; private set; }
}
