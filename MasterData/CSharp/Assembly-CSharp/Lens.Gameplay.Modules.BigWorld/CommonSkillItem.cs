using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;

namespace Lens.Gameplay.Modules.BigWorld;

public class CommonSkillItem : ItemEntity
{
	private uint m_DieTimer;

	public override void OnReset()
	{
		handler.skillEventHandler.RemoveSkillStopHandler(OnSkillStopEvent);
		if (m_DieTimer != 0)
		{
			InvokeManager.Cancel(m_DieTimer);
			m_DieTimer = 0u;
		}
		base.OnReset();
	}

	public override void OnBorn()
	{
		base.OnBorn();
		if (!data.isMainControl)
		{
			return;
		}
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		AliveEntity aliveEntity = null;
		float num = float.MaxValue;
		foreach (EntityHandle item in allEntities)
		{
			AliveEntity entity = item.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid() && LockUtility.IsTargetVaild(item) && ((uint)LockUtility.GetTargetCampType(data.campType, ETargetType.Enemy) & (uint)(1 << (int)entity.data.campType)) != 0)
			{
				float sqrMagnitude = (entity.data.transform.position - data.transform.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					aliveEntity = entity;
				}
			}
		}
		if (aliveEntity != null)
		{
			data.behaviourData.SetValue("skillCastPos", aliveEntity.data.GetPosition());
		}
		else
		{
			data.behaviourData.SetValue("skillCastPos", data.GetPosition());
		}
		handler.skillEventHandler.RegisterSkillStopHandler(OnSkillStopEvent);
		ItemBehaviourUtil.CastSkill(this);
	}

	protected override void LoadConfig()
	{
		data.behaviourData.SetValue("Delay", 4f);
		base.LoadConfig();
		data.behaviourData.SetValue("skillSlot", 1);
	}

	private void OnSkillStopEvent(SkillStopInfo info)
	{
		handler.skillEventHandler.RemoveSkillStopHandler(OnSkillStopEvent);
		if (m_DieTimer == 0)
		{
			float valueOrDefault = data.behaviourData.GetValueOrDefault("Delay", 4f);
			m_DieTimer = InvokeManager.Call((int a) =>
			{
				ItemBehaviourUtil.GoDie(this);
				m_DieTimer = 0u;
			}, 0, (int)(valueOrDefault * 1000f));
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (m_hasLoadedConfig && data.isMainControl && (!isAlive || data.aliveProperty.hp <= 0f))
		{
			data.summonProperty?.summonAgent.DieWithKilled();
		}
	}
}
