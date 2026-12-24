namespace VGame.Battle.Function
{
	internal readonly struct PvpBattleWorker(LockStepComponent component) : IBattleWorkerDriver
	{
		public readonly LockStepComponent Component = component;

		private BattleWorkerSession Session
		{
			get
			{
				int num = 2;
				LockStepComponent lockStepComponent = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return null;
					case 1:
						return ((LockStepComponent)(lockStepComponent)).WorkerSession;
					}
					LockStepComponent component = Component;
					if (component == null)
					{
						lockStepComponent = component;
						num = 0;
					}
					else
					{
						lockStepComponent = component;
						num = 1;
					}
				}
			}
		}

		public unsafe bool IsDriving
		{
			get
			{
				int num = 2;
				BattleWorkerSession battleWorkerSession = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(0) != 0;
					case 1:
						return ((BattleWorkerSession)(battleWorkerSession)).Attached;
					}
					BattleWorkerSession battleWorkerSession2 = ((PvpBattleWorker*)((nint)Unsafe.AsPointer(ref this)))->Session;
					if (battleWorkerSession2 == null)
					{
						battleWorkerSession = battleWorkerSession2;
						num = 0;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((BattleWorkerSession)(((PvpBattleWorker*)((nint)Unsafe.AsPointer(ref this)))->Session)).Stop((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((((PvpBattleWorker*)((nint)Unsafe.AsPointer(ref this)))->Session != null) ? 1 : 2);
			}
		}

		public unsafe bool StopForFallback()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((BattleWorkerSession)(((PvpBattleWorker*)((nint)Unsafe.AsPointer(ref this)))->Session)).Stop((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				case 0:
					return (byte)(1) != 0;
				}
				num = ((((PvpBattleWorker*)((nint)Unsafe.AsPointer(ref this)))->Session == null) ? 0 : 2);
			}
		}
	}
}
