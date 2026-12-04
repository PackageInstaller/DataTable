namespace CustomGamePlay;

public struct FAbilityForceRepInfo
{
	public int AbilityID;

	public int Level;

	public uint OwnerEntityID;

	public uint CasterEntityID;

	public bool IsEnable;

	public int CurrentStack;

	public float LastActiveTime;

	public float DeActiveTimeHandle;

	public float AbilityDeActiveTime;

	public FAbilityCdRepInfo CdRepInfo;
}
