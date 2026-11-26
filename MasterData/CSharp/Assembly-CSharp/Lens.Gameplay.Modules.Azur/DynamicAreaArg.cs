using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public struct DynamicAreaArg
{
	public int cfgId;

	public Vector3 areaPos;

	public IDynamicAreaUpdatePos IUpdatePos;

	public int overrideAreaTriggerId;
}
