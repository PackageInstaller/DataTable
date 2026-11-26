using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public struct ControllablePropertyInitInfo
{
	public int configID;

	public int level;

	public int difficulty;

	public ECampType campType;

	public Dictionary<int, AttrInfo> injectAttrs;

	public Dictionary<int, int> skillLevels;
}
