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

	private void OnGet(BattleResultDataCollection _1)
	{
		_1.CollectFromGamePlayer();
	}

	private void OnRelease(BattleResultDataCollection _1)
	{
		_1.Init();
	}
}
