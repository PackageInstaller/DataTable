namespace Game.Base.EventDispatcher
{
	public struct EventDispatcherResult
	{
		public bool BeProcessed;

		public bool ThisIgnore;

		public bool Terminated;

		public bool Failed;

		public bool Success
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return BeProcessed;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = (Failed ? 2 : 1);
				}
			}
		}
	}
}
