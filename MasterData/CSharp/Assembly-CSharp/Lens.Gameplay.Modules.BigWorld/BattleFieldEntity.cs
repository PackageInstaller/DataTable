using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.WorldElapse;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleFieldEntity : AliveEntity, IFieldState
{
	[NonSerialized]
	public new BattleFieldData data;

	[NonSerialized]
	public new BattleFieldHandler handler;

	private Dictionary<int, Action<EntityHandle>> m_monsterCreateCallBackDic = new Dictionary<int, Action<EntityHandle>>();

	private ObjectPreload m_objPreload;

	private bool m_BattleItemShowBlocked;

	public BattlePerformance performance = new BattlePerformance();

	public override string className => "BattleFieldEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as BattleFieldData;
		if (handler != null)
		{
			this.handler = handler as BattleFieldHandler;
		}
		base.Ctor(data, handler);
		m_objPreload = new ObjectPreload(data.entityId);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		EntityManager.AddEntityOnRemoveHandler(onEntityRemove);
		forceFrameUpdatePriority = EFrameUpdatePriority.High;
		forceModUpdatePriority = EModUpdatePriority.High;
	}

	public void SetBattleItemShowBlocked(bool blocked)
	{
		m_BattleItemShowBlocked = blocked;
	}

	public void SetAliveFsmInitActive()
	{
		Transmit(ETransmitType.SetAliveFsmInitActive, null);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		PreloadBattleGlobalResource(null);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(new GameObject("BattleFieldEntityGo"));
		data.banishProperty.SetCanBeSelected(b: false);
		data.SetCanBeCollisionChecked(b: false);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<AliveGraphFsmSystem>(), _token);
		await AddSystem(ClassManager.Get<AirWallSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		_token?.ThrowIfCancellationRequested();
		if (data.battleType != EBattleFieldType.WorldImmediateBattle)
		{
			_ = 1;
		}
		await base.InitSystem(_token);
	}

	public void CreateMonster(EntityManager.CreateMonsterData monsterData, Action<EntityHandle> callback)
	{
		monsterData.defaultScene = EEntityScene.Battle;
		int num = EntityManager.CreateMonsterEntity(monsterData, CreateMonsterEnd);
		if (EntityManager.GetEntity(num)?.entity is MonsterEntity)
		{
			callback?.Invoke(EntityManager.GetEntity(num));
			return;
		}
		m_monsterCreateCallBackDic.Add(num, callback);
		if (!data.staticMonsterEntityDic.ContainsKey(num))
		{
			data.staticMonsterEntityDic.Add(num, EntityManager.GetEntity(num));
		}
	}

	private void CreateMonsterEnd(EntityHandle monsterHandle)
	{
		MonsterEntity entity = monsterHandle.GetEntity<MonsterEntity>();
		entity.data.SetIsLocalLogic(flag: true);
		data.staticMonsterEntityDic.set_Item(entity.data.entityId, monsterHandle);
		data.monsterEntityList.Add(monsterHandle);
		CSharpEntityCreateArgs cSharpEntityCreateArgs = ClassManager.Get<CSharpEntityCreateArgs>();
		cSharpEntityCreateArgs.summon = entity.BindHandle;
		ExternalManager.DispatchEvent(EExternalEventType.BattleFieldCreateMonster, cSharpEntityCreateArgs);
		ClassManager.Free(cSharpEntityCreateArgs);
		if (m_monsterCreateCallBackDic.ContainsKey(entity.data.entityId))
		{
			m_monsterCreateCallBackDic.get_Item(entity.data.entityId)(monsterHandle);
			m_monsterCreateCallBackDic.Remove(entity.data.entityId);
		}
	}

	private void onEntityRemove(EntityHandle handle)
	{
		Entity entity = handle?.entity;
		if (entity != null && data.staticMonsterEntityDic.TryGetValue(entity.data.entityId, out var value))
		{
			data.staticMonsterEntityDic.Remove(entity.data.entityId);
			data.monsterEntityList.Remove(value);
		}
	}

	public override void OnReset()
	{
		ExternalManager.Destroy(data.transform.gameObject);
		base.OnReset();
		EntityManager.RemoveEntityOnRemoveHandler(onEntityRemove);
		if (m_BattleItemShowBlocked)
		{
			AzurWorld.AOI?.BlockBattleItemShow(block: false);
		}
		m_BattleItemShowBlocked = false;
		foreach (KeyValuePair<int, EntityHandle> item in data.staticMonsterEntityDic)
		{
			EntityManager.RemoveImmediateEntityWithEntityId(item.Key);
		}
		GetObjectPreload().Dispose();
		m_objPreload = null;
		data.monsterEntityList.Clear();
		data.staticMonsterEntityDic.Clear();
		m_monsterCreateCallBackDic.Clear();
		if (data.objIndex != 0)
		{
			ClassManager.Free(data);
		}
		data = null;
	}

	public void OnBeforeUpdate()
	{
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		performance.Update();
	}

	public new void OnLateUpdate()
	{
	}

	public void PreloadBattleGlobalResource(Action finishHandle)
	{
		m_objPreload.StartPreload().Build(() =>
		{
			finishHandle?.Invoke();
		});
	}

	public ObjectPreload GetObjectPreload()
	{
		return m_objPreload;
	}

	public void SetFieldState(EBattleFieldState state)
	{
		EBattleFieldState fieldState = data.GetFieldState();
		data.SetFieldState(state);
		VarList varList = VarList.Get();
		varList.AddInt((int)fieldState);
		varList.AddInt((int)state);
		varList.AddInt(data.entityId);
		varList.AddInt(0);
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.BattleStateChange, varList);
		BattleStateChangeEventArgs e = ClassManager.Get<BattleStateChangeEventArgs>();
		e.preFieldState = fieldState;
		e.curFieldState = state;
		e.fieldType = EBattleFieldType.WorldImmediateBattle;
		e.entityId = data.entityId;
		ExternalManager.DispatchEvent(EExternalEventType.BattleFieldStateChange, e);
		ClassManager.Free(e);
		if (state == EBattleFieldState.InterruptExitState)
		{
			OnInterruptExitBattle();
		}
	}

	public EBattleFieldState GetFieldState()
	{
		return data.GetFieldState();
	}

	public void OnEnterBattle()
	{
		if (EntityManager.MainPlayer?.entity is PlayerEntity playerEntity)
		{
			playerEntity.data.SetIsInBattleState(_isInBattleState: false);
			playerEntity.Transmit(ETransmitType.FightStart, null);
			EntityHandle entity = EntityManager.GetEntity(BattleManager.battleNormalCenter.lastTakenDamageMonster);
			if (entity != null && entity.IsValid() && BattleManager.IsInBattle(entity) && playerEntity?.data.lockTarget == null)
			{
				playerEntity?.data.SetLockTarget(entity);
			}
		}
		(EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>())?.Transmit(ETransmitType.FightStart, null);
		CameraManager.EnterBattle();
		FloatingBarManager.EnterBattle();
		foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
		{
			HeroEntity entity2 = allHero.GetEntity<HeroEntity>();
			entity2.data.SetHasAppeared(entity2 == EntityManager.ControllingHeroEntity?.entity);
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnEnterBattle);
		using EnterBattleTriggerParams enterBattleTriggerParams = ClassManager.Get<EnterBattleTriggerParams>();
		enterBattleTriggerParams.fieldEntityId = data.entityId;
		SmartTriggerManager.Trigger(ETriggerType.EnterBattle, enterBattleTriggerParams);
	}

	public void OnStartBattle()
	{
		AttackTokenManager.StartBattleInitilizeSkillToken();
		foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
		{
			allHero.entity.Transmit(ETransmitType.SubstituteFightStart, null);
		}
		AzurWorld.WorldElapseMgr.StartBattleTime(TimeManager.globalTime, ETimePauseTypeFlag.EE3CMode);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnStartBattle);
		FloatingBarManager.EnterBattle();
	}

	public void OnExitBattle()
	{
		performance.EndBattle();
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.FightExit, null);
		EntityManager.ControllingEntity?.entity.Transmit(ETransmitType.FightExit, null);
		FloatingBarManager.ExitBattle();
		CameraManager.ExitBattle();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnExitBattle);
	}

	public void OnInterruptExitBattle()
	{
		if (EntityManager.MainPlayer?.entity != null)
		{
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.FightExit, null);
		}
	}
}
