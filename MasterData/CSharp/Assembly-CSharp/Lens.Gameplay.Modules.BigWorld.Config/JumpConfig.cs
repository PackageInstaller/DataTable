using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class JumpConfig : ScriptableObject
{
	[SerializeField]
	public List<TJumpGroup> list = new List<TJumpGroup>();
}
