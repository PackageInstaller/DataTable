namespace CustomGamePlay.MessageService;

public struct FBattleOnDeath
{
	public uint CasterID;

	public uint SelfID;

	public ApplyDamageInfo DamageInfo;
}
