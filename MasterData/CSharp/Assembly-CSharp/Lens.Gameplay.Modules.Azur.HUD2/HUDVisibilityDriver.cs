using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public sealed class HUDVisibilityDriver : HUDDriver<IHUDVisibilityMixin>
{
	private static readonly ProfilerMarker kTickMarker = new ProfilerMarker("IHUDVisibilityMixin.Tick");

	public override string Badge => "[V]";

	public override string GetBadge(IHUDVisibilityMixin _mixin)
	{
		if (!(_mixin.m_Visibility > 0f))
		{
			return "[V-off]";
		}
		return "[V-on]";
	}

	public override void Initialize(HUDDispatchContext _context, IHUDVisibilityMixin _mixin)
	{
		_mixin.m_Visibility = 1f;
	}

	public override void Tick(HUDDispatchContext _context, IHUDVisibilityMixin _mixin, float _deltaTime)
	{
		using (kTickMarker.Auto())
		{
			float num = (_context.m_Settings.visible ? _mixin.EvaluateVisibility(_context.m_CameraPosition) : 0f);
			if (!Mathf.Approximately(num, _mixin.m_Visibility))
			{
				_mixin.m_Visibility = num;
				_mixin.OnVisibilityChanged(num);
			}
		}
	}
}
