using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public abstract class ModuleChargingSkillBase : UIModule
{
	protected EntityHandle _heroEntityHandle;

	protected int _entityId;

	public int entityId => _entityId;

	public abstract void PreClose(Action<bool> callback);

	protected abstract void RegisterListener();

	protected abstract void UnregisterListener();

	public virtual void RefreshUI(bool changeHero, int newEntityId = 0)
	{
		if (changeHero)
		{
			_entityId = newEntityId;
			_heroEntityHandle = EntityManager.GetAliveEntity(newEntityId);
		}
	}

	public HeroData SetHero(int configId)
	{
		if (_heroEntityHandle != null && _heroEntityHandle.IsValid())
		{
			return _heroEntityHandle.GetData<HeroData>();
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null)
		{
			return null;
		}
		HeroData heroData = controllingHeroEntity.GetEntity<HeroEntity>()?.data;
		if (heroData == null || heroData.configId != configId)
		{
			return null;
		}
		_heroEntityHandle = controllingHeroEntity;
		_entityId = heroData.entityId;
		return heroData;
	}
}
