using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ElementListData
{
	public List<TElementParams> elements = new List<TElementParams>();
}
