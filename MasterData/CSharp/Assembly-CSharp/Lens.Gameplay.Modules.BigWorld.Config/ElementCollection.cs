using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

public class ElementCollection : ScriptableObject
{
	public List<TElementParams> elements = new List<TElementParams>();

	[AzurConfigIgnore]
	public Dictionary<long, int> index = new Dictionary<long, int>();
}
