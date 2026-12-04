namespace CustomGamePlay.MessageService;

public struct FBattleBeHurtMD
{
	public uint CasterID;

	public uint SelfID;

	public ApplyDamageInfo DamageInfo;
}
