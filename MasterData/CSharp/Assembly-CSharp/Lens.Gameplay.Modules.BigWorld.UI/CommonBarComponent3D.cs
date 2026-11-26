using UnityEngine.EventSystems;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public abstract class CommonBarComponent3D : UIBehaviour, IHeadInfoComponent
{
	protected EntityHandle m_aliveEntity;

	protected IHeadInfoComponent m_parent;

	public virtual void SetEntity(EntityHandle aliveEntity)
	{
		m_aliveEntity = aliveEntity;
	}

	public virtual void Init(IHeadInfoComponent parent)
	{
		m_parent = parent;
	}

	public virtual void NotifyOtherComponentEvent(EBattleHeadInfoEventType type)
	{
		m_parent?.NotifyOtherComponentEvent(type);
	}

	protected bool IsBoss()
	{
		if (m_aliveEntity.entity.data is MonsterData monsterData)
		{
			if (monsterData.monsterType != EMonsterType.BOSS)
			{
				return monsterData.monsterType == EMonsterType.Elite;
			}
			return true;
		}
		return false;
	}

	public virtual void OnReceiveOtherComponentEvent(EBattleHeadInfoEventType type)
	{
	}

	protected bool IsNeedBreak()
	{
		if (m_aliveEntity.entity.data is MonsterData { config: var config })
		{
			return config.isCanBreak;
		}
		return false;
	}

	public virtual void Release()
	{
		m_aliveEntity = null;
		m_parent = null;
	}

	public virtual void MonoUpdate()
	{
	}
}
