using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU2.Pool;

namespace BlackJack.ProjectU.UI;

public class BattleResultCollectionPool
{
	private BlackJack.ProjectU2.Pool.ObjectPool<BattleResultDataCollection> m_battleResultPool;

	public BlackJack.ProjectU2.Pool.ObjectPool<BattleResultDataCollection> BattleResultPool => m_battleResultPool;

	public BattleResultCollectionPool()
	{
		m_battleResultPool = new BlackJack.ProjectU2.Pool.ObjectPool<BattleResultDataCollection>(OnCreate, OnGet, OnRelease);
	}

	private BattleResultDataCollection OnCreate()
	{
		return new BattleResultDataCollection();
	}

	private void OnGet(BattleResultDataCollection p1)
	{
		p1.CollectFromGamePlayer();
	}

	private void OnRelease(BattleResultDataCollection p1)
	{
		p1.Init();
	}
}
