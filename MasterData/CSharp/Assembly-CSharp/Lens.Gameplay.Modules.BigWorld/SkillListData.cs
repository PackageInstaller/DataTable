using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SkillListData
{
	public List<SkillControlData> skillList = new List<SkillControlData>();

	public string elementPath;
}
