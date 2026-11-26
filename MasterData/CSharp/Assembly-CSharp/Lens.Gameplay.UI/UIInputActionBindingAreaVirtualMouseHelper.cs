namespace Lens.Gameplay.UI;

internal static class UIInputActionBindingAreaVirtualMouseHelper
{
	public static void ApplyForPageAreaState(PageAreaState areaState)
	{
		if (areaState != null)
		{
			ApplyForAreaConfig(areaState.inputActionPageArea);
		}
	}

	public static void ApplyForAreaConfig(UIInputActionBinding.BindAreaConfig areaConfig)
	{
		areaConfig?.ApplyVirtualMouseControl();
	}
}
