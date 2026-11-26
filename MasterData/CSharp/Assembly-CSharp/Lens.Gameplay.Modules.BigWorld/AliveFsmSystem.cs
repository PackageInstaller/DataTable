using System;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveFsmSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_entity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "AliveFsmSystem";

	public bool isUpdateFrameAble { get; }

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition { get; } = true;

	public void Ctor(EntityHandle entity)
	{
		m_entity = entity;
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		entity2.state = ClassManager.Get<Fsm>();
		entity2.state.Ctor(m_entity);
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		entity2.state.Initialize(entity);
		entity2.state.globalData.speedRate = 0f;
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data != null && aliveEntity.data.active && !aliveEntity.data.controlProperty.background)
		{
			Fsm fsm = aliveEntity?.state;
			float deltaTime2 = deltaTime * aliveEntity.timeScale;
			if (fsm != null && fsm.updateMode == EFsmUpdateMode.EntityUpdate)
			{
				fsm.Update(deltaTime2);
			}
		}
	}

	public void OnLateUpdate()
	{
		((m_entity?.GetEntity<AliveEntity>())?.state)?.LateUpdate();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.TransferStart)
		{
			return;
		}
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data.entityType == EEntityType.Hero)
		{
			Fsm fsm = aliveEntity?.state;
			if (aliveEntity.data.aliveState == EEntityAliveState.Alive)
			{
				fsm?.ForceChangeState(EFsmStateType.Idle);
				aliveEntity.CrossFade("Idle");
			}
		}
	}

	public void OnReset()
	{
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		Fsm fsm = aliveEntity?.state;
		if (fsm != null)
		{
			try
			{
				ClassManager.Free(fsm);
			}
			catch (Exception ex)
			{
				MJLog.LogError("EntityFree报错 堆栈：\n{0}", ex.StackTrace, ELogModule.Entity);
			}
			aliveEntity.state = null;
		}
	}
}
