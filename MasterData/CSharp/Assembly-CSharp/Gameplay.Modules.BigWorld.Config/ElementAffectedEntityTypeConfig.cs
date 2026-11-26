using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Config;

public class ElementAffectedEntityTypeConfig : ScriptableObject
{
	public List<ElementAffectedEntityType> ElementAffectedEntityTypes = new List<ElementAffectedEntityType>();
}
