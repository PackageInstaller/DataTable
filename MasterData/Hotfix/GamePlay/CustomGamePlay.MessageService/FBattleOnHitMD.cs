namespace CustomGamePlay.MessageService;

public struct FBattleOnHitMD
{
	public uint TargetID;

	public uint SelfID;

	public EDamageWay DamageWay;

	public int HitTypeMask;
}
