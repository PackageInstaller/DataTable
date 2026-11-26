namespace Lens.Gameplay.Modules.Azur.HUD2;

public static class HUDVisibilityExtensions
{
	public static float GetVisibility(this IHUDContainer _this)
	{
		if (_this is IHUDVisibilityMixin iHUDVisibilityMixin)
		{
			return iHUDVisibilityMixin.m_Visibility;
		}
		return 1f;
	}

	public static bool IsVisible(this IHUDContainer _this)
	{
		return _this.GetVisibility() > 0f;
	}
}
