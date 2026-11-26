using System;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Config;

[Serializable]
public class ElementAffectedEntityType
{
	public string Name;

	[HideInInspector]
	public long AffectedEntityType;
}
