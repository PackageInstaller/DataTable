namespace VGame.Model
{
	public interface ICultivationScriptDetailData
	{
		int ScriptID { get; set; }

		cfg.Cultivation.EScriptType ScriptType { get; set; }

		EnumCultivateScriptStatus ScriptStatus { get; set; }

		int ShowOrder { get; set; }

		int UnlockTaskId { get; set; }

		int StartCount { get; set; }
	}
}
