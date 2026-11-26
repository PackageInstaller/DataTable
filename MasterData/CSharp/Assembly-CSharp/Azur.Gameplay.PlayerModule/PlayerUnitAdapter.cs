using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.FunctionModuleForbid;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public abstract class PlayerUnitAdapter
{
	protected long m_PlayerId;

	protected bool m_PauseUnit;

	protected Dictionary<int, HeroCreateData> m_FormationCreateDataDic = new Dictionary<int, HeroCreateData>(5);

	protected PlayerManager m_PlayerMgr => AzurWorld.playerMgr;

	protected HeroManager m_HeroMgr => AzurWorld.heroMgr;

	protected FormationManager m_FormationMgr => AzurWorld.formationMgr;

	protected PetManager m_PetMgr => AzurWorld.petMgr;

	protected MountManager m_MountMgr => AzurWorld.mountMgr;

	protected MyPlayerData m_PlayerData => m_PlayerMgr.myPlayerData;

	public bool pause
	{
		get
		{
			return m_PauseUnit;
		}
		set
		{
			m_PauseUnit = value;
		}
	}

	public long playerId
	{
		get
		{
			if (!m_PauseUnit)
			{
				return m_PlayerId;
			}
			return 0L;
		}
	}

	protected abstract void RefreshFormationData(bool isForce = false);

	protected abstract void RefreshMountData();

	protected abstract void OnCreate();

	protected abstract void OnDispose();

	public virtual void Create(long pId)
	{
		m_PlayerId = pId;
		OnCreate();
	}

	public virtual void Dispose()
	{
		OnDispose();
	}

	public void DisposePlayerUnit()
	{
		long num = m_PlayerId;
		m_PlayerId = 0L;
		m_PlayerMgr.TriggerEvent(num, EPlayerInternalEvent.LeaveMount, VarList.Get() < value: true);
	}

	protected virtual EPlayerMainControlType GetDataMainControlType()
	{
		return EPlayerMainControlType.Formation;
	}

	public virtual void ResumePlayerUnit(Action callback = null, bool isForce = true, bool isSyncLoad = false)
	{
		switch (GetDataMainControlType())
		{
		case EPlayerMainControlType.Formation:
			SwitchToFormationMainControl(callback, isForce, isSyncLoad);
			break;
		case EPlayerMainControlType.Mount:
			SwitchToMountMainControl(callback, isForce, isSyncLoad, recalcStatus: false);
			break;
		case EPlayerMainControlType.KiBoTransform:
			SwitchToKiBoTransformMainControl(callback, isForce);
			break;
		}
	}

	public virtual void ResumePlayerUnit(Action callback, bool isForce, bool isSyncLoad, Vector3 mainControlPos, Quaternion mainControlRot)
	{
		switch (GetDataMainControlType())
		{
		case EPlayerMainControlType.Formation:
			SwitchToFormationMainControl(callback, isForce, isSyncLoad, hasMainControlPos: true, mainControlPos, mainControlRot);
			break;
		case EPlayerMainControlType.Mount:
			SwitchToMountMainControl(callback, isForce, isSyncLoad, recalcStatus: false);
			break;
		case EPlayerMainControlType.KiBoTransform:
			SwitchToKiBoTransformMainControl(callback, isForce);
			break;
		}
	}

	public virtual void SwitchToFormationMainControl(Action callback = null, bool isForce = false, bool isSyncLoad = false)
	{
		SwitchToFormationMainControl(callback, isForce, isSyncLoad, hasMainControlPos: false, default, default);
	}

	public virtual void SwitchToFormationMainControl(Action callback, bool isForce, bool isSyncLoad, Vector3 mainControlPos, Quaternion mainControlRot)
	{
		SwitchToFormationMainControl(callback, isForce, isSyncLoad, hasMainControlPos: true, mainControlPos, mainControlRot);
	}

	public virtual void SwitchToFormationMainControlInheritCurrentPos(Action callback = null, bool isForce = false, bool isSyncLoad = false, bool recordControllingEnt = false)
	{
		if (m_PlayerData.TryGetControllingEntPosRot(out var pos, out var rot))
		{
			if (recordControllingEnt)
			{
				m_PlayerData.RecordPosAndRot(pos, rot);
			}
			SwitchToFormationMainControl(callback, isForce, isSyncLoad, pos, rot);
		}
		else
		{
			SwitchToFormationMainControl(callback, isForce, isSyncLoad);
		}
	}

	public virtual void ResumePlayerUnitInheritCurrentPos(Action callback = null, bool isForce = true, bool isSyncLoad = false)
	{
		switch (GetDataMainControlType())
		{
		case EPlayerMainControlType.Formation:
			SwitchToFormationMainControlInheritCurrentPos(callback, isForce, isSyncLoad);
			break;
		case EPlayerMainControlType.Mount:
			SwitchToMountMainControl(callback, isForce, isSyncLoad, recalcStatus: false);
			break;
		case EPlayerMainControlType.KiBoTransform:
			SwitchToKiBoTransformMainControl(callback, isForce);
			break;
		}
	}

	protected void SwitchToFormationMainControl(Action callback, bool isForce, bool isSyncLoad, bool hasMainControlPos, Vector3 mainControlPos, Quaternion mainControlRot)
	{
		RefreshFormationData();
		m_PlayerData.mainControlType = EPlayerMainControlType.Formation;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnLoadFormation, VarList.Get() < callback < isForce < isSyncLoad < hasMainControlPos < mainControlPos < mainControlRot);
	}

	public void PreloadMount(ulong equipGuid, Action<bool> callback, EMountPreloadSlot slot = EMountPreloadSlot.Default)
	{
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.ReplaceLoadMount, VarList.Get() < callback < equipGuid < (int)slot);
	}

	public virtual void RefreshFormation(Action callback = null, bool isForce = false)
	{
		bool flag = m_PlayerData.TryGetControllingEntPosRot(out var pos, out var rot);
		RefreshFormationData(isForce);
		if (m_PlayerData.isFormationMainControl)
		{
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnLoadFormation, VarList.Get() < callback < isForce < value: false < flag < pos < rot < value: false < value: true);
		}
		else if (m_PlayerData.isMountMainControl)
		{
			RefreshMountData();
			Action action = () =>
			{
				m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.RideMount, VarList.Get() < callback < isForce);
			};
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnLoadFormation, VarList.Get() < action < isForce);
		}
	}

	public virtual void SwitchFormationMainControlIndex(int posIndex, bool isForce = false, bool freezeEnterSkill = false, bool freezeExitSkill = false, ESwitchSource source = ESwitchSource.Normal)
	{
		if (AzurWorld.playerMgr.myPlayerData.formationMainControlIndex == posIndex)
		{
			return;
		}
		FormationHero formationHero = m_PlayerData.GetFormationHero(posIndex);
		if (formationHero == null || (formationHero.createData.heroConfigId == 0 && formationHero.createData.heroGuid == 0L) || (!isForce && AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.SwitchHero, isRefuseReq: true)))
		{
			return;
		}
		if (!isForce && m_PlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
		{
			WorldAdapter.ShowFlyMsg("notice_transform_01", isWordsKey: true);
		}
		else if (!isForce && !EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignoreSwitchHero))
		{
			WorldAdapter.ShowFlyMsg("notice_transform_01", isWordsKey: true);
		}
		else if (isForce || m_PlayerData.CheckCanSwitchHero(posIndex))
		{
			if (!isForce && !BattleManager.IsInBattle(m_PlayerMgr.GetPlayerData((uint)m_PlayerId)?.playerEntity) && m_PlayerMgr.myPlayerData.GetIsSwitchInCd())
			{
				WorldAdapter.ShowFlyMsg("notice_common_switchhero", isWordsKey: true);
				return;
			}
			m_PlayerMgr.myPlayerData.formationMainControlIndex = posIndex;
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.SwitchHero, VarList.Get() < freezeEnterSkill < freezeExitSkill < (int)source);
			AudioManager.Play("Play_SFX_System_UI_SwitchCHAR");
		}
	}

	public virtual void SwitchToMountMainControl(Action callback = null, bool isForce = false, bool isSyncLoad = false, bool recalcStatus = true)
	{
		RefreshFormationData();
		RefreshMountData();
		Action action = () =>
		{
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.RideMount, VarList.Get() < callback < isForce < (m_PlayerData.mainControlType == EPlayerMainControlType.Mount) < recalcStatus);
		};
		m_PlayerData.mainControlType = EPlayerMainControlType.Mount;
		bool flag = true;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnLoadFormation, VarList.Get() < action < isForce < isSyncLoad < value: false < Vector3.zero < Quaternion.identity < flag);
	}

	public virtual void SwitchOutMountMainControl(Action callback = null, bool isForce = false, bool castSkill = false)
	{
		if (m_PlayerData.mainControlType == EPlayerMainControlType.Mount)
		{
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.LeaveMount, VarList.Get() < isForce < castSkill);
			m_PlayerData.mainControlType = EPlayerMainControlType.Formation;
			bool flag = true;
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnLoadFormation, VarList.Get() < callback < isForce < value: false < value: false < Vector3.zero < Quaternion.identity < flag);
			if (m_PlayerData.mountData.riderEntityId == 0)
			{
				m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnRefreshMainHeroPetActive);
			}
		}
	}

	public virtual void SwitchMountMainControlStatus(Action callback = null, bool isForce = false)
	{
		RefreshMountData();
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.RefreshMountStatus, VarList.Get() < isForce);
	}

	public virtual void HandleMountAfterSkillLeave()
	{
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.HandleMountAfterSkillLeave);
	}

	public virtual void PreloadAllMounts()
	{
		if (!MountUtil.CheckSceneCanMount())
		{
			return;
		}
		if (MountUtil.CheckSlotCanPreload(EMountPreloadSlot.Default))
		{
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.PreLoadMount, VarList.Get() < AzurWorld.mountMgr.GetEquipMountId() < 0);
		}
		if (MountUtil.CheckSlotCanPreload(EMountPreloadSlot.Fly))
		{
			ulong nextFlyableMountID = AzurWorld.mountMgr.GetNextFlyableMountID();
			if (nextFlyableMountID != 0L)
			{
				m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.PreLoadMount, VarList.Get() < nextFlyableMountID < 1);
			}
		}
	}

	public virtual void RefreshKiBoTransformData(ulong guid, int configId, int level)
	{
		m_PlayerData.kiBoTransformData.guid = guid;
		m_PlayerData.kiBoTransformData.configId = configId;
		m_PlayerData.kiBoTransformData.level = level;
	}

	public virtual void SwitchToKiBoTransformMainControl(Action callback = null, bool isForce = false)
	{
		if (m_PlayerData.mainControlType != EPlayerMainControlType.KiBoTransform)
		{
			m_PlayerData.mainControlType = EPlayerMainControlType.KiBoTransform;
			Action action = () =>
			{
				m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.SwitchToKiboTransform, VarList.Get() < callback < isForce < Macro.OPEN_LOAD_KIBO_CONTROL_SYNC);
			};
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnLoadFormation, VarList.Get() < action < isForce);
		}
	}

	public virtual void SwitchOutKiBoTransformMainControl(Action callback = null, bool isForce = false)
	{
		if (m_PlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
		{
			m_PlayerData.mainControlType = EPlayerMainControlType.Formation;
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.SwitchOutKiboTransform, VarList.Get() < callback < isForce);
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnLoadFormation, VarList.Get() < callback < isForce);
		}
	}

	public void RecreateFormationEntity(ulong heroGuid, ulong petGuid, Action callback = null)
	{
		if (heroGuid == 0L && petGuid == 0L)
		{
			return;
		}
		foreach (FormationHero value in AzurWorld.playerMgr.myPlayerData.formationHeroes.Values)
		{
			if (value.createData != null)
			{
				if (value.createData.heroGuid == heroGuid)
				{
					value.ClearPetEntity();
					value.ClearHeroEntity();
				}
				if (value.createData.petGuid == petGuid)
				{
					value.ClearPetEntity();
				}
			}
		}
		RefreshFormationData();
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnLoadFormation, VarList.Get() < callback < value: false);
	}

	protected virtual void OnSyncHeroWearPet(EHeroEvent id, VarList args)
	{
		RefreshFormation();
	}

	protected virtual void OnSyncFormationServerData(EFormationEvent id, VarList args)
	{
		bool isForce = args.GetBool(0);
		RefreshFormation(null, isForce);
	}

	protected virtual void OnSyncMountStatusServerData(EMountEvent id, VarList args)
	{
		if (m_PlayerData.isMountMainControl)
		{
			SwitchMountMainControlStatus();
		}
	}

	protected virtual void OnCallRideMountByServer(EMountEvent id, VarList args)
	{
		if (!m_PauseUnit)
		{
			bool isForce = args.GetBool(0);
			SwitchToMountMainControl(null, isForce);
		}
	}

	protected virtual void OnCallLeaveMountByServer(EMountEvent id, VarList args)
	{
		if (!m_PauseUnit)
		{
			bool isForce = args.GetBool(0);
			SwitchOutMountMainControl(null, isForce);
		}
	}

	protected virtual void OnCallSwitchToFormationMainControl(EFormationEvent id, VarList args)
	{
		if (!m_PauseUnit)
		{
			if (m_PlayerData.isMountMainControl)
			{
				SwitchOutMountMainControl();
			}
			else if (m_PlayerData.isKiBoTransformMainControl)
			{
				SwitchOutKiBoTransformMainControl();
			}
			else
			{
				SwitchToFormationMainControlInheritCurrentPos();
			}
		}
	}

	protected virtual void OnRefreshWearPetSkin(EPetStoreEvent id, VarList args)
	{
		if (!(args.GetObject(0) is List<ulong> { Count: not 0 } list))
		{
			return;
		}
		Dictionary<int, FormationHero> formationHeroes = m_PlayerData.formationHeroes;
		for (int i = 0; i < list.Count; i++)
		{
			ulong num = list.get_Item(i);
			if (num == 0L)
			{
				continue;
			}
			if (formationHeroes != null)
			{
				bool flag = false;
				foreach (FormationHero value in formationHeroes.Values)
				{
					if (value?.createData != null && value.createData.petGuid == num)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					RecreateFormationEntity(0uL, num);
				}
			}
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.RefreshMountForWearSkin, VarList.Get() < num);
		}
	}

	public virtual void RevivePlayerUnit()
	{
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnStartReviveFlow);
	}
}
