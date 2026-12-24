namespace VGame.Battle.Function
{
	internal sealed class PvpWorkerState
	{
		private int closeRequested;

		private int roundEndRequested;

		public bool CloseRequested
		{
			get
			{
				return (uint)Volatile.Read(ref closeRequested) > (uint)(0);
			}
			set
			{
				int num = 0;
				ref int reference2 = default;
				ref int location = default;
				int value2 = default;
				while (true)
				{
					ref int reference;
					int num2;
					switch (num)
					{
					case 1:
						reference = ref reference2;
						num2 = 0;
						goto IL_0068;
					case 3:
						reference = ref reference2;
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0068;
					case 2:
						{
							Interlocked.Exchange(ref location, value2);
							return;
						}
						IL_0068:
						value2 = num2;
						location = ref reference;
						num = 2;
						continue;
					}
					ref int reference3 = ref closeRequested;
					if (!value)
					{
						reference2 = ref reference3;
						num = 1;
					}
					else
					{
						reference2 = ref reference3;
						num = 3;
					}
				}
			}
		}

		public bool RoundEndRequested
		{
			get
			{
				return (uint)Volatile.Read(ref roundEndRequested) > (uint)(0);
			}
			set
			{
				int num = 1;
				ref int reference2 = default;
				ref int location = default;
				int value2 = default;
				while (true)
				{
					ref int reference;
					int num2;
					switch (num)
					{
					case 0:
						reference = ref reference2;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0068;
					case 2:
						reference = ref reference2;
						num2 = 1;
						goto IL_0068;
					case 3:
						{
							Interlocked.Exchange(ref location, value2);
							return;
						}
						IL_0068:
						value2 = num2;
						location = ref reference;
						num = 3;
						continue;
					}
					ref int reference3 = ref roundEndRequested;
					if (!value)
					{
						reference2 = ref reference3;
						num = 0;
					}
					else
					{
						reference2 = ref reference3;
						num = 2;
					}
				}
			}
		}

		public bool TakeCloseRequest()
		{
			return (uint)Interlocked.Exchange(ref closeRequested, 0) > (uint)(0);
		}

		public bool TakeRoundEndRequest()
		{
			return (uint)Interlocked.Exchange(ref roundEndRequested, ExprUtility.Multiply((-1691519837), (0))) > (uint)(0);
		}

		public void ResetForSession()
		{
			((PvpWorkerState)(this)).CloseRequested = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((PvpWorkerState)(this)).RoundEndRequested = (((byte)(0))) != 0;
		}
	}
}
