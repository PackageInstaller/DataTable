using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TElement_type
{
	public List<List<int>> restraint;

	public int id { get; set; }

	public string petElem { get; set; }
}
