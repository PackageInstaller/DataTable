using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TKnockBackGroup
{
	public int id;

	public string desc;

	[SerializeField]
	public List<TKnockBackSubGroup> subGroups = new List<TKnockBackSubGroup>();
}
