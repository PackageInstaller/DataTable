namespace VGame.Battle.Model
{
	[Flags]
	public enum EBattleRoundTableDebugResultMask : byte
	{
		None = 0,
		Dodge = 1,
		Block = 2,
		Crush = 4,
		Focus = 8
	}
}
