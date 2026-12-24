namespace Cfg.Token
{
	public enum ETokenFlag
	{
		[OriginalName("ETokenFlag_None")]
		None = 0,
		[OriginalName("ETokenFlag_Buff")]
		Buff = 1,
		[OriginalName("ETokenFlag_Debuff")]
		Debuff = 2,
		[OriginalName("ETokenFlag_Common")]
		Common = 4,
		[OriginalName("ETokenFlag_Against")]
		Against = 8,
		[OriginalName("ETokenFlag_Character")]
		Character = 0x10,
		[OriginalName("ETokenFlag_Team")]
		Team = 0x20
	}
}
