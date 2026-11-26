using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service.Map;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using Protocal.Cs;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyUnit : AzurUnit, IAreaUint
{
	public struct CreateHeroData
	{
		public int heroConfigId;

		public Vector3 position;

		public Quaternion rotation;

		public InjectData.ChampionFormationData championFormationData;

		public int aiId;

		public bool isAIControl;

		public int objID;
	}

	public struct CreateLoadPriorityData
	{
		public bool overrideDefaultPriority;

		public LoadPriority loadPriority;

		public Func<(bool, LoadPriority)> getDynamicPriorityFunc;
	}

	private bool m_IsClearCachePos;

	private ESvrObjPresenceState m_ServerPresenceState;

	private int m_AOIItemSID;

	private Dictionary<int, float> m_DisappearingAOIItemDict = new Dictionary<int, float>();

	private float m_DisappearingTime;

	private ulong m_EdureBuffId;

	private Lens.Gameplay.Modules.BigWorld.EEntityScene m_DefaultScene = Lens.Gameplay.Modules.BigWorld.EEntityScene.World;

	private bool m_IsCreateWithEffect;

	private bool m_IsInBattle;

	private bool m_IsRemoving;

	private Action m_ClearCachePosCb;

	private int m_IgnoreReason;

	public ulong UUID { get; private set; }

	public ulong ServerAgentUid { get; private set; }

	internal bool IsFromServerSync => BelongGroup?.IsFromServerSync ?? false;

	internal bool IsLocalDirectCreate
	{
		get
		{
			if (!IsFromServerSync)
			{
				return BelongGroup?.IsLocalDirectCreate ?? false;
			}
			return false;
		}
	}

	internal EEnemyPresenceRequestState ServerPresenceRequestState { get; private set; }

	public FightObjType ObjType { get; private set; }

	public int ObjID { get; private set; }

	public int ObjIndex { get; private set; }

	public int AOIItemSID => m_AOIItemSID;

	internal bool IsAppearanceRebuildPending { get; private set; }

	public EnemyGroupUnit BelongGroup { get; private set; }

	public Vector3 BornPosition { get; private set; }

	public Quaternion BornRotation { get; private set; }

	public int SpecialTypeParam { get; private set; }

	public int SpecialColorParam { get; private set; }

	public int ColorfulId { get; private set; }

	public int EntityID { get; private set; }

	public int EnemyPackId { get; private set; }

	public EntityHandle Entity => EntityManager.GetEntity(EntityID);

	public EntityHandle monsterEntity => EntityManager.GetEntity(EntityID);

	public EEnemyUnitStateType StateType { get; private set; }

	public bool IsInGroupBehavior { get; private set; }

	public EnemyUnitKey Key => new EnemyUnitKey
	{
		ObjType = ObjType,
		ObjID = ObjID,
		ObjIndex = ObjIndex
	};

	public bool isCanUpdate { get; private set; }

	public bool IsIgnoreAOI => m_IgnoreReason > 0;

	public override GameplayTagContainer gameplayTagContainer
	{
		get
		{
			if (monsterEntity == null || monsterEntity.entity == null)
			{
				return null;
			}
			return monsterEntity.entity.data.gameplayTagContainer;
		}
	}

	private FightSetInfo FightSetInfo => BelongGroup?.FightSetInfo ?? new FightSetInfo
	{
		UUID = UUID,
		BattleRelationSetType = EBattleRelationSetType.EnemyGroup,
		CampType = ECampType.Monster
	};

	public bool isDynamic => ObjType == FightObjType.FOMobMonster;

	public event Action<EnemyUnit> EventOnEnemyEntityCreate;

	public event Action<EnemyUnit> EventOnEnemyEntityDestroy;

	public event Action<EnemyUnit> EventOnEnemyRemoved;

	public event Action<EnemyUnit, bool> EventOnEnemyDying;

	public event Action<EnemyUnit> EventOnEnemyDead;

	public event Action<EnemyUnit, DamageRecord> EventOnEnemyTakeDamage;

	public event Action<EnemyUnit> EventOnEnemyRefresh;

	protected override void OnCreate(VarList varlist = null)
	{
		if (varlist == null)
		{
			MJLog.LogError("创建怪物缺少创建参数！", ELogModule.EnemyGroup);
			return;
		}
		BelongGroup = (EnemyGroupUnit)varlist.GetObject(0);
		ObjIndex = varlist.GetInt(1);
		ObjType = BelongGroup.ObjType;
		ObjID = BelongGroup.ObjID;
		UUID = EntityManager.GetMonsterUUID(ObjID, ObjIndex, ObjType);
		ServerAgentUid = 0uL;
		m_ServerPresenceState = ESvrObjPresenceState.None;
		ServerPresenceRequestState = EEnemyPresenceRequestState.None;
		EnemyPackId = varlist.GetInt(2);
		StateType = EEnemyUnitStateType.None;
		m_DisappearingTime = 1.5f;
		RefreshObjectControlState();
		AddListener();
	}

	protected override void OnDispose(VarList varlist = null)
	{
		if (m_DisappearingAOIItemDict != null && m_DisappearingAOIItemDict.Count > 0)
		{
			List<int> list = AzurCollectionPool<List<int>, int>.Get();
			list.Clear();
			list.AddRange(m_DisappearingAOIItemDict.Keys);
			foreach (int item in list)
			{
				AzurWorld.AOI.RemoveItem(item);
			}
			m_DisappearingAOIItemDict.Clear();
			list.Clear();
			AzurCollectionPool<List<int>, int>.Release(list);
		}
		RemoveEnemy();
		RemoveListener();
		EventOnEnemyDead = null;
		EventOnEnemyDying = null;
		EventOnEnemyEntityDestroy = null;
		EventOnEnemyEntityCreate = null;
		EventOnEnemyTakeDamage = null;
		EventOnEnemyRemoved = null;
		EventOnEnemyRefresh = null;
		SetServerAgentUid(0uL);
		ObjID = 0;
		ObjType = FightObjType.FONone;
		ObjIndex = 0;
		m_ServerPresenceState = ESvrObjPresenceState.None;
		ServerPresenceRequestState = EEnemyPresenceRequestState.None;
		StateType = EEnemyUnitStateType.None;
		IsAppearanceRebuildPending = false;
		BelongGroup = null;
		IsInGroupBehavior = false;
		m_IsCreateWithEffect = false;
		m_DefaultScene = Lens.Gameplay.Modules.BigWorld.EEntityScene.None;
		m_IsInBattle = false;
		m_IsRemoving = false;
		m_IgnoreReason = 0;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (StateType == EEnemyUnitStateType.Dead)
		{
			RemoveEnemy();
		}
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (m_DisappearingAOIItemDict == null || m_DisappearingAOIItemDict.Count <= 0)
		{
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
		list2.Clear();
		list.Clear();
		list2.AddRange(m_DisappearingAOIItemDict.Keys);
		foreach (int item in list2)
		{
			float num = m_DisappearingAOIItemDict.get_Item(item);
			if (num <= deltaTime)
			{
				list.Add(item);
			}
			else
			{
				m_DisappearingAOIItemDict.set_Item(item, num - deltaTime);
			}
		}
		foreach (int item2 in list)
		{
			AzurWorld.AOI.RemoveItem(item2);
			m_DisappearingAOIItemDict.Remove(item2);
		}
		list2.Clear();
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
		AzurCollectionPool<List<int>, int>.Release(list2);
	}

	public override string ToString()
	{
		bool flag = AzurWorld.service.entity.TryGetEntitySyncBlock(UUID, out var syncBlock);
		return $"EnemyUnit-ObjType:{ObjType}-ObjID:{ObjID}-ObjIndex:{ObjIndex}-EntityID:{EntityID}-StateType:{StateType}--BornPosition:{BornPosition}--BornRotation:{BornRotation}--UUID:{UUID}---EnemyPackId:{EnemyPackId}--isDynamic:{isDynamic} - hadFIndHp:{flag} - hp: {syncBlock.hp}";
	}

	public void CreateEntity(Vector3 position, Quaternion rotation, Lens.Gameplay.Modules.BigWorld.EEntityScene defaultScene = Lens.Gameplay.Modules.BigWorld.EEntityScene.World, bool withEffect = false, int specialType = 0, int specialColor = 0, int colorfulId = 0, bool isBattleCreate = false, float customAoiRange = 0f, EAOIItemCreateSource createSource = EAOIItemCreateSource.Unknown, int createSourceExpandData = 0, CreateLoadPriorityData loadPriorityData = default(CreateLoadPriorityData))
	{
		bool flag = specialType != SpecialTypeParam || specialColor != SpecialColorParam;
		if (flag)
		{
			Disappear();
			BelongGroup?.NotifyEnemyReplacedDuringBattleStory(ObjIndex);
			IsAppearanceRebuildPending = true;
		}
		if (!isDynamic)
		{
			UUID = EntityManager.GetMonsterUUID(ObjID, ObjIndex, ObjType);
		}
		if (IsDeadBySyncData())
		{
			if (StateType == EEnemyUnitStateType.Dying || StateType == EEnemyUnitStateType.Dead || m_AOIItemSID != 0)
			{
				RemoveEnemy();
			}
			return;
		}
		if (isBattleCreate && !IsHadHp())
		{
			RemoveEnemy();
			if (EventOnEnemyDying != null)
			{
				EventOnEnemyDying(this, arg2: true);
			}
			return;
		}
		if (EnemyGroupManager.ENEMY_MAX_COUNT > 0 && ObjIndex >= EnemyGroupManager.ENEMY_MAX_COUNT)
		{
			RemoveEnemy();
			return;
		}
		if (isDynamic)
		{
			CreateEntityWithOutAoi(position, rotation, defaultScene, withEffect, specialColor, specialType, colorfulId);
			return;
		}
		bool needResetStarColor = colorfulId != ColorfulId;
		if (StateType == EEnemyUnitStateType.Dying || StateType == EEnemyUnitStateType.Dead)
		{
			RemoveEnemy();
		}
		BornPosition = position;
		BornRotation = rotation;
		SpecialTypeParam = specialType;
		SpecialColorParam = specialColor;
		ColorfulId = colorfulId;
		ESvrObjPresenceState serverPresenceStateForSync = GetServerPresenceStateForSync();
		if (m_AOIItemSID != 0)
		{
			AzurWorld.AOI.SetRecvSvrSync(m_AOIItemSID, serverPresenceStateForSync, refresh: true);
			RefreshEnemyEntity(needResetStarColor);
			return;
		}
		m_IsCreateWithEffect = withEffect;
		m_DefaultScene = defaultScene;
		if (EnemyPackId <= 0)
		{
			MJLog.LogError(StringTool.Format("此时 EnemyPackId 值非法，无法创建entity info:{0}", this), ELogModule.EnemyGroup);
			RemoveEnemy();
			return;
		}
		if (EntityLevelUtility.GetEnemyLevel(EnemyPackId, playableCreateWorldmapId: EntityLevelUtility.GetPlayableCreateWorldmapId(BelongGroup), objId: ObjID, Index: ObjIndex, taskId: BelongGroup.belongTaskId) <= 0)
		{
			MJLog.LogError(StringTool.Format("怪物组[{0}]的槽位{1}的等级为0", BelongGroup.GroupID, ObjIndex), ELogModule.EnemyGroup);
			RemoveEnemy();
			return;
		}
		StateType = EEnemyUnitStateType.Loading;
		float aoiRange = 0f;
		bool isAoiHeight = false;
		if (customAoiRange > 0f)
		{
			aoiRange = customAoiRange;
		}
		else
		{
			TDWorldmap data = TDWorldmapTable.GetData(ObjID, BelongGroup.WorldID);
			if (data != null)
			{
				TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
				if (data2 != null)
				{
					aoiRange = data2.aoiRange;
					isAoiHeight = data2.aoiHeight;
				}
			}
		}
		if (flag)
		{
			RequestServerDeleteForAppearanceRebuild();
			serverPresenceStateForSync = GetServerPresenceStateForSync();
		}
		m_AOIItemSID = AzurWorld.AOI.CreateEnemy(Key, BornPosition, specialType, OnAfterAOICreateEntity, OnBeforeAOIDestroyEntity, ref m_ClearCachePosCb, loadPriorityData.overrideDefaultPriority ? loadPriorityData.loadPriority : GetLoadPriority(), loadPriorityData.getDynamicPriorityFunc, aoiRange, isAoiHeight, createSource, createSourceExpandData, IsFromServerSync, serverPresenceStateForSync, IsLocalDirectCreate);
		_ = string.Empty;
		if (EntityManager.ControllingEntity == null)
		{
			_ = "PlayerCreate:" + false + " PlayerDataCreate:" + false + $"PlayerPos :{Vector3.zero}";
		}
		else if (EntityManager.ControllingEntity.entity.data == null)
		{
			_ = "PlayerCreate:" + true + " PlayerDataCreate:" + false + " " + $"PlayerPos : {Vector3.zero}";
		}
		else
		{
			_ = "PlayerCreate:" + (EntityManager.ControllingEntity != null) + " PlayerDataCreate:" + (EntityManager.ControllingEntity.entity.data != null) + " " + $"PlayerPos :{EntityManager.ControllingEntity.entity.data.GetPosition()}";
		}
		InteralRefreshAOIIgnore();
	}

	public void ClearCachePos()
	{
		m_IsClearCachePos = true;
	}

	public int GetConfigId()
	{
		return TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(EnemyPackId).enemyId;
	}

	public EEnemySpecialCreateType GetSpecialCreateType()
	{
		return (EEnemySpecialCreateType)TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(EnemyPackId).specialCreateType;
	}

	public EntityManager.CreateMonsterData GetMonsterCreateData()
	{
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(BelongGroup.GroupID);
		int enemyPackId = EnemyPackId;
		TDEnemyPack data2 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyPackId);
		EEnemySpecialCreateType specialCreateType = (EEnemySpecialCreateType)data2.specialCreateType;
		if (specialCreateType != EEnemySpecialCreateType.None)
		{
			MJLog.LogError("尝试创建的enemyUnit对应的entity不是monster,enemyPackId:{0},创建类型为{1},将返回空CreateMonsterData", enemyPackId, specialCreateType.ToString(), ELogModule.EnemyGroup);
			return default;
		}
		int enemyId = data2.enemyId;
		int playableCreateWorldmapId = EntityLevelUtility.GetPlayableCreateWorldmapId(BelongGroup);
		int enemyLevel = EntityLevelUtility.GetEnemyLevel(enemyPackId, ObjID, ObjIndex, BelongGroup.belongTaskId, playableCreateWorldmapId);
		int enemyAI = data.GetEnemyAI(ObjIndex);
		int worldFsmId = data.GetWorldFsmId(ObjIndex).GetValueOrDefault();
		if (ObjType == FightObjType.FOMonster)
		{
			TDWorldmap data3 = TDWorldmapTable.GetData(ObjID, BelongGroup.WorldID);
			if (data3 != null && data3.fsm > 0)
			{
				worldFsmId = data3.fsm;
			}
		}
		EntityManager.CreateMonsterData result = new EntityManager.CreateMonsterData
		{
			position = BornPosition,
			rotation = BornRotation,
			networkState = GetCreateNetworkState(),
			configID = enemyId,
			lv = enemyLevel,
			defaultScene = m_DefaultScene
		};
		if (BelongGroup != null)
		{
			result.campType = BelongGroup.CampType;
		}
		else
		{
			result.campType = ECampType.Monster;
		}
		result.fightType = ObjType;
		result.isWorldMonster = true;
		result.belongUnit = this;
		result.aiId = enemyAI;
		result.worldFsmId = worldFsmId;
		result.guid = ObjID;
		result.isPreloadCreate = AzurWorld.service.map.IsPreloadObject(ObjID);
		result.createWithEffect = m_IsCreateWithEffect;
		result.specialTypeParam = SpecialTypeParam;
		result.specialColorParam = SpecialColorParam;
		result.colorfulId = ColorfulId;
		result.uncatchableType = data2.uncatchableType;
		result.enemyPackId = enemyPackId;
		result.attScale = BelongGroup.attScaleList;
		result.spawnerId = BelongGroup.SpawnerId;
		result.hideViewWhenCreate = BelongGroup.hideViewWhenCreate;
		result.hideViewSource = EntityVisibleData.EEntityVisibleSourceType.WorldControl;
		result.corpseTime = BelongGroup.CorpseTime;
		if (BelongGroup.randPropertySkills != null)
		{
			result.randPropSkills = new List<int>();
			result.randPropSkills.AddRange(BelongGroup.randPropertySkills);
		}
		return result;
	}

	public CreateHeroData GetHeroCreateData(int enemyPackID, ulong uuid)
	{
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(BelongGroup.GroupID);
		TDEnemyPack data2 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyPackID);
		EEnemySpecialCreateType specialCreateType = (EEnemySpecialCreateType)data2.specialCreateType;
		CreateHeroData result = default;
		if (specialCreateType != EEnemySpecialCreateType.Hero)
		{
			MJLog.LogError("尝试创建的enemyUnit对应的entity不是Hero,enemyPackId:{0},创建类型为{1}", enemyPackID, specialCreateType.ToString(), ELogModule.EnemyGroup);
			return result;
		}
		int enemyId = data2.enemyId;
		TDHero data3 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(enemyId);
		int playableCreateWorldmapId = EntityLevelUtility.GetPlayableCreateWorldmapId(BelongGroup);
		int enemyLevel = EntityLevelUtility.GetEnemyLevel(enemyPackID, ObjID, ObjIndex, BelongGroup.belongTaskId, playableCreateWorldmapId);
		result.position = BornPosition;
		result.rotation = BornRotation;
		result.heroConfigId = enemyId;
		result.aiId = data.GetEnemyAI(ObjIndex);
		result.isAIControl = true;
		result.objID = ObjID;
		InjectData.ChampionFormationData championFormationData = HeroHelper.GetChampionFormationData(null, enemyId);
		championFormationData.championLv = enemyLevel;
		int num = MyMath.Max(1, enemyLevel);
		int templateID = data2.templateID;
		int key = (3000 + templateID) * 1000 + num;
		TDTemplateValue data4 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data3.propertyId).baseAttributeId);
		TDTemplateValue data5 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
		Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> dictionary = FormulaUtility.CalculateAttribute(data4, data5);
		if (championFormationData.attrs != null)
		{
			foreach (Lens.Gameplay.Modules.BigWorld.AttrInfo value in dictionary.Values)
			{
				championFormationData.attrs.Add(value);
			}
		}
		championFormationData.isAiControl = true;
		championFormationData.serviceID = uuid;
		championFormationData.PlayerID = AzurWorld.playerMgr.myPlayerId;
		championFormationData.aiId = data.GetEnemyAI(ObjIndex);
		result.championFormationData = championFormationData;
		return result;
	}

	public ControlProperty.EMoveType GetDefaultMoveType()
	{
		ControlProperty.EMoveType defaultMoveType = (ControlProperty.EMoveType)TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(GetConfigId()).defaultMoveType;
		if (BelongGroup != null)
		{
			TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(BelongGroup.GroupID);
			if (data.GetDefaultMoveType(ObjIndex) > 0)
			{
				defaultMoveType = (ControlProperty.EMoveType)data.GetDefaultMoveType(ObjIndex);
			}
		}
		return defaultMoveType;
	}

	public EMonsterType GetMonsterType()
	{
		return (EMonsterType)TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(GetConfigId()).enemyType;
	}

	public EntityManager.CreateKiBoBossData GetKiboBossCreateData()
	{
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(BelongGroup.GroupID);
		int enemyPackId = EnemyPackId;
		TDEnemyPack data2 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyPackId);
		EEnemySpecialCreateType specialCreateType = (EEnemySpecialCreateType)data2.specialCreateType;
		if (specialCreateType != EEnemySpecialCreateType.None)
		{
			MJLog.LogError("尝试创建的enemyUnit对应的entity不是monster,enemyPackId:{0},创建类型为{1},将返回空CreateMonsterData", enemyPackId, specialCreateType.ToString(), ELogModule.EnemyGroup);
			return default;
		}
		int enemyId = data2.enemyId;
		int playableCreateWorldmapId = EntityLevelUtility.GetPlayableCreateWorldmapId(BelongGroup);
		int enemyLevel = EntityLevelUtility.GetEnemyLevel(enemyPackId, ObjID, ObjIndex, BelongGroup.belongTaskId, playableCreateWorldmapId);
		data.GetEnemyAI(ObjIndex);
		data.GetWorldFsmId(ObjIndex).GetValueOrDefault();
		if (ObjType == FightObjType.FOMonster)
		{
			TDWorldmap data3 = TDWorldmapTable.GetData(ObjID, BelongGroup.WorldID);
			if (data3 != null && data3.fsm > 0)
			{
				_ = data3.fsm;
			}
		}
		EntityManager.CreateKiBoBossData result = new EntityManager.CreateKiBoBossData
		{
			position = BornPosition,
			rotation = BornRotation
		};
		EPlayerNetworkState networkState = ((!BelongGroup.IsObjectControled) ? EPlayerNetworkState.RemoteControlled : EPlayerNetworkState.LocalControlled);
		result.networkState = networkState;
		result.configID = enemyId;
		result.level = enemyLevel;
		result.campType = (ECampType)data2.eCampType;
		result.enemyPackId = enemyPackId;
		result.uuid = UUID;
		return result;
	}

	public void Disappear()
	{
		if (m_AOIItemSID == 0 && !isDynamic)
		{
			return;
		}
		if (EntityID == 0)
		{
			RemoveEnemy();
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(EntityID);
		if (entity != null && entity.entity != null && entity.entity is MonsterEntity monsterEntity)
		{
			monsterEntity.Disappear(m_DisappearingTime);
		}
		if (!isDynamic)
		{
			if (m_DisappearingAOIItemDict == null)
			{
				m_DisappearingAOIItemDict = new Dictionary<int, float>();
			}
			m_DisappearingAOIItemDict.set_Item(m_AOIItemSID, m_DisappearingTime);
			m_AOIItemSID = 0;
		}
		ResetEntityId();
		StateType = EEnemyUnitStateType.None;
	}

	public void RemoveEnemy()
	{
		if (m_IsRemoving)
		{
			return;
		}
		m_IsRemoving = true;
		StateType = EEnemyUnitStateType.None;
		IsAppearanceRebuildPending = false;
		if (m_AOIItemSID != 0)
		{
			AzurWorld.AOI.RemoveItem(m_AOIItemSID);
			m_AOIItemSID = 0;
			if (EventOnEnemyRemoved != null)
			{
				EventOnEnemyRemoved(this);
			}
		}
		RemoveEntity();
		m_IsRemoving = false;
	}

	public void StartLosePatienceBack()
	{
		if (this.monsterEntity != null && this.monsterEntity.entity != null)
		{
			this.monsterEntity.entity.data.gameplayTagContainer.AddTag("Monster.LosePatience");
			if (this.monsterEntity.entity is MonsterEntity monsterEntity)
			{
				monsterEntity.SetBattleBloodShow(show: true, VisibleConst.EBattleBloodShowReason.HomingBack);
			}
		}
	}

	public void AddLosePatienceBackElement(int elementId)
	{
		if (monsterEntity != null && monsterEntity.entity != null && monsterEntity.entity is AliveEntity aliveEntity)
		{
			RemoveLosePatienceBackElement();
			if (!AliveElementSystem.HasElement(monsterEntity, elementId, out var uniqueId))
			{
				ConfigObject element = SkillConfigManager.GetElement(elementId);
				IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
				element2.SetExecutor(monsterEntity, monsterEntity);
				element2.Parse(element, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
				element2.forever = true;
				aliveEntity.Execute(element2);
				m_EdureBuffId = element2.uniqueId;
			}
			else
			{
				m_EdureBuffId = uniqueId;
			}
		}
	}

	public void RemoveLosePatienceBackElement()
	{
		if (monsterEntity != null && monsterEntity.entity != null && m_EdureBuffId != 0L)
		{
			FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
			filterElementTransmitArgs.uniqueId = m_EdureBuffId;
			monsterEntity.entity.Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
			filterElementTransmitArgs.Free();
			m_EdureBuffId = 0uL;
		}
	}

	public void EndLoasePatienceBack()
	{
		if (this.monsterEntity != null && this.monsterEntity.entity != null && this.monsterEntity.entity is MonsterEntity monsterEntity)
		{
			RemoveLosePatienceBackElement();
			monsterEntity.OpenRecoverBloodShow();
			monsterEntity.SetBattleBloodShow(show: false, VisibleConst.EBattleBloodShowReason.HomingBack);
			monsterEntity.ResetMonsterState();
		}
	}

	public void EnterGroupBehavior()
	{
		IsInGroupBehavior = true;
		BelongGroup.GetComponent<EnemyGroupAIComponent>().RefreshGroupAI();
	}

	public void LeaveGroupBehavior()
	{
		IsInGroupBehavior = false;
		BelongGroup.GetComponent<EnemyGroupAIComponent>().RefreshGroupAI();
	}

	public void FindPoint()
	{
		StateType = EEnemyUnitStateType.FindPoint;
	}

	public bool IsHadHp()
	{
		if (AzurWorld.service.entity.TryGetEntitySyncBlock(UUID, out var syncBlock))
		{
			return syncBlock.hp > 0;
		}
		return false;
	}

	public bool IsDeadBySyncData()
	{
		if (!AzurWorld.service.entity.TryGetEntitySyncBlock(UUID, out var syncBlock))
		{
			return false;
		}
		if (syncBlock.aliveState == AliveStateType.ASTDead)
		{
			return true;
		}
		if (syncBlock.GetHp(out var _hp))
		{
			return _hp <= 0;
		}
		return false;
	}

	public void SetInBattle(bool isInBattle)
	{
		m_IsInBattle = isInBattle;
		bool ignore = isInBattle && BattleRelationUtil.IsInMyBusinessBattle(FightSetInfo);
		SetIgnoreAOI(ignore, EEnemyIgnoreAOIReason.Battle);
	}

	public bool IsAlive()
	{
		if (StateType != EEnemyUnitStateType.FindPoint && StateType != EEnemyUnitStateType.Loading)
		{
			return StateType == EEnemyUnitStateType.Loaded;
		}
		return true;
	}

	public bool IsExist()
	{
		if (!IsAlive())
		{
			return StateType == EEnemyUnitStateType.Dying;
		}
		return true;
	}

	public void RefreshObjectControlState()
	{
		SetIgnoreAOI(BelongGroup.IsInMultiPlayerObjectControled, EEnemyIgnoreAOIReason.MulitPlayerControled);
		if (this.monsterEntity != null && this.monsterEntity.entity != null)
		{
			if (this.monsterEntity.entity is MonsterEntity monsterEntity)
			{
				monsterEntity.RefreshEnemyGroupControlState();
			}
			else if (this.monsterEntity.entity is KiBoBossEntity kiBoBossEntity)
			{
				kiBoBossEntity.RefreshEnemyGroupControlState();
			}
		}
	}

	private EPlayerNetworkState GetCreateNetworkState()
	{
		if (!BelongGroup.IsObjectControled)
		{
			return EPlayerNetworkState.RemoteControlled;
		}
		return EPlayerNetworkState.LocalControlled;
	}

	public void SetIgnoreAOI(bool ignore, EEnemyIgnoreAOIReason reason)
	{
		bool isIgnoreAOI = IsIgnoreAOI;
		if (ignore)
		{
			m_IgnoreReason |= 1 << (int)reason;
		}
		else
		{
			m_IgnoreReason &= ~(1 << (int)reason);
		}
		if (isIgnoreAOI != IsIgnoreAOI)
		{
			InteralRefreshAOIIgnore();
		}
	}

	private void InteralRefreshAOIIgnore()
	{
		if (m_AOIItemSID != 0)
		{
			AzurWorld.AOI.SetIgnoreRangeCheck(m_AOIItemSID, IsIgnoreAOI);
		}
	}

	private void AddListener()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnWorldLevelChange, OnWorldLevelChange);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerDayChange, OnServerDayChange);
		EntityManager.AddOnEntityDeadHandler(OnEntityDead);
		EntityManager.AddOnEntityDyingHandler(OnEntityDying);
	}

	private void RemoveListener()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnWorldLevelChange, OnWorldLevelChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerDayChange, OnServerDayChange);
		EntityManager.RemoveOnEntityDeadHandler(OnEntityDead);
		EntityManager.RemoveOnEntityDyingHandler(OnEntityDying);
	}

	private void CheckCatchState(EntityHandle _monster, int _damage)
	{
		if (_monster.GetEntity<AliveEntity>().data.aliveProperty.luaHp - _damage <= 0 && Macro.IsBattleSimulator)
		{
			AzurWorld.PetCatchManagerMgr.SetMonsterBreakCatch(_monster);
		}
	}

	private void RefreshEnemyEntity(bool needResetStarColor = false, bool isWorldDifficultyChange = false)
	{
		if (this.monsterEntity != null && this.monsterEntity.entity != null)
		{
			int level = this.monsterEntity.entity.data.level;
			int num = EntityLevelUtility.GetEnemyLevel(playableCreateWorldmapId: EntityLevelUtility.GetPlayableCreateWorldmapId(BelongGroup), enemyPackId: EnemyPackId, objId: BelongGroup.ObjID, Index: ObjIndex, taskId: BelongGroup.belongTaskId);
			if (level != num)
			{
				if (isWorldDifficultyChange)
				{
					AzurWorld.service.entity.RemoveUnBattleSyncBlockData(ObjID);
				}
				SyncLevelData syncLevelData = ClassManager.Get<SyncLevelData>();
				syncLevelData.level = num;
				this.monsterEntity.entity.OnSyncServerData(ESyncServerDataType.EntityLevel, syncLevelData);
			}
			if (needResetStarColor && this.monsterEntity.entity is MonsterEntity monsterEntity)
			{
				monsterEntity.OnSetStarColor(ColorfulId);
			}
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(EntityID);
		if (entity != null && entity.entity != null && entity.entity is HeroEntity heroEntity)
		{
			int level2 = heroEntity.data.level;
			int num2 = EntityLevelUtility.GetEnemyLevel(playableCreateWorldmapId: EntityLevelUtility.GetPlayableCreateWorldmapId(BelongGroup), enemyPackId: EnemyPackId, objId: ObjID, Index: ObjIndex, taskId: BelongGroup.belongTaskId);
			if (level2 != num2)
			{
				ClassManager.Get<SyncLevelData>().level = num2;
				int num3 = MyMath.Max(1, num2);
				int templateID = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(EnemyPackId).templateID;
				int key = (3000 + templateID) * 1000 + num3;
				TDTemplateValue data = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(heroEntity.data.unitPropertyConfig.baseAttributeId);
				TDTemplateValue data2 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
				Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> baseAttritube = FormulaUtility.CalculateAttribute(data, data2);
				heroEntity.data.SetAllBasePropertyValue(baseAttritube);
				RefreshHudTransmitArgs refreshHudTransmitArgs = ClassManager.Get<RefreshHudTransmitArgs>();
				refreshHudTransmitArgs.HudType = WorldHudDefine.EWorldHudType.Level;
				heroEntity.Transmit(ETransmitType.RefreshHUD, refreshHudTransmitArgs);
				refreshHudTransmitArgs.Free();
			}
		}
	}

	private void OnAfterAOICreateEntity(int aoiSID, int entityID)
	{
		if (!isDynamic && aoiSID != m_AOIItemSID)
		{
			MJLog.LogError(StringTool.Format("AOI创建错误回调了{0} {1}", aoiSID, m_AOIItemSID), ELogModule.EnemyGroup);
			return;
		}
		EntityID = entityID;
		IsAppearanceRebuildPending = false;
		RefreshObjectControlState();
		RegisterArea();
		StateType = EEnemyUnitStateType.Loaded;
		isCanUpdate = true;
		EventOnEnemyRefresh?.Invoke(this);
		if (this.monsterEntity != null && this.monsterEntity.entity != null && this.monsterEntity.entity is MonsterEntity monsterEntity)
		{
			AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(this.monsterEntity);
			AzurWorld.InteractMgr.TryAddWorldInteractComponent(this.monsterEntity);
			monsterEntity.handler.onCommonDamageRecordHandler.Add(OnEntityTakenDmg);
		}
		EntityHandle entity = EntityManager.GetEntity(EntityID);
		if (entity != null && entity.entity != null)
		{
			if (entity.entity is HeroEntity heroEntity)
			{
				heroEntity.data.SetIsAIControl(value: true);
				heroEntity.handler.onCommonDamageRecordHandler.Add(OnEntityTakenDmg);
				CommonValueTransmitArgs commonValueTransmitArgs = ClassManager.Get<CommonValueTransmitArgs>();
				commonValueTransmitArgs.SetBool(val: true);
				heroEntity.Transmit(ETransmitType.HeroAutoFightStateChange, commonValueTransmitArgs);
				ClassManager.Free(commonValueTransmitArgs);
			}
			RefreshEnemyEntity();
			if ((BelongGroup == null || BelongGroup.CurrentEnemyState != EWorldEnemyState.LosePatience) && this.monsterEntity != null && this.monsterEntity.entity is MonsterEntity monsterEntity2)
			{
				monsterEntity2.SetBattleBloodShow(show: false, VisibleConst.EBattleBloodShowReason.HomingBack);
			}
			if (EventOnEnemyEntityCreate != null)
			{
				EventOnEnemyEntityCreate(this);
			}
			if (this.monsterEntity != null && this.monsterEntity.entity != null && this.monsterEntity.entity is MonsterEntity monsterEntity3 && BelongGroup.CurrentEnemyState == EWorldEnemyState.Battle && !monsterEntity3.IsInBattle && !monsterEntity3.IsInBornToBattle())
			{
				monsterEntity3.BornToBattle();
			}
			if (AzurWorld.service.entity.TryGetEntitySyncBlock(UUID, out var syncBlock) && syncBlock.hp <= 0)
			{
				AzurWorld.visbleMgr.SetEntityVisible(show: false, entityID, EEntityHideSource.EnemyDead);
				RemoveEnemy();
				return;
			}
			VarList varList = VarList.Get();
			varList.AddInt(ObjID);
			varList.AddInt(EntityID);
			EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.OnGroupMonsterCreated, varList);
		}
	}

	private void OnBeforeAOIDestroyEntity(int aoiSID, int entityID)
	{
		if (m_DisappearingAOIItemDict != null && m_DisappearingAOIItemDict.Remove(aoiSID))
		{
			AzurWorld.AOI.RemoveItem(aoiSID);
		}
		else
		{
			if (aoiSID != m_AOIItemSID)
			{
				return;
			}
			if (BelongGroup.CurrentEnemyState == EWorldEnemyState.LosePatience)
			{
				ClearCachePos();
			}
			if (m_IsClearCachePos)
			{
				m_ClearCachePosCb?.Invoke();
				m_IsClearCachePos = false;
			}
			bool flag = false;
			if (StateType == EEnemyUnitStateType.Dying || StateType == EEnemyUnitStateType.Dead)
			{
				flag = true;
				if (EventOnEnemyDead != null)
				{
					EventOnEnemyDead(this);
				}
			}
			else if (StateType == EEnemyUnitStateType.Loaded)
			{
				StateType = EEnemyUnitStateType.Loading;
			}
			else if (StateType != EEnemyUnitStateType.None && StateType != EEnemyUnitStateType.Loading)
			{
				MJLog.LogError(StringTool.Format("EnemyUnit AOI销毁错误 {0} {1}", aoiSID, this), ELogModule.EnemyGroup);
			}
			if (EventOnEnemyEntityDestroy != null)
			{
				EventOnEnemyEntityDestroy(this);
			}
			ResetEntityId();
			isCanUpdate = false;
			EventOnEnemyRefresh?.Invoke(this);
			if (flag)
			{
				RemoveEnemy();
			}
		}
	}

	private void ResetEntityId()
	{
		if (EntityID > 0)
		{
			UnRegisterArea();
		}
		EntityID = 0;
	}

	private void OnEntityDying(EntityHandle entityHandle)
	{
		if (entityHandle.IsValid() && entityHandle.entity.data.entityId == EntityID)
		{
			StateType = EEnemyUnitStateType.Dying;
			if (EventOnEnemyDying != null)
			{
				EventOnEnemyDying(this, arg2: false);
			}
		}
	}

	private void OnEntityDead(EntityHandle entityHandle)
	{
		if (entityHandle.IsValid() && entityHandle.entity.data.entityId == EntityID)
		{
			entityHandle.entity.OnDead();
			StateType = EEnemyUnitStateType.Dead;
			if (EventOnEnemyDead != null)
			{
				EventOnEnemyDead(this);
			}
		}
	}

	private void OnEntityTakenDmg(DamageRecord record)
	{
		if (WorldAdapter.GetPlayerIsUnbelievable())
		{
			return;
		}
		if (AzurWorld.EnemyGroupMgr.RequestGroupEnterBattle(FightSetInfo, record.attacker))
		{
			BelongGroup.ClearBattleContextInfoEnterBattle();
		}
		EntityHandle entity = EntityManager.GetEntity(EntityID);
		if (entity == null || entity.entity == null)
		{
			return;
		}
		if (record.attacker.GetEntity<AliveEntity>()?.GetPlayer() == EntityManager.MainPlayer)
		{
			BattleManager.battleNormalCenter.SetLastTakenDamageMonster(EntityID);
		}
		if (!Macro.useDebugCMD || !DebugCmdManager.IsDaddy(EntityID))
		{
			if (entity.entity is MonsterEntity)
			{
				CheckCatchState(entity, (int)record.RealDamage);
			}
			EventOnEnemyTakeDamage?.Invoke(this, record);
		}
	}

	private void OnWorldLevelChange(EWorldEvent eventId, VarList args)
	{
		RefreshEnemyEntity(needResetStarColor: false, isWorldDifficultyChange: true);
	}

	private void OnServerDayChange(EWorldEvent eventId, VarList args)
	{
		RefreshEnemyEntity();
	}

	private LoadPriority GetLoadPriority()
	{
		bool flag = GetMonsterType() == EMonsterType.BOSS;
		if (!flag && BelongGroup != null)
		{
			flag |= AzurWorld.EnemyGroupMgr.GetEnemyGroupType(BelongGroup.UUID, BelongGroup.GroupID, out var enemyGroupType) && enemyGroupType == 1;
			flag |= BelongGroup.Config.battleFsmType == 10;
		}
		if (flag)
		{
			return AssetLoadPriority.GetPriority("World_Significant_Monster");
		}
		EnemyGroupUnit belongGroup = BelongGroup;
		if (belongGroup != null && belongGroup.SpawnerId == 99015)
		{
			return AssetLoadPriority.GetPriority("World_Significant_Monster");
		}
		if (GetDefaultMoveType() == ControlProperty.EMoveType.Air)
		{
			return AssetLoadPriority.GetPriority("World_Flying_Monster");
		}
		return AssetLoadPriority.GetPriority("World_Common_Monster");
	}

	public void SetServerAgentUid(ulong agentUid)
	{
		if (ServerAgentUid != agentUid)
		{
			BelongGroup?.BindServerAgentUid(this, ServerAgentUid, agentUid);
			ServerAgentUid = agentUid;
		}
	}

	internal void SetServerPresenceState(ESvrObjPresenceState state)
	{
		m_ServerPresenceState = state;
	}

	internal bool TryApplyServerAppear(ulong agentUid)
	{
		if (agentUid == 0L || IsFromServerSync || IsLocalDirectCreate || ServerPresenceRequestState != EEnemyPresenceRequestState.Create)
		{
			return false;
		}
		SetServerAgentUid(agentUid);
		m_ServerPresenceState = ESvrObjPresenceState.Appear;
		if (m_AOIItemSID != 0)
		{
			AzurWorld.AOI.SetRecvSvrSync(m_AOIItemSID, ESvrObjPresenceState.Appear, refresh: true);
		}
		return true;
	}

	internal bool TryApplyServerSyncPresence(ulong agentUid, ESvrObjPresenceState state)
	{
		if (!IsFromServerSync || agentUid == 0L || state == ESvrObjPresenceState.None)
		{
			return false;
		}
		if (state == ESvrObjPresenceState.Appear)
		{
			SetServerAgentUid(agentUid);
		}
		else
		{
			if (ServerAgentUid != 0L && ServerAgentUid != agentUid)
			{
				return false;
			}
			SetServerAgentUid(0uL);
		}
		m_ServerPresenceState = state;
		if (m_AOIItemSID != 0)
		{
			AzurWorld.AOI.SetRecvSvrSync(m_AOIItemSID, state, refresh: true);
		}
		return true;
	}

	internal bool TryClearServerPresence(ulong agentUid)
	{
		if (agentUid == 0L || ServerAgentUid != agentUid)
		{
			return false;
		}
		SetServerAgentUid(0uL);
		m_ServerPresenceState = ESvrObjPresenceState.None;
		return true;
	}

	internal void SetServerPresenceRequestState(EEnemyPresenceRequestState state)
	{
		if (!IsFromServerSync && !IsLocalDirectCreate)
		{
			if (state == EEnemyPresenceRequestState.Create && ServerPresenceRequestState != EEnemyPresenceRequestState.Create)
			{
				SetServerAgentUid(0uL);
				m_ServerPresenceState = ESvrObjPresenceState.None;
			}
			ServerPresenceRequestState = state;
		}
	}

	private void RequestServerDeleteForAppearanceRebuild()
	{
		if (!IsFromServerSync && !IsLocalDirectCreate && ServerPresenceRequestState == EEnemyPresenceRequestState.Create)
		{
			SetServerPresenceRequestState(EEnemyPresenceRequestState.Delete);
			WorldAOIMgr.EnqueueDeleteWorldObj(UUID);
		}
	}

	internal ESvrObjPresenceState GetServerPresenceStateForSync()
	{
		if (IsFromServerSync)
		{
			return m_ServerPresenceState;
		}
		if (IsLocalDirectCreate)
		{
			return ESvrObjPresenceState.None;
		}
		switch (ServerPresenceRequestState)
		{
		case EEnemyPresenceRequestState.Create:
			if (ServerAgentUid != 0L && m_ServerPresenceState == ESvrObjPresenceState.Appear)
			{
				return ESvrObjPresenceState.Appear;
			}
			if (m_ServerPresenceState == ESvrObjPresenceState.Disappear)
			{
				return ESvrObjPresenceState.Disappear;
			}
			break;
		case EEnemyPresenceRequestState.Delete:
			return ESvrObjPresenceState.Disappear;
		}
		return ESvrObjPresenceState.None;
	}

	public void RegisterArea()
	{
		AzurWorld.areaManager.RegisterAreaUint(this);
	}

	public void UnRegisterArea()
	{
		AzurWorld.areaManager.UnregisterAreaUint(this);
	}

	public bool CheckPassGamePlayTagCheck(string tag)
	{
		if (gameplayTagContainer == null)
		{
			return false;
		}
		return gameplayTagContainer.HasTag(tag);
	}

	public Vector3 GetPosition()
	{
		Vector3 result = BornPosition;
		if (Entity != null && Entity.IsValid())
		{
			result = Entity.entity.data.GetPosition();
		}
		return result;
	}

	public void SetBornPosition(Vector3 position)
	{
		BornPosition = position;
	}

	public string GetDebugMonoShowName()
	{
		if (Entity != null && Entity.IsValid())
		{
			MonsterEntity entity = Entity.GetEntity<MonsterEntity>();
			if (entity != null && entity.model != null && entity.model.gameObject != null)
			{
				return entity.model.gameObject.name;
			}
		}
		return $"enemyUnit-{ObjID}-{ObjIndex}";
	}

	public int GetLogShowId()
	{
		return EntityID;
	}

	public bool CanCheckAreaPre()
	{
		if (Entity != null && Entity.IsValid())
		{
			return Entity.entity.data.active;
		}
		return false;
	}

	private void CreateEntityWithOutAoi(Vector3 position, Quaternion rotation, Lens.Gameplay.Modules.BigWorld.EEntityScene defaultScene = Lens.Gameplay.Modules.BigWorld.EEntityScene.World, bool withEffect = false, int specialColor = 0, int specialType = 0, int colorfulId = 0)
	{
		if (EntityID != 0)
		{
			return;
		}
		StateType = EEnemyUnitStateType.Loading;
		BornPosition = position;
		BornRotation = rotation;
		SpecialColorParam = specialColor;
		SpecialTypeParam = specialType;
		ColorfulId = colorfulId;
		m_IsCreateWithEffect = withEffect;
		m_DefaultScene = defaultScene;
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.NestCoop)
		{
			EntityManager.CreateKiBoBossData kiboBossCreateData = GetKiboBossCreateData();
			EntityID = AOIHelper.CreateKiboBossEntity(kiboBossCreateData, OnMonsterEntityCreateEnd);
			return;
		}
		EntityManager.CreateMonsterData dynamicMonsterCreateData = GetDynamicMonsterCreateData(out var suc);
		if (suc)
		{
			EntityID = AOIHelper.CreateMonsterEntity(dynamicMonsterCreateData, OnMonsterEntityCreateEnd, GetLoadPriority());
		}
	}

	private void OnMonsterEntityCreateEnd(EntityHandle monsterHandle)
	{
		if (!monsterHandle.IsValid())
		{
			MJLog.LogError("动态怪物组创建失败 返回的entity非法\u3000entity  uuid : {0}  EntityID: {1}", UUID, EntityID, ELogModule.EnemyGroup);
			return;
		}
		AzurWorld.Instance.SetEntityAttachToNode(monsterHandle, "[Node-Enemy]");
		OnAfterAOICreateEntity(0, monsterHandle.entity.data.entityId);
	}

	public EntityManager.CreateMonsterData GetDynamicMonsterCreateData(out bool suc)
	{
		suc = false;
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(BelongGroup.GroupID);
		int enemyPackId = EnemyPackId;
		int playableCreateWorldmapId = EntityLevelUtility.GetPlayableCreateWorldmapId(BelongGroup);
		int enemyLevel = EntityLevelUtility.GetEnemyLevel(enemyPackId, ObjID, ObjIndex, BelongGroup.belongTaskId, playableCreateWorldmapId);
		if (enemyLevel <= 0)
		{
			MJLog.LogError(StringTool.Format("动态怪物组 [{0}]的槽位{1}的等级为0  enemyGroupInfo: {2}", data.id, ObjIndex, BelongGroup), ELogModule.EnemyGroup);
			return default;
		}
		TDEnemyPack data2 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyPackId);
		EEnemySpecialCreateType specialCreateType = (EEnemySpecialCreateType)data2.specialCreateType;
		if (specialCreateType != EEnemySpecialCreateType.None)
		{
			MJLog.LogError("尝试创建的enemyUnit对应的entity不是monster,enemyPackId:{0},创建类型为{1},将返回空CreateMonsterData", enemyPackId, specialCreateType.ToString(), ELogModule.EnemyGroup);
			return default;
		}
		int enemyId = data2.enemyId;
		int safeWorldAIId = data.GetSafeWorldAIId(ObjIndex);
		int safeWorldFsmId = data.GetSafeWorldFsmId(ObjIndex);
		EntityManager.CreateMonsterData result = new EntityManager.CreateMonsterData
		{
			position = BornPosition,
			rotation = BornRotation,
			networkState = ((!BelongGroup.IsObjectControled) ? EPlayerNetworkState.RemoteControlled : EPlayerNetworkState.LocalControlled),
			configID = enemyId,
			lv = enemyLevel,
			defaultScene = m_DefaultScene
		};
		if (BelongGroup != null)
		{
			result.campType = BelongGroup.CampType;
		}
		else
		{
			result.campType = ECampType.Monster;
		}
		result.fightType = ObjType;
		result.isWorldMonster = true;
		result.belongUnit = this;
		result.aiId = safeWorldAIId;
		result.worldFsmId = safeWorldFsmId;
		result.guid = ObjID;
		result.createWithEffect = m_IsCreateWithEffect;
		result.specialTypeParam = SpecialTypeParam;
		result.specialColorParam = SpecialColorParam;
		result.colorfulId = ColorfulId;
		result.uncatchableType = data2.uncatchableType;
		result.enemyPackId = enemyPackId;
		result.attScale = BelongGroup.attScaleList;
		result.spawnerId = BelongGroup.SpawnerId;
		result.isPreloadCreate = AzurWorld.service.map.IsPreloadObject(ObjID);
		result.corpseTime = BelongGroup.CorpseTime;
		if (BelongGroup.randPropertySkills != null)
		{
			result.randPropSkills = new List<int>();
			result.randPropSkills.AddRange(BelongGroup.randPropertySkills);
		}
		suc = true;
		return result;
	}

	public void RemoveEntity()
	{
		if (isDynamic && EntityID != 0)
		{
			if (monsterEntity.IsValid())
			{
				AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(monsterEntity);
			}
			AOIHelper.RemoveEntityWithEntityId(EntityID);
			ResetEntityId();
		}
	}
}
