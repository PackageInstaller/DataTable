namespace VGame.Battle.Model
{
	public static class BattleTestRuntimeContext
	{
		public static bool Active
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				int num2 = default;
				while (true)
				{
					int num3;
					switch (num)
					{
					case 1:
						num3 = TraceRt.WI((num2), (81885041));
						goto IL_0047;
					default:
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							num = 1;
							break;
						}
						goto IL_0047;
					case 0:
						{
							field = (byte)num2 != 0;
							return;
						}
						IL_0047:
						num2 = num3;
						num = 0;
						break;
					}
				}
			}
		}

		public static long RunId
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				long num2 = default;
				while (true)
				{
					long num3;
					switch (num)
					{
					case 2:
						num3 = TraceRt.WL((num2), (85127457));
						goto IL_004d;
					default:
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							num = 2;
							break;
						}
						goto IL_004d;
					case 1:
						{
							field = num2;
							return;
						}
						IL_004d:
						num2 = num3;
						num = 1;
						break;
					}
				}
			}
		}

		public static bool DisableAutoFakeScript
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				int num2 = default;
				while (true)
				{
					int num3;
					switch (num)
					{
					case 0:
						num3 = TraceRt.WI((num2), (206356063));
						goto IL_0047;
					default:
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							num = 0;
							break;
						}
						goto IL_0047;
					case 1:
						{
							field = (byte)num2 != 0;
							return;
						}
						IL_0047:
						num2 = num3;
						num = 1;
						break;
					}
				}
			}
		}

		public static bool SuppressNetwork
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				int num2 = default;
				while (true)
				{
					int num3;
					switch (num)
					{
					case 0:
						num3 = TraceRt.WI((num2), (514869686));
						goto IL_004d;
					default:
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							num = 0;
							break;
						}
						goto IL_004d;
					case 1:
						{
							field = (byte)num2 != 0;
							return;
						}
						IL_004d:
						num2 = num3;
						num = 1;
						break;
					}
				}
			}
		}

		public static void Begin(long runId, bool disableAutoFakeScript = true, bool suppressNetwork = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				BattleTestRuntimeContext.RunId = (runId);
				BattleTestRuntimeContext.DisableAutoFakeScript = ((disableAutoFakeScript ? ((byte)1) : ((byte)0))) != 0;
				BattleTestRuntimeContext.SuppressNetwork = ((suppressNetwork ? ((byte)1) : ((byte)0))) != 0;
				BattleTestRuntimeContext.Active = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				return;
			}
			TraceRt.E3((186740830), ((int)(runId ^ ExprUtility.ShiftRight((runId), (32)))), (disableAutoFakeScript ? 1 : 0), (suppressNetwork ? 1 : 0));
			goto IL_0018;
		}

		public static bool IsActiveRun(long runId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return BattleTestRuntimeContext.RunId == runId;
				case 2:
					return (byte)(0) != 0;
				}
				num = ((!BattleTestRuntimeContext.Active) ? 2 : 0);
			}
		}

		public static void End(long runId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0061;
			IL_0061:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (BattleTestRuntimeContext.IsActiveRun((runId)))
					{
						goto IL_0041;
					}
					return;
				case 1:
					BattleTestRuntimeContext.Active = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					BattleTestRuntimeContext.RunId = (0);
					BattleTestRuntimeContext.DisableAutoFakeScript = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					BattleTestRuntimeContext.SuppressNetwork = (((byte)(0))) != 0;
					return;
				}
				break;
				IL_0041:
				num = 1;
			}
			TraceRt.E1((133914860), ((int)(runId ^ (runId >> 32))));
			goto IL_0061;
		}
	}
}
