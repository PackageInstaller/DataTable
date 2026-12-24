namespace VGame.Battle.Function
{
	internal readonly struct BattleRecordWorker(BattleRecordComponent component) : IBattleWorkerDriver
	{
		public readonly BattleRecordComponent Component = component;

		private BattleWorkerSession Session
		{
			get
			{
				int num = 2;
				BattleRecordComponent battleRecordComponent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 0:
						return ((BattleRecordComponent)(battleRecordComponent)).WorkerSession;
					}
					BattleRecordComponent component = Component;
					if (component == null)
					{
						battleRecordComponent = component;
						num = 1;
					}
					else
					{
						battleRecordComponent = component;
						num = 0;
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
					case 2:
						return (byte)(0) != 0;
					case 1:
						return ((BattleWorkerSession)(battleWorkerSession)).Attached;
					}
					BattleWorkerSession battleWorkerSession2 = ((BattleRecordWorker*)((nint)Unsafe.AsPointer(ref this)))->Session;
					if (battleWorkerSession2 == null)
					{
						battleWorkerSession = battleWorkerSession2;
						num = 2;
					}
					else
					{
						battleWorkerSession = battleWorkerSession2;
						num = 1;
					}
				}
			}
		}

		public unsafe bool Stop()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((BattleWorkerSession)(((BattleRecordWorker*)((nint)Unsafe.AsPointer(ref this)))->Session)).Stop((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
				case 2:
					return (byte)(1) != 0;
				}
				num = ((((BattleRecordWorker*)((nint)Unsafe.AsPointer(ref this)))->Session == null) ? 2 : 0);
			}
		}
	}
}
