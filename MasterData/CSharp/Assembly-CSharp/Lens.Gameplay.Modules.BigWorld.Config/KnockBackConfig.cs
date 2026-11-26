using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class KnockBackConfig : ScriptableObject
{
	[SerializeField]
	public List<TKnockBackGroup> list = new List<TKnockBackGroup>();
}
