namespace Game.Base.Runtime
{
	public class EngineRuntime
	{
		public static bool Pause;

		public static int Seed;

		public Func<object, FP, FP?> TestProbabilityOverride;

		public Func<object, int, int, int, int> TestInteger;

		private TSRandom m_random;

		public TSRandom random => m_random;

		public EngineRuntime(int seed)
		{
			Seed = seed;
			m_random = TSRandom.New((seed));
		}

		public void SetRandomSeed(int seed)
		{
			Seed = seed;
			m_random = TSRandom.New((Seed));
		}

		public int GetRandomTime()
		{
			return m_random.CallTime;
		}
	}
}
