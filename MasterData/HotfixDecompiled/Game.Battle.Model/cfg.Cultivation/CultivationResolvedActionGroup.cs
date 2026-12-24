namespace cfg.Cultivation
{
	public sealed class CultivationResolvedActionGroup
	{
		public cfg.ip_character.IPCharacterEnum Id { get; }

		public CCultivationActionGroup Group { get; }

		public string Show0 => ((CCultivationActionGroup)(((CultivationResolvedActionGroup)(this)).Group)).Show0;

		public string Idle1 => ((CCultivationActionGroup)(((CultivationResolvedActionGroup)(this)).Group)).Idle1;

		public string Idle2 => ((CCultivationActionGroup)(((CultivationResolvedActionGroup)(this)).Group)).Idle2;

		public string Commonshow1 => ((CCultivationActionGroup)(((CultivationResolvedActionGroup)(this)).Group)).Commonshow1;

		public string Commonshow2 => ((CCultivationActionGroup)(((CultivationResolvedActionGroup)(this)).Group)).Commonshow2;

		public string Scheduleshow => ((CCultivationActionGroup)(((CultivationResolvedActionGroup)(this)).Group)).Scheduleshow;

		public string BlendCutscene1 => ((CCultivationActionGroup)(((CultivationResolvedActionGroup)(this)).Group)).BlendCutscene1;

		public string BlendCutscene2 => ((CCultivationActionGroup)(((CultivationResolvedActionGroup)(this)).Group)).BlendCutscene2;

		public string BlendCutscene3 => ((CCultivationActionGroup)(((CultivationResolvedActionGroup)(this)).Group)).BlendCutscene3;

		public string BlendCutscene4 => ((CCultivationActionGroup)(((CultivationResolvedActionGroup)(this)).Group)).BlendCutscene4;

		public CultivationResolvedActionGroup(cfg.ip_character.IPCharacterEnum id, CCultivationActionGroup group)
		{
			Id = id;
			Group = group;
		}
	}
}
