namespace CustomGamePlay;

public struct WEAPONCheatData(WEAPONCheatData cheatData)
{
	public uint CheatStartFrame = cheatData.CheatStartFrame;

	public uint Frame = cheatData.Frame;

	public uint DetailType = cheatData.DetailType;

	public uint WeaponID = cheatData.WeaponID;

	public uint WeaponEntityID = cheatData.WeaponEntityID;

	public float Value = cheatData.Value;

	public float FireRateViolationSuspicion = cheatData.FireRateViolationSuspicion;

	public float MinFireInterval = cheatData.MinFireInterval;

	public float AverageInterval = cheatData.AverageInterval;

	public uint ShotsFiredInWindow = cheatData.ShotsFiredInWindow;
}
