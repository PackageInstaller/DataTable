using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class MyPlayerData : AzurPlayerData
{
	public readonly PlayerUnitMount mountData = new PlayerUnitMount();

	private int m_MainControlEntityId;

	public Dictionary<int, FormationHero> formationHeroes = new Dictionary<int, FormationHero>(4)
	{
		[-1] = new FormationHero(-1),
		[0] = new FormationHero(0),
		[1] = new FormationHero(1),
		[2] = new FormationHero(2),
		[3] = new FormationHero(3)
	};

	public List<PlayerFormationDatas> heroDataIds = new List<PlayerFormationDatas>();

	private int m_FormationMainControlIndex;

	public double formationSwitchCD;

	public float unbelievableTime;

	private EPlayerReviveStatus m_ReviveStatus;

	public PlayerTransformKiBo kiBoTransformData = new PlayerTransformKiBo();

	public readonly PlayerInfoData baseInfoData = new PlayerInfoData();

	public readonly PlayerAttrData attData = new PlayerAttrData();

	public readonly PlayerWardrobeData avatarData = new PlayerWardrobeData();

	public readonly HashSet<int> unlockedClothes = new HashSet<int>();

	public readonly PlayerWardrobeData lastSexAvatarData = new PlayerWardrobeData();

	public readonly HeroStore heroData = new HeroStore();

	public readonly FormationStore formationData = new FormationStore();

	public Vector3 mainControlPosition
	{
		get
		{
			if (AzurWorld.positionMgr.TryGetLiveControlling(out var position))
			{
				return position;
			}
			return Vector3.zero;
		}
		internal set
		{
			AzurWorld.positionMgr.Set(EPosLedgerSource.LiveControlling, value, mainControlRotation);
		}
	}

	public Quaternion mainControlRotation
	{
		get
		{
			if (AzurWorld.positionMgr.TryGetLiveControlling(out var _, out var rotation))
			{
				return rotation;
			}
			return Quaternion.identity;
		}
		internal set
		{
			AzurWorld.positionMgr.Set(EPosLedgerSource.LiveControlling, mainControlPosition, value);
		}
	}

	public Vector3 lastConfirmedPosition
	{
		get
		{
			if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.SwitchControl, out var snapshot))
			{
				return snapshot.position;
			}
			return Vector3.zero;
		}
		internal set
		{
			AzurWorld.positionMgr.Set(EPosLedgerSource.SwitchControl, value, lastConfirmedRotation);
		}
	}

	public Quaternion lastConfirmedRotation
	{
		get
		{
			if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.SwitchControl, out var snapshot))
			{
				return snapshot.rotation;
			}
			return Quaternion.identity;
		}
		internal set
		{
			AzurWorld.positionMgr.Set(EPosLedgerSource.SwitchControl, lastConfirmedPosition, value);
		}
	}

	public Vector3 playerBirthPos
	{
		get
		{
			if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth, EPosLedgerUsage.Unspecified, out var snapshot))
			{
				return snapshot.position;
			}
			return Vector3.zero;
		}
	}

	public Quaternion playerBirthRot
	{
		get
		{
			if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth, EPosLedgerUsage.Unspecified, out var snapshot))
			{
				return snapshot.rotation;
			}
			return Quaternion.identity;
		}
	}

	public EPlayerMainControlType mainControlType { get; internal set; }

	public int mainControlEntityId
	{
		get
		{
			return m_MainControlEntityId;
		}
		internal set
		{
			int num = m_MainControlEntityId;
			m_MainControlEntityId = value;
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_MainControlEntityId);
			aliveEntity?.GetEntity<AliveEntity>();
			playerEntity.GetEntity<PlayerEntity>().SetControllingEntity(aliveEntity);
			AzurWorld.playerMgr.Dispatch(EPlayerEvent.ESetMainControl, VarList.Get() < num < value);
			if (isMainPlayer)
			{
				LuaShitManager.GetTable("L_PlayerManager").DoAction("setMainControlEntityId", m_MainControlEntityId, playerId);
			}
		}
	}

	public int formationMainControlIndex
	{
		get
		{
			return m_FormationMainControlIndex;
		}
		set
		{
			int num = m_FormationMainControlIndex;
			m_FormationMainControlIndex = value;
			AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationMainControlIndexRefresh, VarList.Get() < num < m_FormationMainControlIndex);
		}
	}

	public bool isKiBoTransformMainControl => mainControlType == EPlayerMainControlType.KiBoTransform;

	public bool isMountMainControl => mainControlType == EPlayerMainControlType.Mount;

	public bool isFormationMainControl => mainControlType == EPlayerMainControlType.Formation;

	public bool isSandTableMainControl => mainControlType == EPlayerMainControlType.SandTable;

	public EPlayerReviveStatus reviveStatus
	{
		get
		{
			return m_ReviveStatus;
		}
		set
		{
			EPlayerReviveStatus ePlayerReviveStatus = m_ReviveStatus;
			m_ReviveStatus = value;
			VarList varList = VarList.Get();
			varList = varList < (int)ePlayerReviveStatus;
			varList = varList < (int)m_ReviveStatus;
			AzurWorld.playerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnReviveStatusRefresh, varList);
		}
	}

	public PetStore petData => StoreManager.GetStore<PetStore>();

	public void Initialize()
	{
		formationData.Initialize();
		heroData.Initialize();
	}

	public override void Clear()
	{
		playerId = 0u;
		baseInfoData.Clear();
		mapData.Clear();
		avatarData.Clear();
		attData.Clear();
		heroData.Clear();
		formationData.Clear();
		foreach (FormationHero value in formationHeroes.Values)
		{
			value.Dispose();
		}
		formationHeroes.Clear();
		ResetUnitData();
	}

	public override void ResetUnitData()
	{
		mountData.Clear();
		AzurWorld.positionMgr.Invalidate(EPosLedgerSource.SwitchControl | EPosLedgerSource.Mount | EPosLedgerSource.LiveControlling);
		mainControlType = EPlayerMainControlType.None;
		m_MainControlEntityId = 0;
		foreach (FormationHero value in formationHeroes.Values)
		{
			value.Clear();
		}
		heroDataIds.Clear();
		m_FormationMainControlIndex = 0;
		formationSwitchCD = 0.0;
		unbelievableTime = 0f;
		m_ReviveStatus = EPlayerReviveStatus.None;
		kiBoTransformData.Clear();
	}

	public bool GetIsNewPlayer()
	{
		return baseInfoData.isNewPlayer;
	}

	public FormationHero GetFormationHero()
	{
		return GetFormationHero(m_FormationMainControlIndex);
	}

	public FormationHero GetFormationHero(int index)
	{
		if (formationHeroes.TryGetValue(index, out var value))
		{
			return value;
		}
		return null;
	}

	public FormationHero GetFormationHero(ulong guid)
	{
		foreach (KeyValuePair<int, FormationHero> formationHero in formationHeroes)
		{
			AliveEntity aliveEntity = formationHero.Value.GetHeroEntity()?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.data.UUID == guid)
			{
				return formationHero.Value;
			}
		}
		return null;
	}

	public EntityHandle GetPetEntity()
	{
		return GetPetEntity(m_FormationMainControlIndex);
	}

	public EntityHandle GetPetEntity(int index)
	{
		if (formationHeroes.TryGetValue(index, out var value) && value.petEntityCreateStatus == EntityCreateStatus.Completed)
		{
			return EntityManager.GetEntity(value.petEntityId);
		}
		return null;
	}

	public EntityHandle GetHeroEntity()
	{
		return GetHeroEntity(m_FormationMainControlIndex);
	}

	public EntityHandle GetHeroEntity(int index)
	{
		if (formationHeroes.TryGetValue(index, out var value) && value.heroEntityCreateStatus == EntityCreateStatus.Completed)
		{
			return EntityManager.GetEntity(value.heroEntityId);
		}
		return null;
	}

	public EntityHandle GetPlayerMainControl(bool isMainHero = false)
	{
		if (isMainHero)
		{
			return GetHeroEntity();
		}
		return EntityManager.ControllingEntity;
	}

	public bool GetPlayerIsRidingMount()
	{
		if (mainControlType == EPlayerMainControlType.Mount)
		{
			return mountData.GetIsRidingMount();
		}
		return false;
	}

	public bool GetPlayerIsInRidingFlow()
	{
		if (mainControlType == EPlayerMainControlType.Mount)
		{
			return mountData.rideState != EMountRideState.Idle;
		}
		return false;
	}

	public bool GetPlayerIsMountTransitioning()
	{
		if (!mountData.isSkillLeaveAniPlaying)
		{
			if (mountData.rideState != EMountRideState.Idle)
			{
				return mountData.rideState != EMountRideState.Riding;
			}
			return false;
		}
		return true;
	}

	public bool TryGetMountSpeed(out float speed)
	{
		speed = 0f;
		if (mainControlType != EPlayerMainControlType.Mount)
		{
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return false;
		}
		AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
		if (entity == null || entity.characterMovement == null)
		{
			return false;
		}
		speed = entity.characterMovement.speed;
		return true;
	}

	public bool GetIsSwimming()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return false;
		}
		return controllingEntity.GetEntity<HeroEntity>()?.state.IsSwimming() ?? false;
	}

	public bool GetIsIdle()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return false;
		}
		return controllingEntity.GetEntity<HeroEntity>().state.currentFsmStateType == EFsmStateType.Idle;
	}

	public bool GetIsReviveStatus()
	{
		return reviveStatus != EPlayerReviveStatus.None;
	}

	public long GetCurrencyNum(int currencyId)
	{
		int num = 0;
		if (AzurWorld.BagMgr != null)
		{
			num = AzurWorld.BagMgr.GetDebtNum(currencyId);
		}
		if (currencyId == 901 || currencyId == 902)
		{
			AttrInfo attrValue = attData.GetAttrValue(901);
			AttrInfo attrValue2 = attData.GetAttrValue(902);
			num = AzurWorld.BagMgr.GetDebtNum(901) + AzurWorld.BagMgr.GetDebtNum(902);
			return attrValue.attrValue + attrValue2.attrValue - num;
		}
		return attData.GetAttrValue(currencyId).attrValue - num;
	}

	public long GetActCurrencyNum(int eventId, int currencyId)
	{
		return attData.GetActAttrValue(eventId, currencyId).attrValue;
	}

	public long GetElementCurrencyMaxNum(int currencyId)
	{
		int extraLimit = attData.GetAttrValue(currencyId).extraLimit;
		return TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(currencyId).maxNum + extraLimit;
	}

	public void SetUnbelievableTime()
	{
		int dataByDefaultInt = TDGameTable.GetDataByDefaultInt("WORLD_BATTLE_PROTECT", 0);
		unbelievableTime = Time.time + (float)dataByDefaultInt;
	}

	public bool IsUnbelievable()
	{
		if (unbelievableTime > 0f && Time.time <= unbelievableTime)
		{
			return true;
		}
		return false;
	}

	public bool GetIsSwitchInCd()
	{
		return formationSwitchCD > TimeUtility.Now;
	}

	public bool CheckMyPlayerIsMountCD()
	{
		return GetMyPlayerMountCDTime() > (double)TimeManager.globalTime;
	}

	public double GetMyPlayerMountCDTime()
	{
		return mountData.mountCdTime;
	}

	public bool CheckCanSwitchHero(int nextPosIndex)
	{
		FormationHero formationHero = GetFormationHero(formationMainControlIndex);
		FormationHero formationHero2 = GetFormationHero(nextPosIndex);
		if (formationHero2 == null)
		{
			return false;
		}
		if (formationHero2.heroEntityId == 0 && formationHero2.heroEntityCreateStatus == EntityCreateStatus.Completed)
		{
			return false;
		}
		return playerEntity.GetEntity<PlayerEntity>().CanSwitchHero(formationHero.heroEntityId, formationHero2.heroEntityId);
	}

	public bool IsFormationAce(int ignoreEntityId = 0)
	{
		foreach (FormationHero value in formationHeroes.Values)
		{
			if (value.heroEntityCreateStatus != EntityCreateStatus.Completed)
			{
				return false;
			}
			if (value.index != -1 && (ignoreEntityId == 0 || ignoreEntityId != value.heroEntityId) && value.heroEntityId != 0)
			{
				AliveEntity aliveEntity = EntityManager.GetHero(value.heroEntityId)?.GetEntity<AliveEntity>();
				if (aliveEntity != null && aliveEntity.IsValid() && !EntityManager.IsEntityDead(value.heroEntityId) && aliveEntity.data.aliveProperty.hp > 0f)
				{
					return false;
				}
			}
		}
		return true;
	}

	public int GetNextAliveHeroIndex(ulong uid)
	{
		Dictionary<int, FormationHero> dictionary = formationHeroes;
		int num = 1;
		List<FormationHero> list = new List<FormationHero>();
		for (int i = 0; i < dictionary.Count - 1; i++)
		{
			list.Add(dictionary.get_Item(i));
		}
		for (int j = 0; j < list.Count - 1; j++)
		{
			if (list.get_Item(j).heroEntityId != 0)
			{
				AliveEntity aliveEntity = EntityManager.GetHero(list.get_Item(j).heroEntityId)?.GetEntity<AliveEntity>();
				if (aliveEntity != null && aliveEntity.data.UUID == uid)
				{
					num = j + 1;
					break;
				}
			}
		}
		for (int k = num; k < list.Count; k++)
		{
			if (EntityManager.IsAliveHero(list.get_Item(k).heroEntityId))
			{
				return k;
			}
		}
		for (int l = 0; l < num; l++)
		{
			if (EntityManager.IsAliveHero(list.get_Item(l).heroEntityId))
			{
				return l;
			}
		}
		return -1;
	}

	internal int GetSwitchTargetHeroEntityId()
	{
		if (formationHeroes.TryGetValue(formationMainControlIndex, out var value))
		{
			EntityHandle heroEntity = value.GetHeroEntity();
			if (heroEntity != null)
			{
				return heroEntity.entity.data.entityId;
			}
		}
		foreach (KeyValuePair<int, FormationHero> formationHero in formationHeroes)
		{
			if (formationHero.Key >= 0)
			{
				EntityHandle heroEntity2 = formationHero.Value.GetHeroEntity();
				if (heroEntity2 != null)
				{
					formationMainControlIndex = formationHero.Key;
					return heroEntity2.entity.data.entityId;
				}
			}
		}
		return 0;
	}

	internal int GetSwitchTargetPetEntityId()
	{
		if (formationHeroes.TryGetValue(formationMainControlIndex, out var value))
		{
			EntityHandle petEntity = value.GetPetEntity();
			if (petEntity != null)
			{
				return petEntity.entity.data.entityId;
			}
		}
		return 0;
	}

	public void ClearSpawnPositionCache()
	{
		AzurWorld.positionMgr.Invalidate(EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth | EPosLedgerSource.SwitchControl);
	}

	internal void RecordPosAndRot(Vector3 pos, Quaternion rot)
	{
		mainControlPosition = pos;
		mainControlRotation = rot;
		lastConfirmedPosition = pos;
		lastConfirmedRotation = rot;
	}

	internal void RecordPosAndRotByControllingEnt()
	{
		if (TryGetControllingEntPosRot(out var pos, out var rot))
		{
			RecordPosAndRot(pos, rot);
		}
	}

	internal bool TryGetControllingEntPosRot(out Vector3 pos, out Quaternion rot)
	{
		pos = Vector3.zero;
		rot = Quaternion.identity;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return false;
		}
		AliveData aliveData = controllingEntity.GetEntity<AliveEntity>()?.data;
		if (aliveData == null)
		{
			return false;
		}
		pos = aliveData.GetPosition();
		rot = aliveData.GetRotation();
		return true;
	}

	public void SyncPlayerAttrInfo(PlayerAttrInfo dataAttrInfos)
	{
		attData.Populate(dataAttrInfos);
		VarList varList = VarList.Get();
		if (dataAttrInfos.attrs != null)
		{
			for (int i = 0; i < dataAttrInfos.attrs.Count; i++)
			{
				Protocal.Cs.AttrInfo attrInfo = dataAttrInfos.attrs.get_Item(i);
				varList.AddInt((int)attrInfo.attrId);
			}
		}
		AzurWorld.playerMgr.Dispatch(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, varList);
	}

	public void SyncPlayerWardrobeInfo(PlayerBasicInfo basicInfo)
	{
		if (basicInfo != null || basicInfo.wardrobe != null)
		{
			avatarData.Populate(basicInfo.wardrobe);
			avatarData.PopulateDecorate(basicInfo.clothesInfo);
			if (basicInfo.lastSexWardrobe != null)
			{
				lastSexAvatarData.Populate(basicInfo.lastSexWardrobe);
				lastSexAvatarData.PopulateDecorate(basicInfo.clothesInfo);
			}
		}
	}

	public void SyncClothesInfo(SCClothesInfo clothesInfo)
	{
		if (clothesInfo != null && clothesInfo.unlockClothes != null)
		{
			uint[] unlockClothes = clothesInfo.unlockClothes;
			foreach (uint item in unlockClothes)
			{
				unlockedClothes.Add((int)item);
			}
		}
	}

	public PlayerWardrobeData GetPlayerWardrobeDataBySex(int sex)
	{
		if (sex == avatarData.sex)
		{
			return avatarData;
		}
		if (sex == lastSexAvatarData.sex)
		{
			return lastSexAvatarData;
		}
		return null;
	}

	public void SyncHeroAttrInfo(HeroAttrInfo heroInfo)
	{
		heroData.SyncHeroAttrInfo(heroInfo);
	}

	public void SyncPlayerMapData(WorldMapPlayer data)
	{
		mapData.Populate(data);
	}

	public void SyncHeroCharData(SCCharDataRsp msgData)
	{
		heroData.SyncHeroCharData(msgData);
	}

	public void SyncOneHeroBaseInfo(HeroItemInfo heroInfo)
	{
		heroData.SyncOneHeroBaseInfo(heroInfo);
	}

	public void SyncFormationGroupData(List<GroupManager> data)
	{
		formationData.SyncFormationGroupData(data);
	}
}
