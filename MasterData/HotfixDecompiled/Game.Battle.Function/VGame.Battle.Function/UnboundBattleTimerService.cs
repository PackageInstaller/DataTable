namespace VGame.Battle.Function
{
	public sealed class UnboundBattleTimerService : IBattleTimerService, ILogicThreadWait
	{
		public static readonly UnboundBattleTimerService Instance = new UnboundBattleTimerService();

		public long WaitCount
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				long num2 = default;
				UnboundBattleTimerService unboundBattleTimerService = default;
				while (true)
				{
					UnboundBattleTimerService unboundBattleTimerService2;
					long num3;
					switch (num)
					{
					default:
						unboundBattleTimerService2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							unboundBattleTimerService = unboundBattleTimerService2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						unboundBattleTimerService2 = unboundBattleTimerService;
						num3 = TraceRt.WL((num2), (171443869));
						goto IL_0050;
					case 2:
						{
							unboundBattleTimerService.<WaitCount>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						unboundBattleTimerService = unboundBattleTimerService2;
						num = 2;
						break;
					}
				}
			}
		}

		private UnboundBattleTimerService()
		{
		}

		public ETTask<bool> WaitFrameAsync(ETCancellationToken cancellationToken = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				long num2 = ((UnboundBattleTimerService)(this)).WaitCount;
				((UnboundBattleTimerService)(this)).WaitCount = (ExprUtility.Add((num2), (1)));
				return ((LogicTimerComponent)(Singleton<LogicTimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(cancellationToken));
			}
			}
			TraceRt.E0((273975752));
			goto IL_0038;
		}

		public ETTask<bool> WaitSecondsAsync(float seconds, ETCancellationToken cancellationToken = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((UnboundBattleTimerService)(this)).WaitAsync(((FP)(seconds)), (ETCancellationToken)(cancellationToken));
			}
			TraceRt.E1((221929885), ((int)seconds));
			goto IL_0039;
		}

		public ETTask<bool> WaitAsync(FP time, ETCancellationToken cancellationToken = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				long num2 = ((UnboundBattleTimerService)(this)).WaitCount;
				((UnboundBattleTimerService)(this)).WaitCount = (ExprUtility.Add((num2), (1)));
				return ((LogicTimerComponent)(Singleton<LogicTimerComponent>.Instance)).WaitAsync((time), (ETCancellationToken)(cancellationToken));
			}
			}
			int num3 = 226620286;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num3), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0047;
		}

		public long NewOnceWaitTimer(FP time, int type, ETTask<bool> completion)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				long num2 = ((UnboundBattleTimerService)(this)).WaitCount;
				((UnboundBattleTimerService)(this)).WaitCount = (num2 + (1));
				return ((LogicTimerComponent)(Singleton<LogicTimerComponent>.Instance)).NewOnceWaitTimer((time), (type), (completion));
			}
			}
			int num3 = 302377425;
			long serializedValue = time._serializedValue;
			TraceRt.E2((num3), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))), (type));
			goto IL_0051;
		}

		public unsafe bool Remove(ref long timerId)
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
				return ((LogicTimerComponent)(Singleton<LogicTimerComponent>.Instance)).Remove(ref *(long*)((UIntPtr)Unsafe.AsPointer(ref timerId)));
			}
			TraceRt.E0((116479410));
			goto IL_0020;
		}
	}
}
