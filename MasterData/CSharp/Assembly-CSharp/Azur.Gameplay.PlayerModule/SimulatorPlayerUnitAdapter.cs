using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class SimulatorPlayerUnitAdapter : PlayerUnitAdapter
{
	public bool isCustom;

	public bool isAutoFight;

	public const string s_save_mount_key = "manjuu_battle_simulator_control_mount_setting";

	private int m_mountId = 500026;

	public int mountId
	{
		get
		{
			return m_mountId;
		}
		set
		{
			m_mountId = value;
			PlayerPrefsUtility.SetInt("manjuu_battle_simulator_control_mount_setting", value);
		}
	}

	protected override void OnCreate()
	{
		m_mountId = PlayerPrefsUtility.GetInt("manjuu_battle_simulator_control_mount_setting", 500026);
		if (TDBaseTable<TDMountTable, TDMount, int>.GetData(m_mountId) == null)
		{
			m_mountId = 500026;
		}
	}

	public override void SwitchFormationMainControlIndex(int posIndex, bool isForce = false, bool freezeEnterSkill = false, bool freezeExitSkill = false, ESwitchSource source = ESwitchSource.Normal)
	{
		FormationHero formationHero = m_PlayerData.GetFormationHero(posIndex);
		if (formationHero != null)
		{
			AliveEntity aliveEntity = EntityManager.GetAliveEntity(formationHero.heroEntityId)?.GetEntity<AliveEntity>();
			if (aliveEntity != null && !(aliveEntity.data.aliveProperty.hp <= 0f))
			{
				base.SwitchFormationMainControlIndex(posIndex, isForce, freezeEnterSkill, freezeExitSkill, source);
			}
		}
	}

	protected override void OnDispose()
	{
	}

	protected override void RefreshFormationData(bool isForce)
	{
		int mainControlIndex = 0;
		foreach (HeroCreateData value in m_FormationCreateDataDic.Values)
		{
			if (value?.avatarData != null)
			{
				value.avatarData = null;
			}
		}
		if (isCustom)
		{
			FormationUtil.GetSimulatorFormationCreateDataList(ref m_FormationCreateDataDic, ref mainControlIndex);
		}
		else
		{
			FormationUtil.GetClientFormationCreateDataList(ref m_FormationCreateDataDic);
		}
		m_PlayerMgr.myPlayerData.formationMainControlIndex = mainControlIndex;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationHeroDataRefresh, VarList.Get() < m_FormationCreateDataDic < isForce);
	}

	protected override void RefreshMountData()
	{
		m_PlayerData.mountData.mountStatus = GetDefaultMountStatus(m_mountId);
		m_PlayerData.mountData.mountConfigId = m_mountId;
	}

	private static WorldMapPlayerMountStatusType GetDefaultMountStatus(int mountConfigId)
	{
		TDMount data = TDBaseTable<TDMountTable, TDMount, int>.GetData(mountConfigId);
		TDVehicle data2 = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(mountConfigId);
		int num = ((data != null) ? data.defaultMoveType : ((data2 != null) ? data2.defaultMoveType : 0));
		if (num > 0)
		{
			return MountUtil.GetMoveTypeByMountStatus((ControlProperty.EMoveType)num);
		}
		return WorldMapPlayerMountStatusType.WmpmstGround;
	}

	public void SwitchToKiBoMainControl(int petConfigId, Action callback = null, bool isForce = false)
	{
		if (petConfigId != 0)
		{
			if (m_PlayerData.isKiBoTransformMainControl)
			{
				SwitchOutKiBoTransformMainControl();
			}
			EntityManager.CreatePetData petCreateDataByConfigId = PlayerHelper.GetPetCreateDataByConfigId(petConfigId, AzurWorld.playerMgr.myPlayerData.playerBirthPos, AzurWorld.playerMgr.myPlayerData.playerBirthRot);
			m_PetMgr.CreatePetEntity(petCreateDataByConfigId, (EntityHandle petEntityHandle) =>
			{
				PetEntity entity = petEntityHandle.GetEntity<PetEntity>();
				m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnClearFormation);
				LuaShitManager.GetTable("L_PlayerManager").DoAction("createCsEntityEnd", entity.data.entityId, 2);
				EntityManager.MainPlayer.GetEntity<PlayerEntity>().AddControllable(petEntityHandle);
				AzurWorld.Instance.SetEntityAttachToNode(petEntityHandle, "[Node-Player]");
				entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rocker);
				entity.RemoveAI();
				m_PlayerData.mainControlType = EPlayerMainControlType.KiBo;
				m_PlayerData.mainControlEntityId = entity.data.entityId;
				callback?.Invoke();
			});
		}
	}

	public void SwitchSimulatorFormation(Action callback = null)
	{
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnClearFormation);
		RefreshFormation(callback, isForce: true);
	}

	public override void SwitchToMountMainControl(Action callback = null, bool isForce = false, bool isSyncLoad = false, bool recalcStatus = true)
	{
		RefreshFormationData(isForce);
		RefreshMountData();
		Action action = () =>
		{
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.RideMount, VarList.Get() < callback < isForce < (m_PlayerData.mainControlType == EPlayerMainControlType.Mount) < recalcStatus);
		};
		m_PlayerData.mainControlType = EPlayerMainControlType.Mount;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnLoadFormation, VarList.Get() < action < isForce < isSyncLoad);
	}

	public override void SwitchToFormationMainControl(Action callback = null, bool isForce = false, bool isSyncLoad = false)
	{
		RefreshFormationData(isForce);
		base.SwitchToFormationMainControl(callback, isForce, isSyncLoad);
	}
}
