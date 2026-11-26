using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetAliveSystem : ISystem, IClass, IUpdate, ITransmit
{
	public EntityHandle petEntity;

	public PetData petData;

	private float curRebornProcess;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "PetAliveSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	void IClass.OnReset()
	{
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		petEntity = entity;
		petData = petEntity.GetEntity<PetEntity>().data;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("PetAliveSystem::OnUpdate"))
		{
			if (petData.aliveState == EEntityAliveState.Alive)
			{
				if (!(petData.aliveProperty.hp <= 0f))
				{
					return;
				}
				if (petData.isHenshinTarget)
				{
					petData.RebornTime = petData.aliveProperty.GetBattlePropertyCurrentValue(302, isRatio: true);
					petData.SetAliveState(EEntityAliveState.Dying);
					using FluentBehaviorArgs fluentBehaviorArgs = ClassManager.Get<FluentBehaviorArgs>();
					fluentBehaviorArgs.behaviorType = EFluentBehaviorType.Die;
					petEntity.entity.Transmit(ETransmitType.FluentBehavior, fluentBehaviorArgs);
					curRebornProcess = 0f;
					petEntity.entity.Transmit(ETransmitType.FreeAllElement, null);
					return;
				}
				if (Macro.IsBattleSimulator)
				{
					petData.RebornTime = petData.aliveProperty.GetBattlePropertyCurrentValue(302, isRatio: true);
					petData.SetAliveState(EEntityAliveState.Reborn);
					using FluentBehaviorArgs fluentBehaviorArgs2 = ClassManager.Get<FluentBehaviorArgs>();
					fluentBehaviorArgs2.behaviorType = EFluentBehaviorType.Die;
					petEntity.entity.Transmit(ETransmitType.FluentBehavior, fluentBehaviorArgs2);
					curRebornProcess = 0f;
					petEntity.entity.Transmit(ETransmitType.FreeAllElement, null);
					return;
				}
			}
			else if (petData.aliveState == EEntityAliveState.Reborn)
			{
				if (petData.aliveProperty.hp < petData.aliveProperty.maxHp)
				{
					HeroEntity heroEntity = petData.heroEntity?.GetEntity<HeroEntity>();
					if (heroEntity != null && heroEntity.isAlive)
					{
						float num = deltaTime * petData.selfTimeScale / petData.RebornTime;
						float value = petData.aliveProperty.hp + petData.aliveProperty.maxHp * num;
						petData.aliveProperty.SetHp(value, fromServer: true);
					}
				}
				else
				{
					if (!(petData.aliveProperty.hp >= petData.aliveProperty.maxHp) || !Macro.IsBattleSimulator)
					{
						return;
					}
					petData.SetAliveState(EEntityAliveState.Alive);
					if (petEntity.GetEntity<PetEntity>().data.heroEntity == EntityManager.ControllingHeroEntity)
					{
						using FluentBehaviorArgs fluentBehaviorArgs3 = ClassManager.Get<FluentBehaviorArgs>();
						fluentBehaviorArgs3.behaviorType = EFluentBehaviorType.Reborn;
						petEntity.entity.Transmit(ETransmitType.FluentBehavior, fluentBehaviorArgs3);
					}
					else
					{
						GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
						graduallyFadeArgs.duration = 0f;
						graduallyFadeArgs.visible = true;
						petEntity.entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
						ClassManager.Free(graduallyFadeArgs);
					}
					petEntity.GetEntity<PetEntity>()?.OnReborn();
				}
			}
			else if (petData.aliveState == EEntityAliveState.Dying && petData.fluentBehaviorType == EFluentBehaviorType.None)
			{
				petEntity.entity.OnDead();
				EntityManager.RemoveEntityWithEntityId(petEntity.entity.data.entityId);
			}
		}
	}

	void IUpdate.OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.PetDie)
		{
			_ = 153;
			return;
		}
		petData.RebornTime = petData.aliveProperty.GetBattlePropertyCurrentValue(302, isRatio: true);
		petData.SetAliveState(EEntityAliveState.Reborn);
		using FluentBehaviorArgs fluentBehaviorArgs = ClassManager.Get<FluentBehaviorArgs>();
		fluentBehaviorArgs.behaviorType = EFluentBehaviorType.Die;
		petEntity.entity.Transmit(ETransmitType.FluentBehavior, fluentBehaviorArgs);
		curRebornProcess = 0f;
		petEntity.entity.Transmit(ETransmitType.FreeAllElement, null);
	}
}
