using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public struct AOICalcInputParam
{
	public AABB2D range;

	public AABB2D noRange;

	public AABB2D alwaysRange;

	public CameraViewData camView;

	public float rangeScale;
}
