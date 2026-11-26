using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.FunctionModuleForbid;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class MyPlayerUnitAdapter : PlayerUnitAdapter
{
	protected override void OnCreate()
	{
		m_HeroMgr.RegisterEvent(EHeroEvent.ESyncHeroWearPet, OnSyncHeroWearPet);
		m_FormationMgr.RegisterEvent(EFormationEvent.ECallFormationToCreate, OnSyncFormationServerData);
		m_FormationMgr.RegisterEvent(EFormationEvent.ECallPlayerUnitSwitchToFormation, OnCallSwitchToFormationMainControl);
		m_PlayerMgr.RegisterEvent(EPlayerEvent.EKIBoTransformServerEvent, OnSyncKiBoTransformServerData);
		m_MountMgr.RegisterEvent(EMountEvent.ERefreshMountStatus, OnSyncMountStatusServerData);
		m_MountMgr.RegisterEvent(EMountEvent.ECallPlayerUnitRideMount, OnCallRideMountByServer);
		m_MountMgr.RegisterEvent(EMountEvent.ECallPlayerUnitLeaveMount, OnCallLeaveMountByServer);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshWearPetSkin, OnRefreshWearPetSkin);
	}

	protected override void OnDispose()
	{
		m_HeroMgr.UnregisterEvent(EHeroEvent.ESyncHeroWearPet, OnSyncHeroWearPet);
		m_FormationMgr.UnregisterEvent(EFormationEvent.ECallFormationToCreate, OnSyncFormationServerData);
		m_FormationMgr.UnregisterEvent(EFormationEvent.ECallPlayerUnitSwitchToFormation, OnCallSwitchToFormationMainControl);
		m_PlayerMgr.UnregisterEvent(EPlayerEvent.EKIBoTransformServerEvent, OnSyncKiBoTransformServerData);
		m_MountMgr.UnregisterEvent(EMountEvent.ERefreshMountStatus, OnSyncMountStatusServerData);
		m_MountMgr.UnregisterEvent(EMountEvent.ECallPlayerUnitRideMount, OnCallRideMountByServer);
		m_MountMgr.UnregisterEvent(EMountEvent.ECallPlayerUnitLeaveMount, OnCallLeaveMountByServer);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshWearPetSkin, OnRefreshWearPetSkin);
	}

	protected override void RefreshFormationData(bool isForce = false)
	{
		int mainControlIndex = 0;
		if (FormationUtil.GetServerFormationCreateDataList(ref m_FormationCreateDataDic, ref mainControlIndex, 0uL))
		{
			m_PlayerMgr.myPlayerData.formationMainControlIndex = mainControlIndex;
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationHeroDataRefresh, VarList.Get() < m_FormationCreateDataDic < isForce);
		}
	}

	protected override void RefreshMountData()
	{
		ulong rideMountId = m_MountMgr.GetRideMountId();
		if (rideMountId == 0L && MountUtil.IsRidingLocalMount())
		{
			_ = m_PlayerData.mountData;
			return;
		}
		m_PlayerData.mountData.mountStatus = m_MountMgr.GetRideMountStatus();
		m_PlayerData.mountData.mountGuid = rideMountId;
		m_PlayerData.mountData.mountConfigId = MountUtil.GetMountConfigId(rideMountId);
	}

	public override void SwitchFormationMainControlIndex(int posIndex, bool isForce = false, bool freezeEnterSkill = false, bool freezeExitSkill = false, ESwitchSource source = ESwitchSource.Normal)
	{
		if (m_PauseUnit || AzurWorld.playerMgr.myPlayerData.formationMainControlIndex == posIndex)
		{
			return;
		}
		if (!isForce && !BattleManager.IsInBattle(EntityManager.MainPlayer) && m_PlayerMgr.myPlayerData.GetIsSwitchInCd())
		{
			WorldAdapter.ShowFlyMsg("notice_common_switchhero", isWordsKey: true);
		}
		else
		{
			if (!isForce && AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.SwitchHero, isRefuseReq: true))
			{
				return;
			}
			if (!isForce && AzurWorld.playerMgr.myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
			{
				WorldAdapter.ShowFlyMsg("notice_transform_01", isWordsKey: true);
			}
			else if (!isForce && !BattleManager.IsInBattle(EntityManager.MainPlayer) && m_PlayerMgr.myPlayerData.GetIsSwitchInCd())
			{
				WorldAdapter.ShowFlyMsg("notice_common_switchhero", isWordsKey: true);
			}
			else
			{
				if (!isForce && InputManager.IsSwitchHeroInFobid(posIndex))
				{
					return;
				}
				if (!isForce && AzurWorld.PetCatchManagerMgr.IsPlayerInPetCatchState())
				{
					AzurWorld.PetCatchManagerMgr.PrintInputInterceptLogInfo(EPetCatchInputInterceptType.Input_Catch_InPetCatchNotSwitchHero);
					return;
				}
				FormationHero formationHero = m_PlayerData.GetFormationHero(posIndex);
				if (formationHero == null || (!isForce && formationHero.disable))
				{
					return;
				}
				ulong heroGuid = formationHero.createData.heroGuid;
				if (heroGuid == 0L)
				{
					return;
				}
				LuaTable table = LuaShitManager.GetTable("L_FormationManager");
				LuaTable table2 = LuaShitManager.GetTable("L_BattleDataManager");
				if (m_PlayerData.playerEntity != null && m_PlayerData.playerEntity.GetEntity<PlayerEntity>().data.switchEnergyPoint < 1 && table2.DoFunc<ulong, bool>("getHeroWarningLock", heroGuid))
				{
					table.DoAction("sendEvent", "formationNoEnergy", heroGuid);
				}
				if (!isForce && !EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignoreSwitchHero))
				{
					WorldAdapter.ShowFlyMsg("notice_transform_01", isWordsKey: true);
					return;
				}
				AzurWorld.service.entity.TryGetEntitySyncBlock(heroGuid, out var syncBlock);
				if (syncBlock.hp <= 0)
				{
					WorldAdapter.ShowFlyMsg("notice_playerchange_error1", isWordsKey: true);
				}
				else
				{
					if (!isForce && !m_PlayerData.CheckCanSwitchHero(posIndex))
					{
						return;
					}
					foreach (FormationHero value in m_PlayerMgr.myPlayerData.formationHeroes.Values)
					{
						if (value.heroEntityCreateStatus != EntityCreateStatus.Completed)
						{
							return;
						}
					}
					m_FormationMgr.ReqChangeFormationMainControl(m_FormationMgr.GetCurFormationType(), heroGuid);
					m_PlayerMgr.myPlayerData.formationMainControlIndex = posIndex;
					m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.SwitchHero, VarList.Get() < freezeEnterSkill < freezeExitSkill < (int)source);
					AudioManager.Play("Play_SFX_System_UI_SwitchCHAR");
				}
			}
		}
	}

	protected override EPlayerMainControlType GetDataMainControlType()
	{
		if (AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			return EPlayerMainControlType.KiBoTransform;
		}
		bool flag = MountUtil.CheckSceneCanMount();
		if (m_MountMgr.GetRideMountId() != 0 && flag)
		{
			return EPlayerMainControlType.Mount;
		}
		if (MountUtil.IsRidingLocalMount())
		{
			_ = m_PlayerData.mountData;
			if (flag)
			{
				return EPlayerMainControlType.Mount;
			}
		}
		if (m_PlayerData.isMountMainControl)
		{
			_ = m_PlayerData.mountData;
		}
		return EPlayerMainControlType.Formation;
	}

	public void ForceLeaveMount(OnNetMsgCallback callback = null)
	{
		if (playerId != 0L)
		{
			m_MountMgr.ReqLeaveMount(isForce: true, callback);
			SwitchOutMountMainControl(null, isForce: true);
		}
	}

	public void SwitchToKiBoTransformMainControl(ulong guid, int configId, int level)
	{
		RefreshKiBoTransformData(guid, configId, level);
		SwitchToKiBoTransformMainControl();
	}

	private void OnSyncKiBoTransformServerData(EPlayerEvent id, VarList args)
	{
		if (!args.GetBool(0))
		{
			SwitchOutKiBoTransformMainControl();
			return;
		}
		ulong guid = args.GetUlong(1);
		int configId = args.GetInt(2);
		int level = args.GetInt(3);
		SwitchToKiBoTransformMainControl(guid, configId, level);
	}
}
