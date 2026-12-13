namespace BlackJack.ProjectU.UI;

public class SeasonPlayerCacheKeyGenerator
{
	private long m_playerId;

	private int m_dishId;

	public SeasonPlayerCacheKeyGenerator(long _1, int _1)
	{
		m_playerId = _1;
		m_dishId = _1;
	}

	public string GenerateCacheKey(int _1)
	{
		return $"{m_playerId}_{m_dishId}_{_1}";
	}
}
