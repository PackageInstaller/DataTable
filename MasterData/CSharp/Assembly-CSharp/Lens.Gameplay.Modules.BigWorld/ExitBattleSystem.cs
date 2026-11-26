using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class ExitBattleSystem : ISystem, IClass, ITransmit
{
	private EntityHandle m_entity;

	private bool m_active;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "ExitBattleSystem";

	public bool isUpdateFrameAble { get; } = true;

	public void OnReset()
	{
		m_entity = null;
		m_active = false;
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.EnterBattle, OnEnterBattle);
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.EnterBattle, OnEnterBattle);
	}

	private void OnEnterBattle(BaseTriggerParams obj)
	{
		m_active = false;
	}

	private void OnExitBattle()
	{
		m_active = true;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.FreeAllElement, null);
		SkillCDManager.ClearAllSkillCoolDown(m_entity.GetEntity<AliveEntity>().data);
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, null);
		foreach (EntityHandle aLLBullet in EntityManager.GetALLBullets())
		{
			BulletEntity entity = aLLBullet.GetEntity<BulletEntity>();
			if (entity.data.owner == m_entity && entity.data.IsRunning())
			{
				entity.data.StopRunning();
			}
		}
		m_entity.GetEntity<AliveEntity>().data.hitRecordProperty.ClearHitRecord();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.EntityExitBattle)
		{
			OnExitBattle();
		}
	}
}
