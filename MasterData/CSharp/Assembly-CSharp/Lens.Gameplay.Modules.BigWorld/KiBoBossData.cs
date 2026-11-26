using Azur.Gameplay.Table;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoBossData : AliveData, IMultipleHpInfoHandlerOwner
{
	public TDEnemy config { get; private set; }

	public int enemyPackId { get; private set; }

	public MultipleHpInfoHandler MultipleHpInfoHandler { get; } = new MultipleHpInfoHandler();

	public KiBoBossCatchProperty catchProperty { get; private set; }

	public MonsterData.ECatchType CatchType { get; private set; }

	public bool CanBeChosen => CatchType == MonsterData.ECatchType.Normal;

	public void SetConfig(TDEnemy _config)
	{
		config = _config;
		InitCatchProperty();
		if (config.GetElement() != null)
		{
			for (int i = 0; i < config.GetElement().Count; i++)
			{
				elementProperty.SetElementType(config.GetElement().get_Item(i));
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		config = default;
		ClearCatchProperty();
		MultipleHpInfoHandler.ClearMultipleHpInfo();
		enemyPackId = 0;
		CatchType = MonsterData.ECatchType.Normal;
	}

	public void SetEnemyPackId(int enemyPackId)
	{
		this.enemyPackId = enemyPackId;
	}

	private void InitCatchProperty()
	{
		if (catchProperty == null)
		{
			catchProperty = ClassManager.Get<KiBoBossCatchProperty>();
		}
		if (!(config == null))
		{
			if (config.TryGetBasePet(out var pet))
			{
				catchProperty.SetCatchPetConfig(pet);
			}
			catchProperty.SetMonsterData(this);
			catchProperty.SetCatchState(MonsterCatchProperty.ECatchState.Normal);
			catchProperty.SetSkillCanCatch(_skillCanCatch: true);
		}
	}

	private void ClearCatchProperty()
	{
		if (catchProperty != null)
		{
			ClassManager.Free(catchProperty);
			catchProperty = null;
		}
	}
}
