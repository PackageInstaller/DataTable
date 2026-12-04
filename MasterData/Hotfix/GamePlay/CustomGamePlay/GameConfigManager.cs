#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using Newtonsoft.Json;
using UnityEngine;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public static class GameConfigManager
{
	private static Dictionary<uint, BaseGameModeConfigData> mAllModeConfigDic = new Dictionary<uint, BaseGameModeConfigData>();

	private static Dictionary<uint, Dictionary<uint, SingleGameConfigData>> mAllSingleGameConfigDic = new Dictionary<uint, Dictionary<uint, SingleGameConfigData>>();

	private static Dictionary<string, SpawnPointConfigs> mAllSpawPointRecordDic = new Dictionary<string, SpawnPointConfigs>();

	private static Dictionary<string, OriginalSceneConfigRecord_Interact> mAllInteractRecordDic = new Dictionary<string, OriginalSceneConfigRecord_Interact>();

	private static Dictionary<string, OriginalSceneConfigRecord_DriftPlatform> mAllDriftPlatformRecordDic = new Dictionary<string, OriginalSceneConfigRecord_DriftPlatform>();

	private static Dictionary<string, OriginalSceneConfigRecord_AiSpawnPoint> mAllAiSpawnPointRecordDic = new Dictionary<string, OriginalSceneConfigRecord_AiSpawnPoint>();

	private static Dictionary<string, OriginalSceneConfigRecord_NavMeshLink> mAllNavMeshLinkRecordDic = new Dictionary<string, OriginalSceneConfigRecord_NavMeshLink>();

	private static Dictionary<string, OriginalSceneConfigRecord_AirBox> mAllAirBoxRecordDic = new Dictionary<string, OriginalSceneConfigRecord_AirBox>();

	private static Dictionary<string, OriginalSceneConfigRecord_CompositeOrgan> mAllCompositeOrganRecordDic = new Dictionary<string, OriginalSceneConfigRecord_CompositeOrgan>();

	private static Dictionary<string, OriginalSceneConfigRecord_Turret> mAllTurretRecordDic = new Dictionary<string, OriginalSceneConfigRecord_Turret>();

	private static Dictionary<string, OriginalSceneConfigRecord_Sound> mAllSoundRecordDic = new Dictionary<string, OriginalSceneConfigRecord_Sound>();

	private static Dictionary<EModuleCfgType, OriginalSceneConfigBase> mDefaultOriginalConfigDic = new Dictionary<EModuleCfgType, OriginalSceneConfigBase>();

	private static Dictionary<int, BuffModel> mAllBuffModelDic = new Dictionary<int, BuffModel>();

	public static FDamageConfig DamageConfig = new FDamageConfig();

	private static Dictionary<int, BulletAttribute> mAllBuffModelAttributesDic = new Dictionary<int, BulletAttribute>();

	private static List<Action<GenerateTemplateLibrary>> initers = null;

	private static GenerateTemplateLibrary _GenerateTemplateLibrary;

	public static void AddIniter(Action<GenerateTemplateLibrary> initer)
	{
		if (initers == null)
		{
			initers = new List<Action<GenerateTemplateLibrary>>();
		}
		initers.Add(initer);
	}

	public static bool InitWorldConfigs(World _world)
	{
		Log.Publish("[LevelProcess][DataProcess]GameConfigManager ========================> InitWorldConfigs Start <=========================");
		if (_world == null)
		{
			Log.Error("[LevelProcess][DataProcess]GameConfigManager InitWorldConfigs Error!!! World Is Null!!!");
			return false;
		}
		IPbConfigService service = _world.GetService<IPbConfigService>(EServiceType.PbConfig);
		if (service == null)
		{
			Log.Error("[LevelProcess][DataProcess]GameConfigManager InitWorldConfigs Error!!! ConfigService Is Null!!!");
			return false;
		}
		Tables tables = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		GameLevelStaticDataCacheComponent singletonComponent = _world.GetSingletonComponent<GameLevelStaticDataCacheComponent>();
		singletonComponent.OnReset();
		singletonComponent.SetTables(tables);
		BaseGameModeConfigData baseGameModeConfigData = LoadModeConfig(_world, tables);
		if (baseGameModeConfigData == null)
		{
			return false;
		}
		singletonComponent.SetModeConfig(baseGameModeConfigData);
		SingleGameConfigData singleGameConfigData = LoadSingleGameConfig(_world, tables);
		if (singleGameConfigData == null)
		{
			return false;
		}
		singletonComponent.SetSingleGameConfig(singleGameConfigData);
		singleGameConfigData.PrintConfigPaths(_world);
		GameModeConst gameModeConst = LoadGameModeConst(_world, tables);
		if (gameModeConst == null)
		{
			return false;
		}
		singletonComponent.SetGameModeConst(gameModeConst);
		InitMoveConfigs(_world);
		if (!InitBdConfigs(_world, singletonComponent))
		{
			return false;
		}
		if (!InitOriginalConfigs(_world, singleGameConfigData, singletonComponent))
		{
			return false;
		}
		singletonComponent.SetSceneBounds(new float3(-1000f, -100f, -1000f), new float3(1000f, 100f, 1000f));
		WarmUp(_world);
		Log.Publish("[LevelProcess][DataProcess]GameConfigManager SetSceneBounds ========================> InitWorldConfigs End <=========================");
		return true;
	}

	private static void WarmUp(World world)
	{
		_GenerateTemplateLibrary = new GenerateTemplateLibrary();
		if (initers != null)
		{
			for (int i = 0; i < initers.Count; i++)
			{
				initers[i](_GenerateTemplateLibrary);
			}
		}
		WarmUpPbconfig(world);
	}

	private static void WarmUpPbconfig(World world)
	{
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBullet;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBulletBehaviorGroup;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBulletBehavior;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkill;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillActionConfig;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillPassiveTag;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBGamePlayTagConfig;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGrouping;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBuff;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterInstance;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterType;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterGroupData;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBodyPartConfig;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterSoundEffectConfig;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPlayerSoundEffectConfig;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBodyPartData;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbHitEffectConfig;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterEffect;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoe;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoeBehaviorConfig;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoeBehaviorGroupConfig;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillDamageCfg;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInstantFireBullet;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMoveConfigs;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbTipsConfig;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbItemsBase;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPhysicsMaterialEffectConfig;
		_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAvatarDecoration;
		if (world.IsRunningClient())
		{
			foreach (Type item in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
				where System.Attribute.IsDefined(p, typeof(PreallocateVFXParamAttribute))
				select p)
			{
				PreallocateVFXParamAttribute preallocateVFXParamAttribute = (PreallocateVFXParamAttribute)System.Attribute.GetCustomAttribute(item, typeof(PreallocateVFXParamAttribute));
				for (int num = 0; num < preallocateVFXParamAttribute.InitialCount; num++)
				{
					VFXBaseSpawnParam obj = (VFXBaseSpawnParam)Activator.CreateInstance(item);
					obj.CompletedAction += AllocationVFXBaseSpawnParam;
					CommonObjectPool.Instance().ClearSpecifiedPool(item);
					CommonObjectPool.Instance().RecycleToPool(ref obj);
				}
			}
			foreach (Type item2 in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
				where System.Attribute.IsDefined(p, typeof(PreallocateBaseReliableMsgAttribute))
				select p)
			{
				PreallocateBaseReliableMsgAttribute preallocateBaseReliableMsgAttribute = (PreallocateBaseReliableMsgAttribute)System.Attribute.GetCustomAttribute(item2, typeof(PreallocateBaseReliableMsgAttribute));
				for (int num2 = 0; num2 < preallocateBaseReliableMsgAttribute.InitialCount; num2++)
				{
					BattleKeyInfoBase obj2 = (BattleKeyInfoBase)Activator.CreateInstance(item2);
					CommonObjectPool.Instance().ClearSpecifiedPool(item2);
					CommonObjectPool.Instance().RecycleToPool(ref obj2);
				}
			}
			foreach (Type item3 in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
				where System.Attribute.IsDefined(p, typeof(BulletBehaviorTypeAttribute))
				select p)
			{
				BulletBehaviorTypeAttribute bulletBehaviorTypeAttribute = (BulletBehaviorTypeAttribute)System.Attribute.GetCustomAttribute(item3, typeof(BulletBehaviorTypeAttribute));
				for (int num3 = 0; num3 < bulletBehaviorTypeAttribute.InitialCount; num3++)
				{
					BulletBehaviorBase obj3 = (BulletBehaviorBase)Activator.CreateInstance(item3);
					CommonObjectPool.Instance().ClearSpecifiedPool(item3);
					CommonObjectPool.Instance().RecycleToPool(ref obj3);
				}
			}
			foreach (Type item4 in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
				where System.Attribute.IsDefined(p, typeof(BulletBenchMarkBehaviorTypeAttribute))
				select p)
			{
				BulletBenchMarkBehaviorTypeAttribute bulletBenchMarkBehaviorTypeAttribute = (BulletBenchMarkBehaviorTypeAttribute)System.Attribute.GetCustomAttribute(item4, typeof(BulletBenchMarkBehaviorTypeAttribute));
				for (int num4 = 0; num4 < bulletBenchMarkBehaviorTypeAttribute.InitialCount; num4++)
				{
					BulletBenchMarkBehaviorBase obj4 = (BulletBenchMarkBehaviorBase)Activator.CreateInstance(item4);
					CommonObjectPool.Instance().ClearSpecifiedPool(item4);
					CommonObjectPool.Instance().RecycleToPool(ref obj4);
				}
			}
			foreach (Type item5 in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
				where System.Attribute.IsDefined(p, typeof(AoeBehaviorTypeAttribute))
				select p)
			{
				AoeBehaviorTypeAttribute aoeBehaviorTypeAttribute = (AoeBehaviorTypeAttribute)System.Attribute.GetCustomAttribute(item5, typeof(AoeBehaviorTypeAttribute));
				for (int num5 = 0; num5 < aoeBehaviorTypeAttribute.InitialCount; num5++)
				{
					AoeBehaviorBase obj5 = (AoeBehaviorBase)Activator.CreateInstance(item5);
					CommonObjectPool.Instance().ClearSpecifiedPool(item5);
					CommonObjectPool.Instance().RecycleToPool(ref obj5);
				}
			}
		}
		CommonObjectPool.Instance().Preload<InstantFireBullet>(50);
		CommonObjectPool.Instance().Preload<CommandHandle>(50);
		CommonObjectPool.Instance().Preload<AbilityBase>(50);
		CommonObjectPool.Instance().Preload<TakeDamageNotify>(50);
		CommonObjectPool.Instance().Preload<BattleHealNotifyKeyMsg>(50);
		CommonObjectPool.Instance().Preload<BattleBulletCreateNetNotifyKeyMsg>(50);
		int num6 = 20;
		CollectionPool<List<CommandHandle>, CommandHandle>.Preload(33 * num6);
		CollectionPool<List<List<CommandHandle>>, List<CommandHandle>>.Preload(20);
		CollectionPool<List<AbilitySlot>, AbilitySlot>.Preload(30);
		CollectionPool<List<FBulletBehaviorModifyInfo>, FBulletBehaviorModifyInfo>.Preload(30);
		CollectionPool<List<FInstantFireBehaviorModifyInfo>, FInstantFireBehaviorModifyInfo>.Preload(30);
		CollectionPool<Dictionary<EPropertyEnum, float>, KeyValuePair<EPropertyEnum, float>>.Preload(30);
		CollectionPool<List<BulletBenchMarkBehaviorBase>, BulletBenchMarkBehaviorBase>.Preload(10);
		CollectionPool<Dictionary<EPropertyEnum, List<OnPropertyChange>>, KeyValuePair<EPropertyEnum, List<OnPropertyChange>>>.Preload(30);
		CommonObjectPool.Instance().Preload<AppendBuffData>(30);
		CommonObjectPool.Instance().Preload<StatusEffectHandler>(30);
		CommonObjectPool.Instance().Preload<PassiveSkillCompData>(30);
		CommonObjectPool.Instance().Preload<AbilityCompData>(30);
		CommonObjectPool.Instance().Preload<TakeDamageNotify>(30);
		CommonObjectPool.Instance().Preload<BulletModelBehavior>(30);
		CommonObjectPool.Instance().Preload<AbilitySlot>(160);
		MonsterWarmUp();
	}

	private static void MonsterWarmUp()
	{
		CollectionPool<List<OnPropertyChange>, OnPropertyChange>.Preload(108);
		CommonObjectPool.Instance().Preload<PassiveSkillBase>(220);
		CommonObjectPool.Instance().Preload<GamePlayTagContainerCfg>(220);
		CommonObjectPool.Instance().Preload<AbilityCfg>(36);
		CommonObjectPool.Instance().Preload<AbilityPhase>(36);
		CommonObjectPool.Instance().Preload<PropertyChangeBuff>(90);
		CommonObjectPool.Instance().Preload<AoePropertyChangeBuff>(50);
		CommonObjectPool.Instance().Preload<DamageChangeBuff>(50);
		CommonObjectPool.Instance().Preload<BulletPropertyChangeBuff>(50);
	}

	private static void AllocationVFXBaseSpawnParam(IVFX vfx)
	{
	}

	private static void OnTriggerListenerCallback(CommandID commandId, uint actorSelf, uint actorSend, PassiveCommandArgs? args)
	{
	}

	public static void Clear()
	{
		Log.Publish("[LevelProcess][DataProcess]GameConfigManager ========================> Clear");
		mAllModeConfigDic.Clear();
		mAllSingleGameConfigDic.Clear();
		mAllSpawPointRecordDic.Clear();
		mAllInteractRecordDic.Clear();
		mAllDriftPlatformRecordDic.Clear();
		mAllAiSpawnPointRecordDic.Clear();
		mAllNavMeshLinkRecordDic.Clear();
		mAllAirBoxRecordDic.Clear();
		mAllCompositeOrganRecordDic.Clear();
		mAllTurretRecordDic.Clear();
		mAllSoundRecordDic.Clear();
		mDefaultOriginalConfigDic.Clear();
		mAllBuffModelDic.Clear();
		mAllBuffModelAttributesDic.Clear();
	}

	public static void ShutDown()
	{
		if (_GenerateTemplateLibrary != null)
		{
			_GenerateTemplateLibrary.CleanUp();
			_GenerateTemplateLibrary = null;
		}
		if (initers != null)
		{
			initers.Clear();
			initers = null;
		}
	}

	public static object TryDelayWrapLoader(Type type)
	{
		object compotent = null;
		GenerateTemplateLibrary generateTemplateLibrary = _GenerateTemplateLibrary;
		if (generateTemplateLibrary == null || !generateTemplateLibrary.TryDelayWrapLoader(type, out compotent))
		{
			compotent = Activator.CreateInstance(type);
		}
		return compotent;
	}

	private static BaseGameModeConfigData LoadModeConfig(World _world, Tables _tables)
	{
		uint modeId = (uint)LevelUtils.GetModeId(_world);
		if (!mAllModeConfigDic.TryGetValue(modeId, out BaseGameModeConfigData value))
		{
			value = CreateModeConfig(_world, _tables, modeId);
			if (value == null)
			{
				return null;
			}
			mAllModeConfigDic.Add(modeId, value);
			Log.Publish($"[LevelProcess][DataProcess]GameConfigManager LoadModeConfig Success, Create New ModeConfig Data!!! ModeId :  {modeId}");
		}
		else
		{
			Log.Publish($"[LevelProcess][DataProcess]GameConfigManager LoadModeConfig Success, Get ModeConfig From Cached Data!!! ModeId :  {modeId}");
		}
		HandleModeConfigs(_world, (EGameMode)modeId);
		_world.GetSingletonComponent<GameStateComponent>().WinCondType = (byte)value.WinType;
		_world.GetSingletonEntity().ModifyComponent<GameStateComponent, Singleton>(1);
		return value;
	}

	private static BaseGameModeConfigData CreateModeConfig(World _world, Tables _tables, uint _modeId)
	{
		if (_modeId <= 1000 || _modeId >= 9999)
		{
			Log.Warning($"[LevelProcess][DataProcess]GameConfigManager CreateModeConfig {_modeId} Error!!! ModeId Out Of Range!!! ModeId :  {_modeId}");
			return CreateModeConfig_Default(_world, _tables, _modeId);
		}
		ModeSceneConfig modeSceneConfig = _tables.TbModeSceneConfig.Get((int)_modeId);
		if (modeSceneConfig == null)
		{
			Log.Warning($"[LevelProcess][DataProcess]GameConfigManager CreateModeConfig {_modeId} Error!!! Config Is Null!!! ");
			return CreateModeConfig_Default(_world, _tables, _modeId);
		}
		BaseGameModeConfigData baseGameModeConfigData = new BaseGameModeConfigData();
		baseGameModeConfigData.InitConfig(modeSceneConfig);
		return baseGameModeConfigData;
	}

	private static BaseGameModeConfigData CreateModeConfig_Default(World world, Tables _tables, uint _modeId)
	{
		if (world.IsRunningDedicatedServer())
		{
			throw new ArgumentException($"请检查场景配置:CreateModeConfig {_modeId},即将退出DS");
		}
		Log.Error($"[LevelProcess][DataProcess]GameConfigManager CreateModeConfig {_modeId} Error!!! Use Default 1000 ");
		_modeId = 8888u;
		ModeSceneConfig config = _tables.TbModeSceneConfig.Get((int)_modeId);
		BaseGameModeConfigData baseGameModeConfigData = new BaseGameModeConfigData();
		baseGameModeConfigData.InitConfig(config);
		return baseGameModeConfigData;
	}

	private static SingleGameConfigData LoadSingleGameConfig(World _world, Tables _tables)
	{
		uint sceneAndModeId = LevelUtils.GetSceneAndModeId(_world);
		uint extendId = LevelUtils.GetExtendId(_world);
		if (!mAllSingleGameConfigDic.TryGetValue(sceneAndModeId, out Dictionary<uint, SingleGameConfigData> value))
		{
			value = new Dictionary<uint, SingleGameConfigData>();
			mAllSingleGameConfigDic.Add(sceneAndModeId, value);
			SingleGameConfigData singleGameConfigData = CreateSingleGameConfig(_world, _tables, sceneAndModeId, extendId);
			if (singleGameConfigData == null)
			{
				return null;
			}
			value.Add(extendId, singleGameConfigData);
			Log.Publish($"[LevelProcess][DataProcess]GameConfigManager LoadSingleGameConfig Success, Create New SingleGameConfig Data!!! SMId :  {sceneAndModeId} ExtendId : {extendId}");
			return singleGameConfigData;
		}
		if (!value.TryGetValue(extendId, out var value2))
		{
			value2 = CreateSingleGameConfig(_world, _tables, sceneAndModeId, extendId);
			if (value2 == null)
			{
				return null;
			}
			value.Add(extendId, value2);
			Log.Publish($"[LevelProcess][DataProcess]GameConfigManager LoadSingleGameConfig Success, Create New SingleGameConfig Data!!! SMId :  {sceneAndModeId} ExtendId : {extendId}");
			return value2;
		}
		Log.Publish($"[LevelProcess][DataProcess]GameConfigManager LoadSingleGameConfig Success, Get SingleGameConfig From Cached Data!!! SMId :  {sceneAndModeId} ExtendId : {extendId}");
		return value2;
	}

	private static SingleGameConfigData CreateSingleGameConfig(World _world, Tables _tables, uint _smId, uint _extendId)
	{
		SceneGameModeConfig sceneGameModeConfig = _tables.TbGameModesConfig.Get((int)_smId);
		if (sceneGameModeConfig == null)
		{
			Log.Error($"[LevelProcess][DataProcess]GameConfigManager CreateSingleGameConfig Error!!! Not Find Base Config Xls Of SMID!!! SMID : 请检查关卡配置: {_smId}");
			return null;
		}
		SingleGameConfigData singleGameConfigData = new SingleGameConfigData();
		singleGameConfigData.InitBase(_world, sceneGameModeConfig);
		if (LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_Tower))
		{
			PVEModeConfig pVEModeConfig = _tables.TbPVEModeConfig.Get((int)_smId, (int)_extendId);
			if (pVEModeConfig == null)
			{
				Log.Publish($"[LevelProcess][DataProcess]GameConfigManager CreateSingleGameConfig, Get 【Tower】 Extend Xls Fail!!! SMID :  {_smId} ExtendId : {_extendId}");
			}
			else
			{
				Log.Publish($"[LevelProcess][DataProcess]GameConfigManager CreateSingleGameConfig, Get 【Tower】 Extend Xls Success!!! SMID :  {_smId} ExtendId : {_extendId}");
				singleGameConfigData.InitExtend_Pve(_world, pVEModeConfig);
			}
			int towerLayer = LevelUtils.GetTowerLayer(_world);
			PVETowerStageConfig pVETowerStageConfig = _tables.TbPVETowerStageConfig.Get(towerLayer);
			if (pVETowerStageConfig == null)
			{
				Log.Error($"[LevelProcess][DataProcess]GameConfigManager CreateSingleGameConfig, Get 【Tower】 PVETowerStage Xls Fail!!! SMID :  {_smId} ExtendId : {_extendId} Stage : {towerLayer}");
			}
			else
			{
				Log.Publish($"[LevelProcess][DataProcess]GameConfigManager CreateSingleGameConfig, Get 【Tower】 PVETowerStage Xls Success!!! SMID :  {_smId} ExtendId : {_extendId} Stage : {towerLayer}");
				singleGameConfigData.InitExtend_PVETowerStage(pVETowerStageConfig);
			}
		}
		else if (LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_POI))
		{
			PVEModeConfig pVEModeConfig2 = _tables.TbPVEModeConfig.Get((int)_smId, (int)_extendId);
			if (pVEModeConfig2 != null)
			{
				Log.Publish($"[LevelProcess][DataProcess]GameConfigManager CreateSingleGameConfig, Get 【SceneGameModeConfig_PVE】 Extend Xls Success!!! SMID :  {_smId} ExtendId : {_extendId}");
				singleGameConfigData.InitExtend_Pve(_world, pVEModeConfig2);
			}
		}
		else if (LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			PVEModeConfig pVEModeConfig3 = _tables.TbPVEModeConfig.Get((int)_smId, (int)_extendId);
			if (pVEModeConfig3 != null)
			{
				Log.Publish($"[LevelProcess][DataProcess]GameConfigManager CreateSingleGameConfig, Get 【SceneGameModeConfig_PVE】 Extend Xls Success!!! SMID :  {_smId} ExtendId : {_extendId}");
				singleGameConfigData.InitExtend_Pve(_world, pVEModeConfig3);
			}
		}
		else
		{
			Log.Publish($"[LevelProcess][DataProcess]GameConfigManager CreateSingleGameConfig, Not PVE Mode, Dont Need Get Extend Xls Success!!! SMID :  {_smId} ExtendId : {_extendId}");
		}
		return singleGameConfigData;
	}

	private static GameModeConst LoadGameModeConst(World _world, Tables _tables)
	{
		int modeId = LevelUtils.GetModeId(_world);
		GameModeConst gameModeConst = _tables.TbGameModeConst.Get(modeId);
		if (gameModeConst != null)
		{
			Log.Publish($"[LevelProcess][DataProcess]GameConfigManager LoadGameModeConst {modeId} Success!!!");
			return gameModeConst;
		}
		Log.Publish($"[LevelProcess][DataProcess]GameConfigManager LoadGameModeConst {modeId} Fail, Try To Use Default Id : 0!!!");
		gameModeConst = _tables.TbGameModeConst.Get(0);
		if (gameModeConst == null)
		{
			Log.Error($"[LevelProcess][DataProcess]GameConfigManager LoadGameModeConst {modeId} Error!!! And Not Find Default Const 0 In GameModeConst!!!");
		}
		return gameModeConst;
	}

	private static bool InitBdConfigs(World _world, GameLevelStaticDataCacheComponent _gameConfigCom)
	{
		BDConfigs bDConfigs = LoadBdConfigs(_world);
		if (bDConfigs != null)
		{
			_gameConfigCom.SetBdConfigs(bDConfigs);
		}
		return true;
	}

	private static bool InitMoveConfigs(World world)
	{
		MovementConfigInfoComponent singletonComponent = world.GetSingletonComponent<MovementConfigInfoComponent>();
		singletonComponent.OnReset();
		TbMoveConfigs tbMoveConfigs = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMoveConfigs;
		IUnityAsioService service = world.GetService<IUnityAsioService>(EServiceType.AsioService);
		foreach (KeyValuePair<int, MoveConfigs> item in tbMoveConfigs.DataMap)
		{
			int key = item.Key;
			MoveConfigs value = item.Value;
			string assetPath = "";
			if (world.IsRunningClient())
			{
				assetPath = value.ClientConfigName;
			}
			else if (world.IsRunningDedicatedServer())
			{
				assetPath = value.ServerConfigPath;
			}
			MoveConfigCachedInfo oneObject = CommonObjectPool.Instance().GetOneObject<MoveConfigCachedInfo>();
			oneObject.ConfigInfoComponent = singletonComponent;
			oneObject.MoveConfigId = key;
			oneObject.FileName = value.ClientConfigName;
			service.LoadAssetAsync<MovementConfigBase>(assetPath, OnMoveConfigLoadComplete, oneObject);
		}
		return true;
	}

	private static void OnMoveConfigLoadComplete(MovementConfigBase moveConfig, object param)
	{
		MoveConfigCachedInfo obj = param as MoveConfigCachedInfo;
		if (obj != null)
		{
			obj.ConfigInfoComponent.IdToMovementConfigDict.TryAdd(obj.MoveConfigId, moveConfig);
			obj.ConfigInfoComponent.NameToMovementConfigDict.TryAdd(obj.FileName, moveConfig);
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
	}

	public static bool TryAddBuffModle(World world, Buff buffCfg, out BuffModel buffModel)
	{
		if (mAllBuffModelDic.TryGetValue(buffCfg.Id, out buffModel))
		{
			return true;
		}
		buffModel = new BuffModel
		{
			BuffId = buffCfg.Id,
			priority = buffCfg.Priority,
			MaxStack = buffCfg.MaxStack,
			bIsPermanent = buffCfg.BIsPermanent,
			TickTime = (float)buffCfg.TickTime * 0.001f,
			StackDuration = (float)buffCfg.StackDuration * 0.001f,
			BuffRemoveProxy = buffCfg.BuffRemoveProxy,
			BuffAddProxy = buffCfg.BuffAddProxy,
			LogicID = buffCfg.LogicID
		};
		buffModel.SetGamePlayTagContainer(world, buffCfg.GamePlayTags);
		buffModel.buffCfg = buffCfg;
		mAllBuffModelDic[buffCfg.Id] = buffModel;
		return true;
	}

	public static bool TryAddBuffModle(World world, int buffId, out BuffModel buffModel)
	{
		if (mAllBuffModelDic.TryGetValue(buffId, out buffModel))
		{
			return true;
		}
		if (world == null || world.WorldState != EWorldState.Running)
		{
			Log.Error($"[BuffModel] TryAddBuffModle failed. buffid: {buffId},buff初始化流程或者复用流程异常 Exception");
			return false;
		}
		if (world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBuff.DataMap.TryGetValue(buffId, out var value))
		{
			buffModel = new BuffModel
			{
				BuffId = value.Id,
				priority = value.Priority,
				MaxStack = value.MaxStack,
				bIsPermanent = value.BIsPermanent,
				TickTime = (float)value.TickTime / 1000f,
				StackDuration = (float)value.StackDuration / 1000f,
				BuffRemoveProxy = value.BuffRemoveProxy,
				BuffAddProxy = value.BuffAddProxy,
				LogicID = value.LogicID
			};
			buffModel.SetGamePlayTagContainer(world, value.GamePlayTags);
			buffModel.buffCfg = value;
			mAllBuffModelDic[value.Id] = buffModel;
			return true;
		}
		return false;
	}

	public static bool TryAddBulletAttribute(Bullet bulletInfo, out BulletAttribute bulletAttribute)
	{
		if (mAllBuffModelAttributesDic.TryGetValue(bulletInfo.Id, out bulletAttribute))
		{
			return true;
		}
		bulletAttribute = new BulletAttribute();
		BulletAttribute obj = bulletAttribute;
		List<int> bulletTags = bulletInfo.BulletTags;
		obj.BulletTags = ((bulletTags != null && bulletTags.Count > 0) ? bulletInfo.BulletTags : null);
		BulletAttribute obj2 = bulletAttribute;
		List<int> damageTag = bulletInfo.DamageTag;
		obj2.DamageTags = ((damageTag != null && damageTag.Count > 0) ? bulletInfo.DamageTag : null);
		List<int> distanceAttenuationCoe = bulletInfo.DistanceAttenuationCoe;
		if (distanceAttenuationCoe.Count % 3 != 0)
		{
			Log.Error("BulletDistanceCoeList can't divide by 3");
		}
		int capacity = distanceAttenuationCoe.Count / 3;
		bulletAttribute.DistanceAttenuationCoefficients.Capacity = capacity;
		for (int i = 0; i < distanceAttenuationCoe.Count; i += 3)
		{
			float x = distanceAttenuationCoe[i];
			float y = distanceAttenuationCoe[i + 1];
			float num = distanceAttenuationCoe[i + 2];
			FBulletDistanceAttenuationCoefficient item = new FBulletDistanceAttenuationCoefficient
			{
				DistanceInterval = new float2(x, y),
				AttenuationCoefficient = num * 0.001f
			};
			bulletAttribute.DistanceAttenuationCoefficients.Add(item);
		}
		mAllBuffModelAttributesDic[bulletInfo.Id] = bulletAttribute;
		return true;
	}

	private static bool InitOriginalConfigs(World _world, SingleGameConfigData _singleGameConfigData, GameLevelStaticDataCacheComponent _gameConfigCom)
	{
		SpawnPointConfigs spawnPointConfigs = LoadSpawnPointConfig(_world, _singleGameConfigData);
		if (spawnPointConfigs == null && _world.IsRunningDedicatedServer())
		{
			return false;
		}
		_gameConfigCom.SetOriginalSceneConfig(EModuleCfgType.Pawn, spawnPointConfigs);
		OriginalSceneConfigRecord_Interact originalSceneConfigRecord_Interact = LoadInteractConfig(_world, _singleGameConfigData);
		_gameConfigCom.SetOriginalSceneConfig(EModuleCfgType.Interact, (originalSceneConfigRecord_Interact == null) ? GetDefaultOriginalSceneConfig<OriginalSceneConfigRecord_Interact>(EModuleCfgType.Interact) : originalSceneConfigRecord_Interact);
		OriginalSceneConfigRecord_DriftPlatform originalSceneConfigRecord_DriftPlatform = LoadDriftPlatformConfig(_world, _singleGameConfigData);
		_gameConfigCom.SetOriginalSceneConfig(EModuleCfgType.DriftPlatform, (originalSceneConfigRecord_DriftPlatform == null) ? GetDefaultOriginalSceneConfig<OriginalSceneConfigRecord_DriftPlatform>(EModuleCfgType.DriftPlatform) : originalSceneConfigRecord_DriftPlatform);
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfigRecord_AiSpawnPoint = LoadAiSpawnPointConfig(_world, _singleGameConfigData);
		_gameConfigCom.SetOriginalSceneConfig(EModuleCfgType.AI, (originalSceneConfigRecord_AiSpawnPoint == null) ? GetDefaultOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(EModuleCfgType.AI) : originalSceneConfigRecord_AiSpawnPoint);
		OriginalSceneConfigRecord_NavMeshLink originalSceneConfigRecord_NavMeshLink = LoadNavMeshLinkConfig(_world, _singleGameConfigData);
		_gameConfigCom.SetOriginalSceneConfig(EModuleCfgType.NavMeshData, (originalSceneConfigRecord_NavMeshLink == null) ? GetDefaultOriginalSceneConfig<OriginalSceneConfigRecord_NavMeshLink>(EModuleCfgType.NavMeshData) : originalSceneConfigRecord_NavMeshLink);
		OriginalSceneConfigRecord_AirBox originalSceneConfigRecord_AirBox = LoadAirBoxConfig(_world, _singleGameConfigData);
		_gameConfigCom.SetOriginalSceneConfig(EModuleCfgType.AirBox, (originalSceneConfigRecord_AirBox == null) ? GetDefaultOriginalSceneConfig<OriginalSceneConfigRecord_AirBox>(EModuleCfgType.AirBox) : originalSceneConfigRecord_AirBox);
		OriginalSceneConfigRecord_CompositeOrgan originalSceneConfigRecord_CompositeOrgan = LoadCompositeOrganConfig(_world, _singleGameConfigData);
		_gameConfigCom.SetOriginalSceneConfig(EModuleCfgType.CompositeOrgan, (originalSceneConfigRecord_CompositeOrgan == null) ? GetDefaultOriginalSceneConfig<OriginalSceneConfigRecord_CompositeOrgan>(EModuleCfgType.CompositeOrgan) : originalSceneConfigRecord_CompositeOrgan);
		OriginalSceneConfigRecord_Turret originalSceneConfigRecord_Turret = LoadTurretConfig(_world, _singleGameConfigData);
		_gameConfigCom.SetOriginalSceneConfig(EModuleCfgType.Turret, (originalSceneConfigRecord_Turret == null) ? GetDefaultOriginalSceneConfig<OriginalSceneConfigRecord_Turret>(EModuleCfgType.Turret) : originalSceneConfigRecord_Turret);
		OriginalSceneConfigRecord_Sound originalSceneConfigRecord_Sound = LoadSoundConfig(_world, _singleGameConfigData);
		_gameConfigCom.SetOriginalSceneConfig(EModuleCfgType.Sound, (originalSceneConfigRecord_Sound == null) ? GetDefaultOriginalSceneConfig<OriginalSceneConfigRecord_Sound>(EModuleCfgType.Sound) : originalSceneConfigRecord_Sound);
		return true;
	}

	private static SpawnPointConfigs LoadSpawnPointConfig(World _world, SingleGameConfigData _singleGameConfig)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			string export_PlayerCfgServer = _singleGameConfig.Export_PlayerCfgServer;
			if (!mAllSpawPointRecordDic.TryGetValue(export_PlayerCfgServer, out SpawnPointConfigs value))
			{
				value = CreateSpawnPointConfig(_world, export_PlayerCfgServer);
				if (value == null)
				{
					return null;
				}
				mAllSpawPointRecordDic.Add(export_PlayerCfgServer, value);
			}
			return value;
		}
		return null;
	}

	private static SpawnPointConfigs CreateSpawnPointConfig(World _world, string _path)
	{
		if (_world.IsRunningDedicatedServer())
		{
			SpawnPointConfigs spawnPointConfigs = new SpawnPointConfigs(_world);
			if (!(LoadConfigs<ScenePlayerConfig>(_world, _path) is ScenePlayerConfig allPlayerConfig))
			{
				Log.Error("[LevelProcess][DataProcess]GameConfigManager CreateSpawnPointConfig Error!!! _path :  " + _path);
				return null;
			}
			spawnPointConfigs.AddSubModuleConfigInfo(allPlayerConfig);
			return spawnPointConfigs;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_Interact LoadInteractConfig(World _world, SingleGameConfigData _singleGameConfig)
	{
		string text = ((_world.IsRunningDedicatedServer() || _world.IsStandalone) ? _singleGameConfig.Export_TriggerCfgServer : _singleGameConfig.Export_TriggerCfgClient);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!mAllInteractRecordDic.TryGetValue(text, out OriginalSceneConfigRecord_Interact value))
		{
			value = CreateInteractConfig(_world, text);
			if (value == null)
			{
				return null;
			}
			mAllInteractRecordDic.Add(text, value);
		}
		return value;
	}

	private static OriginalSceneConfigRecord_Interact CreateInteractConfig(World _world, string _path)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			OriginalSceneConfigRecord_Interact originalSceneConfigRecord_Interact = new OriginalSceneConfigRecord_Interact();
			if (!(LoadConfigs<InteractsConfig>(_world, _path) is InteractsConfig configCollector))
			{
				Log.Error("[LevelProcess][DataProcess]GameConfigManager CreateInteractConfig Error!!! _path :  " + _path);
				return null;
			}
			originalSceneConfigRecord_Interact.Init(configCollector);
			return originalSceneConfigRecord_Interact;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_DriftPlatform LoadDriftPlatformConfig(World _world, SingleGameConfigData _singleGameConfig)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			string export_DriftPlatformCfgServer = _singleGameConfig.Export_DriftPlatformCfgServer;
			if (string.IsNullOrEmpty(export_DriftPlatformCfgServer))
			{
				return null;
			}
			if (!mAllDriftPlatformRecordDic.TryGetValue(export_DriftPlatformCfgServer, out OriginalSceneConfigRecord_DriftPlatform value))
			{
				value = CreateDriftPlatformConfig(_world, export_DriftPlatformCfgServer);
				if (value == null)
				{
					return null;
				}
				mAllDriftPlatformRecordDic.Add(export_DriftPlatformCfgServer, value);
			}
			return value;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_DriftPlatform CreateDriftPlatformConfig(World _world, string _path)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			OriginalSceneConfigRecord_DriftPlatform originalSceneConfigRecord_DriftPlatform = new OriginalSceneConfigRecord_DriftPlatform();
			if (!(LoadConfigs<DriftPlatformConfigCollector>(_world, _path) is DriftPlatformConfigCollector cfgCollector))
			{
				Log.Error("[LevelProcess][DataProcess]GameConfigManager CreateDriftPlatformConfig Error!!! _path :  " + _path);
				return null;
			}
			originalSceneConfigRecord_DriftPlatform.Init(cfgCollector);
			return originalSceneConfigRecord_DriftPlatform;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_AiSpawnPoint LoadAiSpawnPointConfig(World _world, SingleGameConfigData _singleGameConfig)
	{
		string text = ((_world.IsRunningDedicatedServer() || _world.IsStandalone) ? _singleGameConfig.Export_AiCfgServer : _singleGameConfig.Export_AiCfgClient);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!mAllAiSpawnPointRecordDic.TryGetValue(text, out OriginalSceneConfigRecord_AiSpawnPoint value))
		{
			value = CreateAiSpawnPointConfig(_world, text);
			if (value == null)
			{
				return null;
			}
			mAllAiSpawnPointRecordDic.Add(text, value);
		}
		return value;
	}

	private static OriginalSceneConfigRecord_AiSpawnPoint CreateAiSpawnPointConfig(World _world, string _path)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfigRecord_AiSpawnPoint = new OriginalSceneConfigRecord_AiSpawnPoint();
			if (!(LoadConfigs<AISpawnConfig>(_world, _path) is AISpawnConfig allAISpawnConfig))
			{
				Log.Error("[LevelProcess][DataProcess]GameConfigManager CreateAiSpawnPointConfig Error!!! _path :  " + _path);
				return null;
			}
			originalSceneConfigRecord_AiSpawnPoint.Init(allAISpawnConfig);
			return originalSceneConfigRecord_AiSpawnPoint;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_NavMeshLink LoadNavMeshLinkConfig(World _world, SingleGameConfigData _singleGameConfig)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			string export_NavMeshLinkServer = _singleGameConfig.Export_NavMeshLinkServer;
			if (string.IsNullOrEmpty(export_NavMeshLinkServer))
			{
				return null;
			}
			if (!mAllNavMeshLinkRecordDic.TryGetValue(export_NavMeshLinkServer, out OriginalSceneConfigRecord_NavMeshLink value))
			{
				value = CreateNavMeshLinkConfig(_world, export_NavMeshLinkServer);
				if (value == null)
				{
					return null;
				}
				mAllNavMeshLinkRecordDic.Add(export_NavMeshLinkServer, value);
			}
			return value;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_NavMeshLink CreateNavMeshLinkConfig(World _world, string _path)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			OriginalSceneConfigRecord_NavMeshLink originalSceneConfigRecord_NavMeshLink = new OriginalSceneConfigRecord_NavMeshLink();
			if (!(LoadConfigs<NavMeshLinkConfig>(_world, _path) is NavMeshLinkConfig config))
			{
				Log.Error("[LevelProcess][DataProcess]GameConfigManager CreateNavMeshLinkConfig Error!!! _path :  " + _path);
				return null;
			}
			originalSceneConfigRecord_NavMeshLink.Init(config);
			return originalSceneConfigRecord_NavMeshLink;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_AirBox LoadAirBoxConfig(World _world, SingleGameConfigData _singleGameConfig)
	{
		string text = ((_world.IsRunningDedicatedServer() || _world.IsStandalone) ? _singleGameConfig.Export_AirBoxCfgServer : _singleGameConfig.Export_AirBoxCfgClient);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!mAllAirBoxRecordDic.TryGetValue(text, out OriginalSceneConfigRecord_AirBox value))
		{
			value = CreateAirBoxConfig(_world, text);
			if (value == null)
			{
				return null;
			}
			mAllAirBoxRecordDic.Add(text, value);
		}
		else
		{
			Log.Publish("[LevelProcess][DataProcess]GameConfigManager Load Old AirBoxConfig Success!!! _path :  " + text);
		}
		return value;
	}

	private static OriginalSceneConfigRecord_AirBox CreateAirBoxConfig(World _world, string _path)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			OriginalSceneConfigRecord_AirBox originalSceneConfigRecord_AirBox = new OriginalSceneConfigRecord_AirBox();
			if (!(LoadConfigs<AirBoxConfigCollector>(_world, _path) is AirBoxConfigCollector configCollector))
			{
				Log.Error("[LevelProcess][DataProcess]GameConfigManager CreateAirBoxConfig Error!!! _path :  " + _path);
				return null;
			}
			originalSceneConfigRecord_AirBox.Init(configCollector);
			Log.Publish("[LevelProcess][DataProcess]GameConfigManager Create New AirBoxConfig Success!!! _path :  " + _path);
			return originalSceneConfigRecord_AirBox;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_CompositeOrgan LoadCompositeOrganConfig(World _world, SingleGameConfigData _singleGameConfig)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			string export_CompositeOrganServer = _singleGameConfig.Export_CompositeOrganServer;
			if (string.IsNullOrEmpty(export_CompositeOrganServer))
			{
				return null;
			}
			if (!mAllCompositeOrganRecordDic.TryGetValue(export_CompositeOrganServer, out OriginalSceneConfigRecord_CompositeOrgan value))
			{
				value = CreateCompositeOrganConfig(_world, export_CompositeOrganServer);
				if (value == null)
				{
					return null;
				}
				mAllCompositeOrganRecordDic.Add(export_CompositeOrganServer, value);
			}
			return value;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_CompositeOrgan CreateCompositeOrganConfig(World _world, string _path)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			OriginalSceneConfigRecord_CompositeOrgan originalSceneConfigRecord_CompositeOrgan = new OriginalSceneConfigRecord_CompositeOrgan();
			if (!(LoadConfigs<CompositeOrganConfigCollector>(_world, _path) is CompositeOrganConfigCollector cfgCollector))
			{
				Log.Error("[LevelProcess][DataProcess]GameConfigManager CreateCompositeOrganConfig Error!!! _path :  " + _path);
				return null;
			}
			originalSceneConfigRecord_CompositeOrgan.Init(cfgCollector);
			return originalSceneConfigRecord_CompositeOrgan;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_Turret LoadTurretConfig(World _world, SingleGameConfigData _singleGameConfig)
	{
		if (_world.IsRunningDedicatedServer())
		{
			string export_TurretServer = _singleGameConfig.Export_TurretServer;
			if (string.IsNullOrEmpty(export_TurretServer))
			{
				return null;
			}
			if (!mAllTurretRecordDic.TryGetValue(export_TurretServer, out OriginalSceneConfigRecord_Turret value))
			{
				value = CreateTurretConfig(_world, export_TurretServer);
				if (value == null)
				{
					return null;
				}
				mAllTurretRecordDic.Add(export_TurretServer, value);
			}
			return value;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_Turret CreateTurretConfig(World _world, string _path)
	{
		if (_world.IsRunningDedicatedServer())
		{
			OriginalSceneConfigRecord_Turret originalSceneConfigRecord_Turret = new OriginalSceneConfigRecord_Turret();
			if (!(LoadConfigs<TurretSpawnConfig>(_world, _path) is TurretSpawnConfig cfg))
			{
				Log.Error("[LevelProcess][DataProcess]GameConfigManager CreateTurretConfig Error!!! _path :  " + _path);
				return null;
			}
			originalSceneConfigRecord_Turret.Init(cfg);
			return originalSceneConfigRecord_Turret;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_Sound LoadSoundConfig(World _world, SingleGameConfigData _singleGameConfig)
	{
		if (_world.IsRunningClient())
		{
			string export_SoundCfgClient = _singleGameConfig.Export_SoundCfgClient;
			if (string.IsNullOrEmpty(export_SoundCfgClient))
			{
				return null;
			}
			if (!mAllSoundRecordDic.TryGetValue(export_SoundCfgClient, out OriginalSceneConfigRecord_Sound value))
			{
				value = CreateSoundConfig(_world, export_SoundCfgClient);
				if (value == null)
				{
					return null;
				}
				mAllSoundRecordDic.Add(export_SoundCfgClient, value);
			}
			return value;
		}
		return null;
	}

	private static OriginalSceneConfigRecord_Sound CreateSoundConfig(World _world, string _path)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			OriginalSceneConfigRecord_Sound originalSceneConfigRecord_Sound = new OriginalSceneConfigRecord_Sound();
			if (!(LoadConfigs<SoundConfig>(_world, _path) is SoundConfig allSoundConfig))
			{
				Log.Error("[LevelProcess][DataProcess]GameConfigManager CreateSoundConfig Error!!! _path :  " + _path);
				return null;
			}
			originalSceneConfigRecord_Sound.Init(allSoundConfig);
			return originalSceneConfigRecord_Sound;
		}
		return null;
	}

	private static BDConfigs LoadBdConfigs(World _world)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			uint sceneAndModeId = LevelUtils.GetSceneAndModeId(_world);
			return new BDConfigs(_world, sceneAndModeId);
		}
		return null;
	}

	private static void HandleModeConfigs(World world, EGameMode gameMode)
	{
		InitializePlayerAimHelperSystemMatcher(world, gameMode);
	}

	public static void InitializePlayerAimHelperSystemMatcher(World world, EGameMode gameMode)
	{
		AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
		if (singletonComponent != null)
		{
			if (GameModeUtils.IsPVPMode(gameMode))
			{
				singletonComponent.AimHelperSystemMatcher = Matcher.AllOfTags(63).AnyOfTags(1003, 1001);
			}
			else
			{
				singletonComponent.AimHelperSystemMatcher = Matcher.AllOfTags(1003).AnyOfTags(63);
			}
		}
	}

	private static IGameCfgScene LoadConfigs<T>(World world, string assetPath) where T : IGameCfgScene
	{
		TextAsset textAsset = null;
		if (world.IsRunningDedicatedServer())
		{
			textAsset = Resources.Load<TextAsset>(assetPath);
		}
		else if (world.IsStandalone || world.IsRunningClient())
		{
			Log.Warning("[LevelDataLoad][Configs]: Load at assetPath:" + assetPath + " 单机/客户端暂时不支持加载，新手关改ABFace");
			return null;
		}
		if (textAsset != null && textAsset.text != null)
		{
			T? val = JsonConvert.DeserializeObject<T>(textAsset.text, new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.Auto
			});
			Log.Publish("[LevelDataLoad][Configs][SpawnPos]: Load at assetPath:" + assetPath);
			return val;
		}
		Log.Error("[LevelDataLoad][Configs]:  Load  Fail,at assetPath:" + assetPath);
		return null;
	}

	public static Tables GetTables(World _world)
	{
		return _world?.GetSingletonComponent<GameLevelStaticDataCacheComponent>(createNew: false)?.GetTables();
	}

	public static BaseGameModeConfigData GetCurModeConfigData(World _world)
	{
		return _world.GetSingletonComponent<GameLevelStaticDataCacheComponent>(createNew: false).GetModeConfig();
	}

	public static Dictionary<int, MovementConfigBase> GetId2MoveConfigData(World _world)
	{
		return _world.GetSingletonComponent<MovementConfigInfoComponent>(createNew: false).IdToMovementConfigDict;
	}

	public static GameModeConst GetGameModeConst(World _world)
	{
		return _world.GetSingletonComponent<GameLevelStaticDataCacheComponent>(createNew: false)?.GetGameModeConst();
	}

	public static Dictionary<string, MovementConfigBase> GetNameToMoveConfigData(World _world)
	{
		return _world.GetSingletonComponent<MovementConfigInfoComponent>(createNew: false).NameToMovementConfigDict;
	}

	public static SingleGameConfigData GetCurSingleGameConfigData(World _world)
	{
		return _world.GetSingletonComponent<GameLevelStaticDataCacheComponent>(createNew: false).GetCurSingleGameConfig();
	}

	public static T GetOriginalSceneConfig<T>(World _world, EModuleCfgType _moduleType) where T : OriginalSceneConfigBase
	{
		if (_world == null)
		{
			return null;
		}
		GameLevelStaticDataCacheComponent singletonComponent = _world.GetSingletonComponent<GameLevelStaticDataCacheComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return GetDefaultOriginalSceneConfig<T>(_moduleType);
		}
		T originalSceneConfig = singletonComponent.GetOriginalSceneConfig<T>(_moduleType);
		if (originalSceneConfig != null)
		{
			return originalSceneConfig;
		}
		return GetDefaultOriginalSceneConfig<T>(_moduleType);
	}

	private static T GetDefaultOriginalSceneConfig<T>(EModuleCfgType _moduleType) where T : OriginalSceneConfigBase
	{
		if (EModuleCfgType.Pawn == _moduleType)
		{
			return null;
		}
		if (mDefaultOriginalConfigDic.TryGetValue(_moduleType, out OriginalSceneConfigBase value))
		{
			if (value is T result)
			{
				return result;
			}
			mDefaultOriginalConfigDic.Remove(_moduleType);
		}
		T val = Activator.CreateInstance<T>();
		mDefaultOriginalConfigDic.Add(_moduleType, val);
		return val;
	}

	public static T GetIConfigData<T>(World _world) where T : IConfig
	{
		if (_world == null)
		{
			return default;
		}
		GameLevelStaticDataCacheComponent singletonComponent = _world.GetSingletonComponent<GameLevelStaticDataCacheComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return default;
		}
		return singletonComponent.GetIConfig<T>(_world);
	}

	public static (float3, float3) GetSceneBounds(World _world)
	{
		if (_world == null)
		{
			return default;
		}
		GameLevelStaticDataCacheComponent singletonComponent = _world.GetSingletonComponent<GameLevelStaticDataCacheComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return default;
		}
		return (singletonComponent.GetSceneBoundsMin(), singletonComponent.GetSceneBoundsMax());
	}

	public static BDConfigs GetBdConfigs(World _world)
	{
		return _world?.GetSingletonComponent<GameLevelStaticDataCacheComponent>(createNew: false)?.GetBdConfigs();
	}

	public static bool TrySetCachedSkillConfig(World _world, PassiveSkill _skillInfo, out SkillCfg _cfg)
	{
		_cfg = default;
		if (_world == null)
		{
			return false;
		}
		return _world.GetSingletonComponent<GameLevelStaticDataCacheComponent>(createNew: false)?.TryAddSkillCfg(_world, _skillInfo, out _cfg) ?? false;
	}

	public static bool TryGetCachedSkillConfig(World _world, int _skillid, out SkillCfg _cfg)
	{
		_cfg = default;
		if (_world == null)
		{
			return false;
		}
		return _world.GetSingletonComponent<GameLevelStaticDataCacheComponent>(createNew: false)?.TryGetSkillCfg(_world, _skillid, out _cfg) ?? false;
	}
}
