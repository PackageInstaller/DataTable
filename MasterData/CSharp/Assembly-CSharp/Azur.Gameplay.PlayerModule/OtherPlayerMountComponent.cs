using System;
using Azur.Gameplay.Core;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.PlayerModule;

public class OtherPlayerMountComponent : OtherPlayerComponent
{
	private ReplacedMountData m_replacedMountData;

	private int m_RideMountReqVersion;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerMountRefresh, OnOtherPlayerMountChange);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerMountSkinRefresh, OnOtherPlayerMountSkinChange);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerStatusRefresh, OnOtherPlayerStatusChange);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerMountStatusRefresh, OnOtherPlayerMountStatusChange);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OtherPlayerRideMount, OnOtherPlayerRideMount);
	}

	protected override void OnDispose()
	{
		ClearMountEntity();
		m_PlayerData.mountData.Clear();
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerMountRefresh, OnOtherPlayerMountChange);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerMountSkinRefresh, OnOtherPlayerMountSkinChange);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerStatusRefresh, OnOtherPlayerStatusChange);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerMountStatusRefresh, OnOtherPlayerMountStatusChange);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OtherPlayerRideMount, OnOtherPlayerRideMount);
		base.OnDispose();
	}

	private void OnOtherPlayerMountChange(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		ulong num = vars.GetUlong(0);
		ulong num2 = vars.GetUlong(1);
		if (num2 != num && m_PlayerData.mountData.GetRiderEntity() != null && num2 != 0L)
		{
			ReplaceMount();
		}
	}

	private void OnOtherPlayerMountSkinChange(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		vars.GetInt(0);
		vars.GetInt(1);
		if (m_PlayerData.mountData.mountGuid != 0L && m_PlayerData.mountData.GetRiderEntity() != null)
		{
			ReplaceMount();
		}
	}

	private void OnOtherPlayerStatusChange(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		EPlayerStatus ePlayerStatus = (EPlayerStatus)vars.GetInt(0);
		EPlayerStatus ePlayerStatus2 = (EPlayerStatus)vars.GetInt(1);
		if (ePlayerStatus2 == ePlayerStatus)
		{
			return;
		}
		switch (ePlayerStatus2)
		{
		case EPlayerStatus.Mount:
			RideMount();
			break;
		case EPlayerStatus.Normal:
			m_RideMountReqVersion++;
			if (ePlayerStatus == EPlayerStatus.Mount)
			{
				LeaveMount();
			}
			break;
		}
	}

	private void OnOtherPlayerMountStatusChange(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		ulong num = vars.GetUlong(0);
		ulong num2 = vars.GetUlong(1);
		if (num2 != num && m_PlayerData.playerStatus == EPlayerStatus.Mount && m_PlayerData.mountData.GetRiderEntity() != null && (int)num2 == 2)
		{
			MountFlyElementArgs mountFlyElementArgs = ClassManager.Get<MountFlyElementArgs>();
			m_PlayerData.mountData.GetMountEntity().GetEntity<MountEntity>().DispatchEventL2C(EL2CType.GetMountFly, mountFlyElementArgs);
			ClassManager.Free(mountFlyElementArgs);
		}
	}

	private void OnOtherPlayerRideMount(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		bool isForceUp = vars.GetBool(0);
		RideMount(isForceUp);
	}

	private void RideMount(bool isForceUp = false)
	{
		if (m_PlayerData.mountData.GetRiderEntity() != null || m_PlayerData.playerStatus != EPlayerStatus.Mount || m_PlayerData.mainControlFormationHero == null)
		{
			return;
		}
		ulong mountGuid = m_PlayerData.mountData.mountGuid;
		if (mountGuid == 0L)
		{
			return;
		}
		int reqVersion = ++m_RideMountReqVersion;
		if (m_PlayerData.mountData.mountEntityCreateStatus == EntityCreateStatus.Completed)
		{
			EntityHandle entity = EntityManager.GetEntity(m_PlayerData.mountData.mountEntityId);
			if (entity != null && entity.IsValid())
			{
				DispatchRideMount(isForceUp);
				return;
			}
		}
		ClearMountEntity();
		if (m_PlayerData.mountData.mountEntityCreateStatus != EntityCreateStatus.Waiting)
		{
			return;
		}
		EntityHandle heroEntity = m_PlayerData.mainControlFormationHero.GetHeroEntity();
		if (heroEntity == null || !heroEntity.IsValid())
		{
			return;
		}
		HeroEntity entity2 = heroEntity.GetEntity<HeroEntity>();
		EntityManager.CreateMountData data = MountFactory.CreateDataByGuid(m_PlayerData.mainControlFormationHero.heroEntityId, mountGuid, entity2.data.GetPosition(), entity2.data.GetRotation(), m_PlayerData.mountData.mountStatus);
		data.playerNetworkState = EPlayerNetworkState.RemoteControlled;
		isReadyForPlay = false;
		m_PlayerData.mountData.mountEntityCreateStatus = EntityCreateStatus.Generating;
		m_PlayerData.mountData.mountEntityId = EntityManager.CreateMountEntity(data, (EntityHandle entityHandle) =>
		{
			MountEntity entity3 = entityHandle.GetEntity<MountEntity>();
			if (entity3 != null)
			{
				if (IsRideMountRequestOutdated(reqVersion, mountGuid))
				{
					EntityManager.RemoveEntityWithEntityId(entity3.data.entityId);
					if (m_PlayerData.mountData.mountEntityId == entity3.data.entityId)
					{
						m_PlayerData.mountData.mountEntityId = 0;
						if (m_PlayerData.mountData.mountGuid != 0L || m_PlayerData.mountData.mountConfigId != 0)
						{
							m_PlayerData.mountData.mountEntityCreateStatus = EntityCreateStatus.Waiting;
						}
						else
						{
							m_PlayerData.mountData.mountEntityCreateStatus = EntityCreateStatus.Completed;
						}
					}
				}
				else
				{
					m_PlayerData.mountData.mountEntityCreateStatus = EntityCreateStatus.Completed;
					m_PlayerData.mountData.mountEntityId = entity3.data.entityId;
					m_PlayerData.playerEntity.GetEntity<PlayerEntity>().SetControllingEntity(entityHandle);
					AzurWorld.Instance.SetEntityAttachToNode(entityHandle, "[Node-OtherPlayer]");
					DispatchRideMount(isForceUp);
				}
			}
		});
	}

	private bool IsRideMountRequestOutdated(int reqVersion, ulong mountGuid)
	{
		if (reqVersion == m_RideMountReqVersion && m_PlayerData.playerStatus == EPlayerStatus.Mount)
		{
			return m_PlayerData.mountData.mountGuid != mountGuid;
		}
		return true;
	}

	private void DispatchRideMount(bool isForceUp = false)
	{
		MountElementArgs mountElementArgs = ClassManager.Get<MountElementArgs>();
		mountElementArgs.mountStatus = (int)m_PlayerData.mountData.mountStatus;
		mountElementArgs.isForce = isForceUp;
		mountElementArgs.replacedMountData = m_replacedMountData;
		m_PlayerData.mountData.GetMountEntity().GetEntity<MountEntity>().DispatchEventL2C(EL2CType.GetOnMount, mountElementArgs);
		ClassManager.Free(mountElementArgs);
		isReadyForPlay = true;
	}

	private void LeaveMount(Action<bool> callback = null)
	{
		if (m_PlayerData.mountData.GetRiderEntity() != null)
		{
			OutMountArgs outMountArgs = ClassManager.Get<OutMountArgs>();
			outMountArgs.outCallback = () =>
			{
				ClearMountEntity();
				callback?.Invoke(obj: false);
			};
			m_PlayerData.mountData.GetMountEntity().GetEntity<MountEntity>().DispatchEventL2C(EL2CType.GetOffMount, outMountArgs);
			ClassManager.Free(outMountArgs);
		}
	}

	private void ReplaceMount()
	{
		if (m_PlayerData.mountData.GetRiderEntity() != null)
		{
			MountEntity entity = m_PlayerData.mountData.GetMountEntity().GetEntity<MountEntity>();
			m_replacedMountData.run = entity.state.GetBool(entity.state.globalData.Run);
			m_replacedMountData.onGround = entity.state.GetBool(entity.state.globalData.OnGround);
			m_replacedMountData.swim = entity.state.GetBool(entity.state.globalData.Swim);
			m_replacedMountData.stateType = entity.state.GetCurrentStateType();
			AnimatorStateInfo currentAnimatorStateInfo = entity.data.animator.GetCurrentAnimatorStateInfo(0);
			m_replacedMountData.animationName = currentAnimatorStateInfo.name;
			m_replacedMountData.normalizedTime = currentAnimatorStateInfo.normalizedTime;
			m_replacedMountData.moveType = entity.data.controlProperty.currentMoveType;
			OutMountArgs outMountArgs = ClassManager.Get<OutMountArgs>();
			outMountArgs.isForce = true;
			ClearMountEntity();
			entity.DispatchEventL2C(EL2CType.GetOffMount, outMountArgs);
			ClassManager.Free(outMountArgs);
			m_replacedMountData.replaced = true;
			RideMount(isForceUp: true);
			m_replacedMountData.replaced = false;
		}
	}

	private void ClearMountEntity()
	{
		if (m_PlayerData.mountData.mountEntityId != 0)
		{
			EntityManager.RemoveEntityWithEntityId(m_PlayerData.mountData.mountEntityId);
			m_PlayerData.mountData.mountEntityId = 0;
		}
		if (m_PlayerData.mountData.mountGuid != 0L || m_PlayerData.mountData.mountConfigId != 0)
		{
			m_PlayerData.mountData.mountEntityCreateStatus = EntityCreateStatus.Waiting;
		}
		else
		{
			m_PlayerData.mountData.mountEntityCreateStatus = EntityCreateStatus.Completed;
		}
	}
}
