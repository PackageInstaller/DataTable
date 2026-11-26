using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TJumpGroup
{
	public int id;

	public string desc;

	[SerializeField]
	public List<TJump> subGroups = new List<TJump>();
}
