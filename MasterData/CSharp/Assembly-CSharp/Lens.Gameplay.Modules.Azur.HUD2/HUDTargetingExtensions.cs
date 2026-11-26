using Runtime;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public static class HUDTargetingExtensions
{
	public static HUDTargetingElement AddTarget(this IHUDTargetingMixin _this, string _path, HUDAnchorInfo _anchorInfo, Damper _damper = default(Damper))
	{
		return _this.AddTarget(_path, _anchorInfo, _damper);
	}

	public static void ClearAllTargets(this IHUDTargetingMixin _this)
	{
		_this.ClearTargets();
	}
}
