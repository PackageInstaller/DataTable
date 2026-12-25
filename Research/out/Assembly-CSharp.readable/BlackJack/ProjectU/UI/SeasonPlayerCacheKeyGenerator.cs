namespace BlackJack.ProjectU.UI;

public class SeasonPlayerCacheKeyGenerator
{
	private long m_playerId;

	private int m_dishId;

	public SeasonPlayerCacheKeyGenerator(long p1, int p2)
	{
		m_playerId = p1;
		m_dishId = p2;
	}

	public string GenerateCacheKey(int p1)
	{
		return $"{m_playerId}_{m_dishId}_{p1}";
	}
}
