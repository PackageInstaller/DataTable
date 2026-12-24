namespace VGame.Battle.Function
{
	public sealed class LegacyBattleLogService : IBattleLogService
	{
		private readonly BattleExecutionContext context;

		public long InfoCount
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				long num2 = default;
				LegacyBattleLogService legacyBattleLogService = default;
				while (true)
				{
					LegacyBattleLogService legacyBattleLogService2;
					long num3;
					switch (num)
					{
					default:
						legacyBattleLogService2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							legacyBattleLogService = legacyBattleLogService2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						legacyBattleLogService2 = legacyBattleLogService;
						num3 = TraceRt.WL((num2), (68202407));
						goto IL_004a;
					case 0:
						{
							legacyBattleLogService.<InfoCount>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						legacyBattleLogService = legacyBattleLogService2;
						num = 0;
						break;
					}
				}
			}
		}

		public long WarningCount
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				long num2 = default;
				LegacyBattleLogService legacyBattleLogService = default;
				while (true)
				{
					LegacyBattleLogService legacyBattleLogService2;
					long num3;
					switch (num)
					{
					default:
						legacyBattleLogService2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							legacyBattleLogService = legacyBattleLogService2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						legacyBattleLogService2 = legacyBattleLogService;
						num3 = TraceRt.WL((num2), (370675292));
						goto IL_004a;
					case 1:
						{
							legacyBattleLogService.<WarningCount>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						legacyBattleLogService = legacyBattleLogService2;
						num = 1;
						break;
					}
				}
			}
		}

		public long ErrorCount
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				long num2 = default;
				LegacyBattleLogService legacyBattleLogService = default;
				while (true)
				{
					LegacyBattleLogService legacyBattleLogService2;
					long num3;
					switch (num)
					{
					default:
						legacyBattleLogService2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							legacyBattleLogService = legacyBattleLogService2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						legacyBattleLogService2 = legacyBattleLogService;
						num3 = TraceRt.WL((num2), (344407481));
						goto IL_004a;
					case 1:
						{
							legacyBattleLogService.<ErrorCount>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						legacyBattleLogService = legacyBattleLogService2;
						num = 1;
						break;
					}
				}
			}
		}

		public LegacyBattleLogService(BattleExecutionContext context)
		{
			this.context = context;
		}

		public void Info(string message)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				long num2 = ((LegacyBattleLogService)(this)).InfoCount;
				((LegacyBattleLogService)(this)).InfoCount = (ExprUtility.Add((num2), (1)));
				((BattleExecutionContext)(context)).RecordLegacyAccess((BattleLegacyService)(64));
				Log.Info((string)(message));
				return;
			}
			}
			TraceRt.E0((364823107));
			goto IL_002f;
		}

		public void Warning(string message)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				long num2 = ((LegacyBattleLogService)(this)).WarningCount;
				((LegacyBattleLogService)(this)).WarningCount = (num2 + (1));
				((BattleExecutionContext)(context)).RecordLegacyAccess((BattleLegacyService)(64));
				Log.Warning((string)(message));
				return;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((-1289140435), (-1746708161))));
			goto IL_0038;
		}

		public void Error(string message)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				long num2 = ((LegacyBattleLogService)(this)).ErrorCount;
				((LegacyBattleLogService)(this)).ErrorCount = (ExprUtility.Add((num2), (1)));
				((BattleExecutionContext)(context)).RecordLegacyAccess((BattleLegacyService)(64));
				Log.Error((string)(message));
				return;
			}
			}
			TraceRt.E0((303395925));
			goto IL_0020;
		}
	}
}
