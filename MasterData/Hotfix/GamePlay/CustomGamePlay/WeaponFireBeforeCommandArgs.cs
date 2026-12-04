namespace CustomGamePlay;

public class WeaponFireBeforeCommandArgs : PassiveCommandArgs
{
	public bool IsHitTarget;

	public int fireTokenIndex;

	public uint WeaponEntityID;

	public override void OnReset()
	{
		base.OnReset();
		IsHitTarget = false;
		fireTokenIndex = 0;
		WeaponEntityID = 0u;
	}

	public WeaponFireBeforeCommandArgs()
	{
		OwnerCommandID = CommandID.EWeaponFireBefore;
	}

	public void Init(bool isHitTarget)
	{
		IsHitTarget = isHitTarget;
	}
}
