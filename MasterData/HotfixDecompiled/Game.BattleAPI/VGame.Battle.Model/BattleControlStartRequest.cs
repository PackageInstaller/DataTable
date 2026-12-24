namespace VGame.Battle.Model
{
	internal struct BattleControlStartRequest
	{
		private const int Empty = 0;

		private const int Pending = 1;

		private const int Closed = -1;

		private int state;

		public void Request()
		{
			Interlocked.CompareExchange(ref state, 1, ExprUtility.Multiply((-1691519837), (0)));
		}

		public bool TryTake()
		{
			return Interlocked.CompareExchange(ref state, 0, ExprUtility.Xor((-2097817526), (-2097817525))) == ExprUtility.Xor((-2097817526), (-2097817525));
		}

		public void Close()
		{
			Interlocked.Exchange(ref state, -1);
		}
	}
}
