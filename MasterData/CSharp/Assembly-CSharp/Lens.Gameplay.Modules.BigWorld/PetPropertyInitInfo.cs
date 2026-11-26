using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct PetPropertyInitInfo
{
	public int playerEntityID;

	public Vector3 pos;

	public Quaternion rot;

	public int configID;

	public int level;

	public int difficulty;

	public ECampType campType;

	public int heroId;

	public List<AttrInfo> injectAttrs;

	public Dictionary<int, Dictionary<int, int>> skillLevels;

	public Dictionary<int, int> skillsFromServer;

	public Dictionary<int, List<int>> noneSlotSkills;
}
