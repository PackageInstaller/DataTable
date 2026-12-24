namespace VGame.Battle.Function
{
	public sealed class EngineBattleRandomService : IBattleRandomService
	{
		private readonly BattleExecutionContext context;

		private readonly EngineRuntime engine;

		public EngineBattleRandomService(BattleExecutionContext context, EngineRuntime engine)
		{
			this.context = context;
			this.engine = engine;
		}

		public int Range(int minimum, int maximum)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((EngineBattleRandomService)(this)).AssertLogicDomain();
				TSRandom tSRandom = ((EngineRuntime)(engine)).random;
				TraceRt.Rand((309834024));
				return ((TSRandom)(tSRandom)).Range((minimum), (maximum));
			}
			}
			TraceRt.E2((ExprUtility.Multiply((-1804771979), (1123578778))), (minimum), (maximum));
			goto IL_0021;
		}

		public unsafe FP Range(FP minimum, FP maximum)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_006a;
			IL_006a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((EngineBattleRandomService)(this)).AssertLogicDomain();
				TSRandom tSRandom = ((EngineRuntime)(engine)).random;
				TraceRt.Rand((212740512));
				FP fP = ((((TSRandom)(tSRandom)).NextFP()) * ((maximum) - (minimum))) + (minimum);
				return (((FP*)((nint)(&fP)))->AsInt());
			}
			}
			int num2 = 229486084;
			long serializedValue = minimum._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = maximum._serializedValue;
			TraceRt.E2((num2), (num3), ((int)ExprUtility.Xor((serializedValue2), (serializedValue2 >> 32))));
			goto IL_006a;
		}

		public FP NextFP()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((EngineBattleRandomService)(this)).AssertLogicDomain();
				TSRandom tSRandom = ((EngineRuntime)(engine)).random;
				TraceRt.Rand((2562411));
				return ((TSRandom)(tSRandom)).NextFP();
			}
			}
			TraceRt.E0((363326276));
			goto IL_003a;
		}

		public FP RandBetween(FP minimum, FP maximum)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0070;
			IL_0070:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((EngineBattleRandomService)(this)).AssertLogicDomain();
				TSRandom tSRandom = ((EngineRuntime)(engine)).random;
				FP fP = minimum;
				FP fP2 = maximum;
				TraceRt.Rand((89008029));
				return ((TSRandom)(tSRandom)).RandBetween((fP), (fP2));
			}
			}
			int num2 = 439772720;
			long serializedValue = minimum._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = maximum._serializedValue;
			TraceRt.E2((num2), (num3), ((int)ExprUtility.Xor((serializedValue2), (ExprUtility.ShiftRight((serializedValue2), (32))))));
			goto IL_0070;
		}

		public int Choose(int maximum)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002a;
			IL_002a:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				((EngineBattleRandomService)(this)).AssertLogicDomain();
				TSRandom tSRandom = ((EngineRuntime)(engine)).random;
				TraceRt.Rand((323162813));
				return ((TSRandom)(tSRandom)).Choose((maximum));
			}
			}
			TraceRt.E1((33341307), (maximum));
			goto IL_002a;
		}

		public void ResetSeed(int seed)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0042;
			IL_0042:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EngineBattleRandomService)(this)).AssertLogicDomain();
				((EngineRuntime)(engine)).SetRandomSeed((seed));
				return;
			}
			TraceRt.E1((ExprUtility.Multiply((1653370389), (-1375803526))), (seed));
			goto IL_0042;
		}

		private void AssertLogicDomain()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_002d;
			IL_002d:
			num = 4;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 4:
					if (context == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicThread)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (((BattleExecutionContext)(context)).TryAllowLegacyLoadingWorker())
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).AssertLogicDomain((string)("BattleRandom"));
					return;
				}
				break;
			}
			TraceRt.E0((491343537));
			goto IL_002d;
		}
	}
}
