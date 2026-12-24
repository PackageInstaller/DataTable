namespace VGame.Battle.Model
{
	[Flags]
	public enum EBattleTeamApply : byte
	{
		None = 0,
		FreshBackUp = 1,
		Rebuild = 2,
		RebuildTemporary = 4,
		IgnoreEffect = 8
	}
}
