namespace VGame.Battle.Function
{
	internal readonly struct LocalBattleWorker(LocalBattleComponent component) : IBattleWorkerDriver
	{
		public readonly LocalBattleComponent Component = component;

		private BattleWorkerSession Session
		{
			get
			{
				int num = 0;
				LocalBattleComponent localBattleComponent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 2:
						return ((LocalBattleComponent)(localBattleComponent)).WorkerSession;
					}
					LocalBattleComponent component = Component;
					if (component == null)
					{
						localBattleComponent = component;
						num = 1;
					}
					else
					{
						localBattleComponent = component;
						num = 2;
					}
				}
			}
		}

		public unsafe bool IsDriving
		{
			get
			{
				int num = 0;
				BattleWorkerSession battleWorkerSession = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 2:
						return ((BattleWorkerSession)(battleWorkerSession)).Attached;
					}
					BattleWorkerSession battleWorkerSession2 = ((LocalBattleWorker*)((nint)Unsafe.AsPointer(ref this)))->Session;
					if (battleWorkerSession2 == null)
					{
						battleWorkerSession = battleWorkerSession2;
						num = 1;
					}
					else
					{
						battleWorkerSession = battleWorkerSession2;
						num = 2;
					}
				}
			}
		}

		public unsafe bool Stop()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((BattleWorkerSession)(((LocalBattleWorker*)((nint)Unsafe.AsPointer(ref this)))->Session)).Stop((((byte)(1))) != 0, (((byte)(1))) != 0);
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((((LocalBattleWorker*)((nint)Unsafe.AsPointer(ref this)))->Session == null) ? 1 : 0);
			}
		}
	}
}
