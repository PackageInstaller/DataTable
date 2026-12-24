namespace cfg.passive
{
	[Flags]
	public enum EPSkillEffectType
	{
		Other = 0,
		OnlyNumeric = 1,
		Perform = 2,
		Change = 4,
		Support = 8,
		EnableOnDead = 0x10,
		EnableOnSilenced = 0x20,
		Exit = 0x40
	}
}
