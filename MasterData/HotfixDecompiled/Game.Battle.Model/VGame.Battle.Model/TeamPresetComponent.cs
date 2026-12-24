namespace VGame.Battle.Model
{
	[ComponentOf(null)]
	[OutsideBattleWorld]
	public class TeamPresetComponent : Entity, IAwake, IDestroy
	{
		public static int OnlyCharacterBoardID = 1007;

		public DetailBoard boardEntity;

		public Dictionary<int, List<int>> styleList
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Dictionary<int, List<int>> dictionary = default;
				TeamPresetComponent teamPresetComponent = default;
				while (true)
				{
					TeamPresetComponent teamPresetComponent2;
					Dictionary<int, List<int>> dictionary2;
					switch (num)
					{
					default:
						teamPresetComponent2 = this;
						dictionary2 = value;
						if (TraceRt.On)
						{
							dictionary = dictionary2;
							teamPresetComponent = teamPresetComponent2;
							num = 2;
							break;
						}
						goto IL_004b;
					case 2:
						teamPresetComponent2 = teamPresetComponent;
						dictionary2 = dictionary;
						TraceRt.WO((dictionary2), (187413854));
						goto IL_004b;
					case 0:
						{
							teamPresetComponent.<styleList>k__BackingField = dictionary;
							return;
						}
						IL_004b:
						dictionary = dictionary2;
						teamPresetComponent = teamPresetComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public Dictionary<Vector2_Int, List<cfg.passiveSkill.CNumericSkill>> numericSkillList
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				TeamPresetComponent teamPresetComponent = default;
				Dictionary<Vector2_Int, List<cfg.passiveSkill.CNumericSkill>> dictionary = default;
				while (true)
				{
					TeamPresetComponent teamPresetComponent2;
					Dictionary<Vector2_Int, List<cfg.passiveSkill.CNumericSkill>> dictionary2;
					switch (num)
					{
					case 1:
						teamPresetComponent2 = teamPresetComponent;
						dictionary2 = dictionary;
						TraceRt.WO((dictionary2), (406424061));
						goto IL_004b;
					default:
						teamPresetComponent2 = this;
						dictionary2 = value;
						if (TraceRt.On)
						{
							dictionary = dictionary2;
							teamPresetComponent = teamPresetComponent2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 0:
						{
							teamPresetComponent.<numericSkillList>k__BackingField = dictionary;
							return;
						}
						IL_004b:
						dictionary = dictionary2;
						teamPresetComponent = teamPresetComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public TeamPresetComponent()
		{
			styleList = new Dictionary<int, List<int>>();
			numericSkillList = new Dictionary<Vector2_Int, List<cfg.passiveSkill.CNumericSkill>>();
			base..ctor();
		}
	}
}
