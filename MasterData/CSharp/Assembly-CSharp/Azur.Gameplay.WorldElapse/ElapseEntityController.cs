using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldElapse;

public class ElapseEntityController : ElapseControllerBase
{
	public override void OnCreate()
	{
	}

	public override void OnTranslate(EElapseTranslateEvent translate)
	{
		if (EElapseTranslateEvent.ChangeTargetState == translate)
		{
			TranslateUpdate();
		}
	}

	public override void OnUpdate()
	{
	}

	public override void OnDestroy()
	{
	}

	private void TranslateUpdate()
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			bool flag = false;
			if (allEntity.entity is NpcEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.UnitLogic);
			}
			else if (allEntity.entity is MonsterEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.Monster) || m_ElapseMgr.IsPaused(ETimePauseFlag.UnitLogic);
			}
			else if (allEntity.entity is KiBoEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.UnitLogic);
			}
			else if (allEntity.entity is WorldItemEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.UnitLogic);
			}
			else if (allEntity.entity is HomeObjectEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.UnitLogic);
			}
			else if (allEntity.entity is HomePetEntity)
			{
				flag = false;
			}
			else if (allEntity.entity is HeroEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.UnitLogic) || m_ElapseMgr.IsPaused(ETimePauseFlag.Player);
			}
			else if (allEntity.entity is PetEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.UnitLogic);
			}
			else if (allEntity.entity is MountEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.UnitLogic);
			}
			else if (allEntity.entity is BattleFieldEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.UnitLogic) || m_ElapseMgr.IsPaused(ETimePauseFlag.AI);
			}
			else if (allEntity.entity is BulletEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.CatchPet);
			}
			else if (allEntity.entity is ItemEntity)
			{
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.CatchPet);
			}
			else
			{
				if (!(allEntity.entity is IndependentEntity))
				{
					continue;
				}
				flag = m_ElapseMgr.IsPaused(ETimePauseFlag.CatchPet);
			}
			if (flag)
			{
				allEntity.entity.Pause();
			}
			else
			{
				allEntity.entity.Resume();
			}
		}
	}
}
