using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework.Core;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleManager : Singleton<BattleManager>
{
	private const string m_battleRootName = "[Battle-BattleManagerNode]";

	private bool m_finalKilled;

	private GameObject m_battleRoot;

	private Dictionary<int, EntityHandle> battleFieldEntityDic = new Dictionary<int, EntityHandle>();

	private Dictionary<int, EntityHandle> kiBoFieldEntityDic = new Dictionary<int, EntityHandle>();

	private Dictionary<int, Action<EntityHandle>> m_kiBoFieldCreateDic = new Dictionary<int, Action<EntityHandle>>();

	public static BattleRelationGraph relationGraph = new BattleRelationGraph();

	public static RescueDataCenter rescueCenter = new RescueDataCenter();

	public static BattleNormalCenter battleNormalCenter;

	public static BattleAirWallCenter battleAirWallCenter;

	private static bool? isInBossBattle;

	private Dictionary<int, Action<EntityHandle>> m_battleFieldCreateDic = new Dictionary<int, Action<EntityHandle>>();

	private CombatEffectProcessManager m_comEffectProcessManager;

	public static EntityHandle battleFieldEntity { get; private set; }

	public static EntityHandle kiBoFieldEntity { get; private set; }

	public static CombatEffectProcessManager combatEffectProcessManager => Singleton<BattleManager>.p_instance.m_comEffectProcessManager;

	public override void Ctor()
	{
		base.Ctor();
	}

	private void RefreshCurBattleFieldEntity()
	{
		isInBossBattle = null;
		foreach (EntityHandle value in battleFieldEntityDic.Values)
		{
			BattleFieldEntity entity = value.GetEntity<BattleFieldEntity>();
			if (entity != null && entity.IsValid() && (entity.data.battleFieldState == EBattleFieldState.EnterState || entity.data.battleFieldState == EBattleFieldState.StartState))
			{
				battleFieldEntity = value;
				return;
			}
		}
		battleFieldEntity = null;
	}

	private void RefreshCurKiBoPVEFieldEntity()
	{
		foreach (EntityHandle value in kiBoFieldEntityDic.Values)
		{
			KiBoFieldEntity entity = value.GetEntity<KiBoFieldEntity>();
			if (entity != null && entity.data.battleFieldState != EBattleFieldState.None)
			{
				kiBoFieldEntity = value;
				return;
			}
		}
		kiBoFieldEntity = null;
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		m_comEffectProcessManager = new CombatEffectProcessManager();
		m_comEffectProcessManager.Initialize();
		CombatNumericalCalculationEnv.Initialize();
	}

	public override void EnterGame()
	{
		base.EnterGame();
		DriveManager.AddDrive(EExternalDrive.BuffRefresh, OnBuffRefresh);
		battleNormalCenter = new BattleNormalCenter();
		battleNormalCenter.OnCreate();
		battleAirWallCenter = new BattleAirWallCenter();
		battleAirWallCenter.OnCreate();
		relationGraph.Init();
		rescueCenter.Create();
		EntityManager.AddEntityOnRemoveHandler(OnEntityRemove);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChange);
		m_comEffectProcessManager?.Start();
		isInBossBattle = null;
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnected);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
	}

	private void OnStartFullReconnect(EGameConnectStatus status, VarList args)
	{
		battleNormalCenter?.ResetForFullReconnect();
		ClearBattleFieldEntities();
		battleAirWallCenter?.ResetForFullReconnect();
		m_finalKilled = false;
	}

	private void OnFullReconnected(EGameConnectStatus status, VarList args)
	{
		isInBossBattle = null;
	}

	private void OnBattleStateChange(EBattleEvents id, VarList args)
	{
		if (id == EBattleEvents.BattleStateChange)
		{
			switch ((EBattleFieldType)args.GetInt(3))
			{
			case EBattleFieldType.PetFightBatle:
				RefreshCurKiBoPVEFieldEntity();
				break;
			case EBattleFieldType.WorldImmediateBattle:
				RefreshCurBattleFieldEntity();
				break;
			}
		}
	}

	private void OnEntityRemove(EntityHandle obj)
	{
		Entity entity = obj.entity;
		if (entity.data.entityType == EEntityType.BattleField)
		{
			if (battleFieldEntityDic.ContainsKey(entity.data.entityId))
			{
				battleFieldEntityDic.Remove(entity.data.entityId);
				RefreshCurBattleFieldEntity();
			}
			else if (kiBoFieldEntityDic.ContainsKey(entity.data.entityId))
			{
				kiBoFieldEntityDic.Remove(entity.data.entityId);
				RefreshCurKiBoPVEFieldEntity();
			}
		}
	}

	private void ClearBattleFieldEntities()
	{
		foreach (int item in new List<int>(battleFieldEntityDic.Keys))
		{
			EntityManager.RemoveImmediateEntityWithEntityId(item);
		}
		foreach (int item2 in new List<int>(kiBoFieldEntityDic.Keys))
		{
			EntityManager.RemoveImmediateEntityWithEntityId(item2);
		}
		battleFieldEntity = null;
		kiBoFieldEntity = null;
		battleFieldEntityDic.Clear();
		kiBoFieldEntityDic.Clear();
		m_battleFieldCreateDic.Clear();
		m_kiBoFieldCreateDic.Clear();
	}

	public override void ExitGame()
	{
		base.ExitGame();
		EntityManager.RemoveEntityOnRemoveHandler(OnEntityRemove);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChange);
		DriveManager.RemoveDrive(EExternalDrive.BuffRefresh, OnBuffRefresh);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnected);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		ClearBattleFieldEntities();
		isInBossBattle = null;
		battleAirWallCenter.OnDispose();
		battleAirWallCenter = null;
		battleNormalCenter.OnDispose();
		battleNormalCenter = null;
		relationGraph.Dispose();
		rescueCenter.Dispose();
		m_comEffectProcessManager?.Clear();
	}

	public static bool IsInBattle(EntityHandle aliveEntity)
	{
		if (aliveEntity == null)
		{
			return false;
		}
		if (IsInKiBoBattle())
		{
			return true;
		}
		return BattleRelationUtil.IsInBattle(aliveEntity);
	}

	public static int CreateKiBoFieldEntity(EntityManager.CreateKiBoFieldData data, Action<EntityHandle> callback)
	{
		if (data.mode == EntityManager.KiBoBattleMode.CoopPlayerPVE)
		{
			if (string.IsNullOrEmpty(data.path))
			{
				data.path = "Config/Battle/KiBoFsm/ast_fsm_kibocoopplayerpve.asset";
			}
			else if (!data.path.Contains("901"))
			{
				data.path = "Config/Battle/KiBoFsm/ast_fsm_kibocoopplayerpve.asset";
			}
		}
		int num = EntityManager.CreateKiBoFieldEntity(data, OnKiBoFieldEntityLoadEnd);
		if (EntityManager.GetEntity(num) != null)
		{
			callback?.Invoke(EntityManager.GetEntity(num));
		}
		else
		{
			Singleton<BattleManager>.p_instance.kiBoFieldEntityDic.Add(num, null);
			Singleton<BattleManager>.p_instance.m_kiBoFieldCreateDic.Add(num, callback);
		}
		return num;
	}

	public static void OnKiBoFieldEntityLoadEnd(EntityHandle entity)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		Singleton<BattleManager>.p_instance.kiBoFieldEntityDic.set_Item(entity2.data.entityId, entity);
		if (Singleton<BattleManager>.p_instance.m_kiBoFieldCreateDic.ContainsKey(entity2.data.entityId))
		{
			Singleton<BattleManager>.p_instance.m_kiBoFieldCreateDic.get_Item(entity2.data.entityId)(entity);
			Singleton<BattleManager>.p_instance.m_kiBoFieldCreateDic.Remove(entity2.data.entityId);
		}
	}

	public static int CreateBattleFieldEntity(EntityManager.CreateBattleFieldData data, Action<EntityHandle> callback = null)
	{
		int num = EntityManager.CreateBattleFieldEntity(data, OnBattleFieldEntityLoadEnd);
		if (EntityManager.GetEntity(num) != null)
		{
			callback?.Invoke(EntityManager.GetEntity(num));
		}
		else
		{
			Singleton<BattleManager>.p_instance.m_battleFieldCreateDic.Add(num, callback);
		}
		if (!Singleton<BattleManager>.p_instance.battleFieldEntityDic.ContainsKey(num))
		{
			Singleton<BattleManager>.p_instance.battleFieldEntityDic.Add(num, null);
		}
		return num;
	}

	public static void OnBattleFieldEntityLoadEnd(EntityHandle entity)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (Singleton<BattleManager>.p_instance.battleFieldEntityDic.ContainsKey(entity2.data.entityId))
		{
			Singleton<BattleManager>.p_instance.battleFieldEntityDic.set_Item(entity2.data.entityId, entity);
		}
		else
		{
			Singleton<BattleManager>.p_instance.battleFieldEntityDic.Add(entity2.data.entityId, entity);
		}
		if (Singleton<BattleManager>.p_instance.m_battleFieldCreateDic.ContainsKey(entity2.data.entityId))
		{
			Singleton<BattleManager>.p_instance.m_battleFieldCreateDic.get_Item(entity2.data.entityId)(entity);
			Singleton<BattleManager>.p_instance.m_battleFieldCreateDic.Remove(entity2.data.entityId);
		}
	}

	public override void Update()
	{
		base.Update();
		if (battleNormalCenter != null)
		{
			battleNormalCenter.OnUpdate();
		}
		if (battleAirWallCenter != null)
		{
			battleAirWallCenter.OnUpdate();
		}
		rescueCenter?.Update();
		m_comEffectProcessManager?.Update();
	}

	public static void ForceOutBattle(Action<int> callback = null)
	{
		if (battleFieldEntity == null)
		{
			return;
		}
		BattleFieldEntity entity = battleFieldEntity.GetEntity<BattleFieldEntity>();
		if (entity != null)
		{
			if (callback != null)
			{
				entity.handler.onEndHandler.Add(callback);
			}
			entity.SetFieldState(EBattleFieldState.ForceOutState);
		}
	}

	public static void SetFinalKilled(bool finalKilled)
	{
		Singleton<BattleManager>.p_instance.m_finalKilled = finalKilled;
	}

	public static bool GetFinalKilled()
	{
		return Singleton<BattleManager>.p_instance.m_finalKilled;
	}

	private void OnBuffRefresh(BaseDriveArgs _args)
	{
		if (!(_args is ChangeBuffDriveArgs changeBuffDriveArgs))
		{
			return;
		}
		foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
		{
			if (allHero.entity.data.configId != changeBuffDriveArgs.owner && !changeBuffDriveArgs.isAll)
			{
				continue;
			}
			if (changeBuffDriveArgs.buffState == EBuffState.AddBuff || changeBuffDriveArgs.buffState == EBuffState.UpdateBuff)
			{
				BaseElement existElement = allHero.GetEntity<AliveEntity>().data.elementProperty.GetExistElement(changeBuffDriveArgs.buffId);
				if (existElement != null)
				{
					existElement.RefreshTotalTime(existElement.duration + (float)changeBuffDriveArgs.lastTime);
					existElement.SetLayer(changeBuffDriveArgs.overlay);
					continue;
				}
				ConfigObject element = SkillConfigManager.GetElement(changeBuffDriveArgs.buffId);
				CustomBattleVerifyInfo verifyInf = new CustomBattleVerifyInfo
				{
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
					source_id = 6L,
					opTime = (ulong)TimeUtility.NowMillisecond
				};
				existElement = ElementRuntimeTypeMap.ParseToElement(element) as BaseElement;
				existElement.SetExecutor(allHero, allHero);
				existElement?.Parse(element, SkillSourceStruct.s_default, verifyInf);
				allHero.entity.Execute(existElement);
				if (!changeBuffDriveArgs.isLocal)
				{
					existElement.RefreshTotalTime(existElement.duration + (float)changeBuffDriveArgs.lastTime);
					existElement.SetLayer(changeBuffDriveArgs.overlay);
				}
			}
			else if (changeBuffDriveArgs.buffState == EBuffState.RemoveBuff)
			{
				BaseElement existElement2 = allHero.GetEntity<AliveEntity>().data.elementProperty.GetExistElement(changeBuffDriveArgs.buffId);
				if (existElement2 != null)
				{
					existElement2.free = true;
				}
			}
		}
	}

	public static bool IsInFieldBattle()
	{
		if (Singleton<BattleManager>.p_instance == null)
		{
			return false;
		}
		BattleFieldEntity battleFieldEntity = BattleManager.battleFieldEntity?.GetEntity<BattleFieldEntity>();
		if (battleFieldEntity == null || !battleFieldEntity.IsValid())
		{
			return false;
		}
		if (battleFieldEntity.data.battleFieldState != EBattleFieldState.None)
		{
			return battleFieldEntity.data.battleFieldState != EBattleFieldState.ExitState;
		}
		return false;
	}

	public static bool IsInKiBoBattle()
	{
		if (Singleton<BattleManager>.p_instance == null)
		{
			return false;
		}
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			return true;
		}
		KiBoFieldEntity kiBoFieldEntity = BattleManager.kiBoFieldEntity?.GetEntity<KiBoFieldEntity>();
		if (kiBoFieldEntity == null || !kiBoFieldEntity.IsValid())
		{
			return false;
		}
		if (kiBoFieldEntity.data.battleFieldState != EBattleFieldState.None)
		{
			return kiBoFieldEntity.data.battleFieldState != EBattleFieldState.ExitState;
		}
		return false;
	}

	public override void LateUpdate()
	{
		base.LateUpdate();
		m_comEffectProcessManager?.LateUpdate();
	}

	public override void Dispose()
	{
		base.Dispose();
		m_comEffectProcessManager?.Dispose();
		m_comEffectProcessManager = null;
		CombatNumericalCalculationEnv.Shutdown();
	}

	public static void RemoveBattleFieldEntity(int id)
	{
		Singleton<BattleManager>.p_instance.battleFieldEntityDic.Remove(id);
		EntityManager.RemoveImmediateEntityWithEntityId(id);
	}

	public static bool IsInBossBattle()
	{
		if (isInBossBattle.HasValue)
		{
			return isInBossBattle.Value;
		}
		if (battleFieldEntity != null)
		{
			List<MonsterGroupBattleInfo> nowBattleInfoList = battleNormalCenter.GetNowBattleInfoList();
			for (int i = 0; i < nowBattleInfoList.Count; i++)
			{
				if (nowBattleInfoList.get_Item(i).enemyGroup.HasMonsterType(EMonsterType.BOSS))
				{
					isInBossBattle = true;
					return true;
				}
			}
		}
		isInBossBattle = false;
		return false;
	}

	public static bool IsBossFight()
	{
		if (battleFieldEntity != null)
		{
			List<MonsterGroupBattleInfo> nowBattleInfoList = battleNormalCenter.GetNowBattleInfoList();
			for (int i = 0; i < nowBattleInfoList.Count; i++)
			{
				if (nowBattleInfoList.get_Item(i).enemyGroup.HasMonsterType(EMonsterType.BOSS))
				{
					return true;
				}
			}
		}
		return false;
	}
}
