public static class EnumToStr
{
	public static string GetSkillTypeStr(SkillType type)
	{
		return type switch
		{
			SkillType.Attack => WMClientLanguage.GetString("Key1195"), 
			SkillType.Defense => WMClientLanguage.GetString("Key37"), 
			SkillType.Control => WMClientLanguage.GetString("Key1196"), 
			SkillType.Recover => WMClientLanguage.GetString("Key1197"), 
			SkillType.Function => WMClientLanguage.GetString("Key1198"), 
			SkillType.Disturb => WMClientLanguage.GetString("Key1199"), 
			_ => string.Empty, 
		};
	}

	public static string GetSkillRangeTypeStr(SkillRangeType type)
	{
		return type switch
		{
			SkillRangeType.Single => WMClientLanguage.GetString("Key784"), 
			SkillRangeType.Field => WMClientLanguage.GetString("Key785"), 
			SkillRangeType.Self => WMClientLanguage.GetString("Key1200"), 
			_ => string.Empty, 
		};
	}
}
