using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct MountPropertyInitInfo
{
	public Vector3 pos;

	public Quaternion rot;

	public List<AttrInfo> injectAttrs;

	public Dictionary<int, Dictionary<int, int>> skillLevels;

	public Dictionary<int, int> skillsFromServer;

	public Dictionary<int, List<int>> noneSlotSkills;
}
