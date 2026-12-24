namespace cfg.token
{
	[Flags]
	public enum ETokenFlag
	{
		None = 0,
		Buff = 1,
		Debuff = 2,
		Common = 4,
		Against = 8,
		Character = 0x10,
		Team = 0x20
	}
}
