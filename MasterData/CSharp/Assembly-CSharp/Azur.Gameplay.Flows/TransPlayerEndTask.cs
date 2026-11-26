using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class TransPlayerEndTask : FlowTask
{
	private PositionSnapshot m_TransferSnapshot;

	private bool m_HasTransferSnapshot;

	private bool m_IsLoadPlayer;

	private bool m_IsTransferCleared;

	protected override void OnStart()
	{
		m_IsLoadPlayer = true;
		m_IsTransferCleared = false;
		m_HasTransferSnapshot = AzurWorld.positionMgr.TryGet(EPosLedgerSource.ClientPostTransfer, EPosLedgerUsage.PlayerApply, out m_TransferSnapshot);
		if (!m_HasTransferSnapshot)
		{
			AzurWorld.positionMgr.ClearTransferPoint();
			m_IsTransferCleared = true;
			CameraManager.PlayBindTarget(null);
			return;
		}
		if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.IsValid())
		{
			SettingEntity(EntityManager.ControllingEntity, m_TransferSnapshot);
		}
		else
		{
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
			m_IsLoadPlayer = false;
		}
		AzurWorld.playerMgr.myPlayerUnit.TriggerEvent(EPlayerInternalEvent.CheckPos);
		if (GetRunningArgs<LoadingTypeArgs>().loadingType == ETranslateLoadingType.NearNoBlack)
		{
			CameraManager.PlayCreateVirtualPoint(m_TransferSnapshot.position, m_TransferSnapshot.rotation.eulerAngles);
		}
		CameraManager.PlayBindTarget(null);
	}

	private void OnSetMainControl(EPlayerEvent id, VarList args)
	{
		if (m_HasTransferSnapshot && EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.IsValid())
		{
			m_IsLoadPlayer = true;
			SettingEntity(EntityManager.ControllingEntity, m_TransferSnapshot);
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		}
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnEnd()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		if (!m_IsTransferCleared)
		{
			AzurWorld.positionMgr.ClearTransferPoint();
			m_IsTransferCleared = true;
		}
	}

	public override float GetTaskProgress()
	{
		return 0f;
	}

	public override bool IsTaskComplete()
	{
		bool flag = (float)m_Watch.ElapsedMilliseconds / 1000f > FlowDefine.OVERTIME_DURATION;
		return (m_IsLoadPlayer && m_IsTransferCleared) | flag;
	}

	protected override void ResetTask()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		m_IsLoadPlayer = false;
		m_IsTransferCleared = false;
		m_TransferSnapshot = default;
		m_HasTransferSnapshot = false;
	}

	private void SettingEntity(EntityHandle entityHande, PositionSnapshot snapshot)
	{
		AliveEntity entity = entityHande.GetEntity<AliveEntity>();
		entity.Transmit(ETransmitType.TransferEnd, null);
		entity.SetSafePosition(snapshot.position, EPlayerTeleportPolicy.Birth);
		entity.SetAngles(snapshot.rotation.eulerAngles);
		Vector3 position = entity.data.GetPosition();
		AzurWorld.positionMgr.Invalidate(EPosLedgerSource.ClientPostTransfer | EPosLedgerSource.SwitchControl);
		AzurWorld.positionMgr.Set(EPosLedgerSource.LiveControlling, position, snapshot.rotation);
		AzurWorld.positionMgr.ClearTransferPoint();
		m_IsTransferCleared = true;
		if (EntityManager.ControllingPetEntity != null && EntityManager.ControllingPetEntity.entity is AliveEntity aliveEntity)
		{
			Vector3 vector = snapshot.rotation * Vector3.right;
			bool flag = WorldSceneManager.FindNearestNavGroundPoint(position + vector * 2f, out var nearestPos, 5f);
			if (!flag)
			{
				flag = WorldSceneManager.FindNearestNavGroundPoint(position - vector * 2f, out nearestPos, 5f);
			}
			if (flag)
			{
				aliveEntity.SetPosition(nearestPos);
				aliveEntity.SetAngles(snapshot.rotation.eulerAngles);
			}
		}
		int? num = AzurWorld.playerMgr.myPlayerData.mountData?.mountEntityId;
		if (num.HasValue)
		{
			EntityManager.GetEntity(num.Value)?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.TransferEnd, null);
		}
	}
}
