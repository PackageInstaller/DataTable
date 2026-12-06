namespace behaviac;

internal class RandomGenerator
{
	private static RandomGenerator Instance;

	private uint m_seed;

	public static RandomGenerator GetInstance()
	{
		if (Instance == null)
		{
			Instance = new RandomGenerator(0u);
		}
		return Instance;
	}

	public float GetRandom()
	{
		m_seed = 214013 * m_seed + 2531011;
		return (float)m_seed * 2.3283064E-10f;
	}

	public float InRange(float low, float high)
	{
		return GetRandom() * (high - low) + low;
	}

	public void SetSeed(uint seed)
	{
		m_seed = seed;
	}

	protected RandomGenerator(uint seed)
	{
		m_seed = seed;
	}
}
