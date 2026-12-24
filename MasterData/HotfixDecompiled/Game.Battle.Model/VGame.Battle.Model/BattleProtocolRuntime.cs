namespace VGame.Battle.Model
{
	public sealed class BattleProtocolRuntime
	{
		public readonly BattleProtocolSettings Settings = new BattleProtocolSettings();

		public void Reset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0041;
			IL_0041:
			num = 2;
			goto IL_000b;
			IL_000b:
			BattleProtocolSettings battleProtocolSettings2 = default;
			int num3 = default;
			BattleProtocolSettings battleProtocolSettings = default;
			int num2 = default;
			while (true)
			{
				BattleProtocolSettings battleProtocolSettings4;
				int num5;
				BattleProtocolSettings battleProtocolSettings3;
				int num4;
				switch (num)
				{
				case 0:
					battleProtocolSettings4 = battleProtocolSettings2;
					num5 = TraceRt.WI((num3), (338322978));
					goto IL_00ce;
				case 2:
					battleProtocolSettings4 = Settings;
					num5 = 0;
					if (TraceRt.On)
					{
						num3 = num5;
						battleProtocolSettings2 = battleProtocolSettings4;
						num = 0;
						continue;
					}
					goto IL_00ce;
				case 1:
					battleProtocolSettings3 = battleProtocolSettings;
					num4 = TraceRt.WI((num2), (66220935));
					goto IL_00e9;
				case 5:
					battleProtocolSettings2.WorkerThreadRequested = (byte)num3 != 0;
					battleProtocolSettings3 = Settings;
					num4 = 0;
					if (TraceRt.On)
					{
						num2 = num4;
						battleProtocolSettings = battleProtocolSettings3;
						num = 1;
						continue;
					}
					goto IL_00e9;
				case 3:
					{
						battleProtocolSettings.WorkerThreadRequired = (byte)num2 != 0;
						return;
					}
					IL_00e9:
					num2 = num4;
					battleProtocolSettings = battleProtocolSettings3;
					num = 3;
					continue;
					IL_00ce:
					num3 = num5;
					battleProtocolSettings2 = battleProtocolSettings4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((227385921));
			goto IL_0041;
		}
	}
}
