using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SkillControlConfig : ScriptableObject
{
	public SkillControlData skillControlData;

	public List<ResourceMap> skillResourceMaps = new List<ResourceMap>();

	public int unitId;
}
