using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class ControllableData : AliveData
{
	private int m_moveType;

	public TDEnemy config { get; private set; }

	public int SpecialParam { get; private set; }

	public int EnemyPackId { get; private set; }

	public override void OnReset()
	{
		base.OnReset();
		config = default;
		m_moveType = 0;
		SpecialParam = 0;
		EnemyPackId = 0;
	}

	public override void Init(int entityId)
	{
		base.Init(entityId);
		SetIsLocalLogic(flag: true);
	}

	public void SetConfig(TDEnemy _config)
	{
		config = _config;
		if (config.GetElement() != null)
		{
			for (int i = 0; i < config.GetElement().Count; i++)
			{
				elementProperty.SetElementType(config.GetElement().get_Item(i));
			}
		}
	}

	public void SetSpecialParam(int specialParam)
	{
		SpecialParam = specialParam;
	}

	public void SetEnemyPackId(int enemyPackId)
	{
		EnemyPackId = enemyPackId;
	}
}
