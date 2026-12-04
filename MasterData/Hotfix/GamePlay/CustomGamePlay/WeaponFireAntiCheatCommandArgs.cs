namespace CustomGamePlay;

public class WeaponFireAntiCheatCommandArgs : AntiCheatCommandArgs
{
	public uint WeaponEntityID;

	public int FireTokenIndex;

	public FireToken? ResolvedFireToken;

	public new void Reset()
	{
		FireTokenIndex = 0;
		WeaponEntityID = 0u;
		ResolvedFireToken = null;
	}
}
