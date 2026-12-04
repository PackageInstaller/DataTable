namespace CSnap.Client;

public class UTCAAmmoParam : UTCAParamBase
{
	public bool ValueChanged;

	public int curAmmoCount;

	public int maxAmmoCount;

	public int baseMaxAmmoCount;

	public float ReloadPercent;

	public override void Reset()
	{
		ValueChanged = false;
		curAmmoCount = 0;
		maxAmmoCount = 0;
		baseMaxAmmoCount = 0;
		ReloadPercent = 0f;
		base.Reset();
	}
}
