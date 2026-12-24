namespace Game.BaseExt.Module.Loader
{
	internal static class StopwatchPool
	{
		private static readonly ConcurrentStack<Stopwatch> s_Pool = new ConcurrentStack<Stopwatch>();

		private const int s_MaxSize = 100;

		internal static Stopwatch Rent()
		{
			int num = 0;
			Stopwatch result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Stopwatch)(result)).Restart();
					return result;
				default:
					num = ((!s_Pool.TryPop(out result)) ? 1 : 2);
					break;
				case 1:
					return Stopwatch.StartNew();
				}
			}
		}

		internal static void Return(Stopwatch sw)
		{
			if (sw == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Stopwatch)(sw)).Reset();
					if (s_Pool.Count < 100)
					{
						break;
					}
					return;
				case 1:
					s_Pool.Push(sw);
					return;
				}
				num = 1;
			}
		}
	}
}
