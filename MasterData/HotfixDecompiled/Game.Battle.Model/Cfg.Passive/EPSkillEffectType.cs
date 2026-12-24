namespace Cfg.Passive
{
	public enum EPSkillEffectType
	{
		[OriginalName("EPSkillEffectType_Other")]
		Other = 0,
		[OriginalName("EPSkillEffectType_OnlyNumeric")]
		OnlyNumeric = 1,
		[OriginalName("EPSkillEffectType_Perform")]
		Perform = 2,
		[OriginalName("EPSkillEffectType_Change")]
		Change = 4,
		[OriginalName("EPSkillEffectType_Support")]
		Support = 8,
		[OriginalName("EPSkillEffectType_EnableOnDead")]
		EnableOnDead = 0x10,
		[OriginalName("EPSkillEffectType_EnableOnSilenced")]
		EnableOnSilenced = 0x20,
		[OriginalName("EPSkillEffectType_Exit")]
		Exit = 0x40
	}
}
