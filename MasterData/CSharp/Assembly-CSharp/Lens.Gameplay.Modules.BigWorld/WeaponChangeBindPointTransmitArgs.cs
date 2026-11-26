namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponChangeBindPointTransmitArgs : BaseTransmitArgs
{
	public int weaponIndex;

	public string bindPoint = string.Empty;

	public bool reset;

	public override void OnReset()
	{
		weaponIndex = 0;
		bindPoint = string.Empty;
		reset = false;
		base.OnReset();
	}
}
