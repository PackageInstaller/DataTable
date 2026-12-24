namespace VGame.Battle.Model
{
	public sealed class BattleEntryData
	{
		public BattleSetupData Setup { get; } = new BattleSetupData();

		public BattleExecutionMode ExecutionMode
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				BattleEntryData battleEntryData = default;
				int num2 = default;
				while (true)
				{
					BattleEntryData battleEntryData2;
					int num3;
					switch (num)
					{
					case 2:
						battleEntryData2 = battleEntryData;
						num3 = TraceRt.WI((num2), (375822720));
						goto IL_004a;
					default:
						battleEntryData2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleEntryData = battleEntryData2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 1:
						{
							battleEntryData.<ExecutionMode>k__BackingField = (BattleExecutionMode)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleEntryData = battleEntryData2;
						num = 1;
						break;
					}
				}
			}
		}

		public int Seed
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				BattleEntryData battleEntryData = default;
				while (true)
				{
					BattleEntryData battleEntryData2;
					int num3;
					switch (num)
					{
					default:
						battleEntryData2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleEntryData = battleEntryData2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						battleEntryData2 = battleEntryData;
						num3 = TraceRt.WI((num2), (289578344));
						goto IL_004a;
					case 1:
						{
							battleEntryData.<Seed>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleEntryData = battleEntryData2;
						num = 1;
						break;
					}
				}
			}
		}

		public string InitFakeSptName
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				object obj = default;
				BattleEntryData battleEntryData = default;
				while (true)
				{
					BattleEntryData battleEntryData2;
					object obj2;
					switch (num)
					{
					default:
						battleEntryData2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							battleEntryData = battleEntryData2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 1:
						battleEntryData2 = battleEntryData;
						obj2 = obj;
						TraceRt.WO((obj2), (86445754));
						goto IL_004b;
					case 2:
						{
							battleEntryData.<InitFakeSptName>k__BackingField = (string)obj;
							return;
						}
						IL_004b:
						obj = obj2;
						battleEntryData = battleEntryData2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool IsReconnectMode
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BattleEntryData battleEntryData = default;
				while (true)
				{
					BattleEntryData battleEntryData2;
					int num3;
					switch (num)
					{
					default:
						battleEntryData2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleEntryData = battleEntryData2;
							num = 0;
							break;
						}
						goto IL_0059;
					case 0:
						battleEntryData2 = battleEntryData;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-1028009299), (1015169826))));
						goto IL_0059;
					case 2:
						{
							battleEntryData.<IsReconnectMode>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						battleEntryData = battleEntryData2;
						num = 2;
						break;
					}
				}
			}
		}

		public DungeonRecord DungeonRecord
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				BattleEntryData battleEntryData = default;
				DungeonRecord dungeonRecord = default;
				while (true)
				{
					BattleEntryData battleEntryData2;
					DungeonRecord dungeonRecord2;
					switch (num)
					{
					case 1:
						battleEntryData2 = battleEntryData;
						dungeonRecord2 = dungeonRecord;
						TraceRt.WO((dungeonRecord2), (405272492));
						goto IL_004b;
					default:
						battleEntryData2 = this;
						dungeonRecord2 = value;
						if (TraceRt.On)
						{
							dungeonRecord = dungeonRecord2;
							battleEntryData = battleEntryData2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 0:
						{
							battleEntryData.<DungeonRecord>k__BackingField = dungeonRecord;
							return;
						}
						IL_004b:
						dungeonRecord = dungeonRecord2;
						battleEntryData = battleEntryData2;
						num = 0;
						break;
					}
				}
			}
		}
	}
}
