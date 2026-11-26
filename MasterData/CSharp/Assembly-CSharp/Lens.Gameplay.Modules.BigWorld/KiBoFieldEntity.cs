using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoFieldEntity : AliveEntity, IFieldState
{
	[NonSerialized]
	public new KiBoFieldData data;

	[NonSerialized]
	public new KiBoPVEFieldHandler handler;

	private IFsmState _fsmStateImplementation;

	private List<EntityHandle> _kiboEntityList = new List<EntityHandle>();

	public override string className => "KiBoPVEFieldEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as KiBoFieldData;
		if (handler != null)
		{
			this.handler = handler as KiBoPVEFieldHandler;
		}
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(BattleConfigManager.Data.defaultEmptyModelPath.GetHashCode(), null, Vector3.zero, Quaternion.identity);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		data.banishProperty.SetCanBeSelected(b: false);
		data.SetCanBeCollisionChecked(b: false);
		AzurWorld.Instance.SetEntityAttachToNode(BindHandle, "[Node-BattleField]");
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<AliveGraphFsmSystem>(), _token);
		await AddSystem(ClassManager.Get<KiBoBattleBornLimitWallSystem>(), _token);
		await AddSystem(ClassManager.Get<OperateLogicSystem>(), _token);
		await base.InitSystem(_token);
	}

	public void CreateDefenceTower()
	{
	}

	public override void OnReset()
	{
		InputManager.ForceCleanForbidInput(InputManager.EForbidInputReason.BattleField);
		UIManager.SetGloableMaskEnable("guide", enable: false);
		RevertBluePlayer();
		ResetOriginalAOIRange();
		base.OnReset();
		RemoveKiBoBattleUITimeOver();
	}

	private void RevertBluePlayer()
	{
		if (data.bluePlayer != null && data.bluePlayer.IsValid())
		{
			data.bluePlayer.GetEntity<PlayerEntity>().data.SetPlayerCamp(ECampType.Player);
		}
	}

	public override void OnUpdate()
	{
		if (!TimeManager.pause)
		{
			base.OnUpdate();
			if (data.GetKiBoBattleMode() == EntityManager.KiBoBattleMode.SinglePlayerPVE)
			{
				data.kiBoPveProperty.RefreshFieldTime();
			}
		}
	}

	public void SetFieldState(EBattleFieldState state)
	{
		EBattleFieldState fieldState = data.GetFieldState();
		handler.onStateSwitchHandler.Invoke(fieldState, state);
		data.SetFieldState(state);
		VarList varList = VarList.Get();
		varList.AddInt((int)fieldState);
		varList.AddInt((int)state);
		varList.AddInt(data.entityId);
		varList.AddInt(1);
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.BattleStateChange, varList);
		if (fieldState != state && state == EBattleFieldState.EnterState)
		{
			OnEnterBattle();
		}
	}

	public void OnEnterBattle()
	{
		DriveManager.AddDrive(EExternalDrive.KiBoBattleUITimeOver, OnBattleUITimeOver);
	}

	private void OnBattleUITimeOver(BaseDriveArgs obj)
	{
		data.kiBoPveProperty.SetUICountDownInit();
	}

	public void OnStartBattle()
	{
	}

	public void OnExitBattle()
	{
		RemoveKiBoBattleUITimeOver();
	}

	public void OnInterruptExitBattle()
	{
		RemoveKiBoBattleUITimeOver();
	}

	public void DoForceOut()
	{
		SetFieldState(EBattleFieldState.ForceOutState);
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.NestCoop)
		{
			return;
		}
		EntityManager.GetKiBoList(_kiboEntityList, EEntityType.KiBo);
		foreach (EntityHandle kiboEntity in _kiboEntityList)
		{
			if (kiboEntity != null && kiboEntity.IsValid())
			{
				kiboEntity.entity.Transmit(ETransmitType.SkillStop, null);
			}
		}
		ClearAllBullets();
	}

	public static void ClearAllBullets()
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.entity is BulletEntity bulletEntity && bulletEntity.IsValid() && bulletEntity.data.IsRunning())
			{
				bulletEntity.data.SetBulletState(EBulletState.Dead);
			}
		}
		BulletShootManager.Clear();
	}

	private void RemoveKiBoBattleUITimeOver()
	{
		DriveManager.RemoveDrive(EExternalDrive.KiBoBattleUITimeOver, OnBattleUITimeOver);
	}

	public EBattleFieldState GetFieldState()
	{
		return data.GetFieldState();
	}

	public void ResetOriginalAOIRange()
	{
		int aOIVisibleRange = data.AOIVisibleRange;
		int aOIEnemyInvisibleDist = data.AOIEnemyInvisibleDist;
		if (aOIVisibleRange != -1)
		{
			AzurWorld.AOI.SetDefaultVisibleRange(aOIVisibleRange);
		}
		if (aOIEnemyInvisibleDist != -1)
		{
			WorldAOIMgr.ChangeSpecialRange(aOIEnemyInvisibleDist);
		}
		AzurWorld.RVOMgr.StartRVOSimulator();
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.SetAllDisable(disable: false, EAOIDisableType.ExceptIgnore, EAOIDisableReason.KiboDuel);
		}
	}
}
