namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	public class TeamComponent : Entity, IAwake, IDestroy
	{
		public List<TeamEntity> teamList;

		public Dictionary<int, TeamEntity> TeamDic;

		public TeamEntity ManualInputTeam;

		public bool _bManualInput;

		public skillKeyInputConf ManualChange;

		public List<TeamEntity> TeamList => teamList;

		public IBattleWorldOutput PreviewChannel
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TeamComponent teamComponent = default;
				IBattleWorldOutput battleWorldOutput = default;
				while (true)
				{
					TeamComponent teamComponent2;
					IBattleWorldOutput battleWorldOutput2;
					switch (num)
					{
					case 1:
						teamComponent2 = teamComponent;
						battleWorldOutput2 = battleWorldOutput;
						TraceRt.WO((battleWorldOutput2), (401657315));
						goto IL_0051;
					default:
						teamComponent2 = this;
						battleWorldOutput2 = value;
						if (TraceRt.On)
						{
							battleWorldOutput = battleWorldOutput2;
							teamComponent = teamComponent2;
							num = 1;
							break;
						}
						goto IL_0051;
					case 2:
						{
							teamComponent.<PreviewChannel>k__BackingField = battleWorldOutput;
							return;
						}
						IL_0051:
						battleWorldOutput = battleWorldOutput2;
						teamComponent = teamComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool bManualInput => _bManualInput;

		public bool ManualInput => _bManualInput;
	}
}
