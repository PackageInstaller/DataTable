using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public struct AOIExcludeRangeData
{
	public EAOIExcludeType excludeType;

	public int typeId;

	public AABB2D bounds;

	public float height;

	public EAOIExcludeMode excludeMode;
}
