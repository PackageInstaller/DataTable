using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public struct AreaCallbackCmd
{
	public AreaCheckInfo areaInfo;

	public List<IAreaUint> unitList;

	public AreaUnitDiffState state;

	public int worldAreaTriggerCfgId;

	public bool isMainPlayerChangeFire;

	public int priority;
}
