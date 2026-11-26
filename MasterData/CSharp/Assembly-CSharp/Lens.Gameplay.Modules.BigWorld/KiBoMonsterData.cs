using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoMonsterData : AliveData, IMultipleHpInfoHandlerOwner
{
	public TDEnemy config { get; private set; }

	public int enemyPackId { get; private set; }

	public MultipleHpInfoHandler MultipleHpInfoHandler { get; } = new MultipleHpInfoHandler();

	public void SetConfig(TDEnemy _config)
	{
		config = _config;
	}

	public override void OnReset()
	{
		base.OnReset();
		config = default;
		enemyPackId = 0;
		MultipleHpInfoHandler.ClearMultipleHpInfo();
	}

	public void SetEnemyPackId(int enemyPackId)
	{
		this.enemyPackId = enemyPackId;
	}
}
