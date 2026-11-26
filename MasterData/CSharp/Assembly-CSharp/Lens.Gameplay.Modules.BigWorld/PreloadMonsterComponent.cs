using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.CostProfiler;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldPlayable;
using Azur.Perf;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadMonsterComponent : PreloadComponent
{
	protected readonly string TimeLineFolder = "Timeline/Battle/{0}.prefab";

	protected List<string> m_groupTimelines = new List<string>(8);

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadMonsterComponent";

	protected override EntityPreloadManager.EFrameActionTaskGroup frameActionTaskGroup => EntityPreloadManager.EFrameActionTaskGroup.createEntity;

	protected override int frameActionTaskWeight => 3;

	public async UniTask Preload(int _entityID, EntityManager.CreateMonsterData data, EnemyUnit enemyUnit, Action onStoreOver, CancellationToken? _token)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		if (token.IsCancellationRequested)
		{
			return;
		}
		LoadPriority loadPriority = AssetLoadPriority.GetPriority("Battle_Monster_Model");
		if (Priority < loadPriority)
		{
			Priority = loadPriority;
		}
		CostProfiler.BeginModule("Monster", _entityID, data.configID);
		CostProfiler.BeginRecord(_entityID, "LoadConfig", CostType.None, this, "Preload");
		EntityID = _entityID;
		configID = data.configID;
		int enemyID = data.configID;
		TDEnemy enemyConfig = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(enemyID);
		TDUnit unitConfig = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(enemyConfig.unitId);
		TDUnitProperty unitProperty = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(enemyConfig.propertyId);
		TDEnemyPack data2 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(data.enemyPackId);
		if (data2 != null)
		{
			int propertyId = data2.propertyId;
			if (propertyId != 0)
			{
				unitProperty = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(propertyId);
			}
		}
		CostProfiler.EndRecord(_entityID, "LoadConfig", CostType.None, ",加载配置", this, "Preload");
		if (unitConfig == null || unitConfig.fsmconfig == null || unitConfig.fsmconfig.Length < 1)
		{
			MJLog.LogError("PreloadMonster: UnitConfig Error, can not get fsmconfig, enemyID : {0} UnitID : {1}。", data.configID, enemyConfig.unitId);
		}
		CostProfiler.BeginRecord(_entityID, "Preload Other", CostType.None, this, "Preload");
		PreloadFsm(unitConfig.fsmconfig[0]);
		PreloadCharacterControlConfig(unitConfig.characterControl[0]);
		PreloadModel(unitConfig.GetModelPath(data.specialColorParam));
		PreloadDeadEffect(unitConfig.GetDeadEffect());
		StateModeTypeMask stateModeTypeMask = StateModeTypeMask.None;
		EPlayableType ePlayableType = EPlayableType.Undefined;
		AzurUnitComponentBase azurUnitComponentBase = data.belongUnit?.BelongGroup?.GetComponent<AzurUnitComponentBase>();
		if (azurUnitComponentBase != null)
		{
			ePlayableType = (EPlayableType)azurUnitComponentBase.belongObject.belongUnit.playableTypeConfig.id;
		}
		if (ePlayableType == EPlayableType.FlightChase)
		{
			stateModeTypeMask = StateModeTypeMask.FlightChase;
		}
		else
		{
			for (int i = 0; i < enemyConfig.GetMoveType().Count; i++)
			{
				switch ((ControlProperty.EMoveType)enemyConfig.GetMoveType().get_Item(i))
				{
				case ControlProperty.EMoveType.Ground:
					stateModeTypeMask |= StateModeTypeMask.Kibo3CGround;
					if (ResStrategyMgr.preloadSkill.PreloadBeHitAnimation)
					{
						stateModeTypeMask |= StateModeTypeMask.KiboBeHitGround;
					}
					break;
				case ControlProperty.EMoveType.Air:
					stateModeTypeMask |= StateModeTypeMask.Kibo3CAir;
					if (ResStrategyMgr.preloadSkill.PreloadBeHitAnimation)
					{
						stateModeTypeMask |= StateModeTypeMask.KiboBeHitAir;
					}
					break;
				case ControlProperty.EMoveType.WaterSurface:
					stateModeTypeMask |= StateModeTypeMask.Kibo3CWaterSurface;
					if (ResStrategyMgr.preloadSkill.PreloadBeHitAnimation)
					{
						stateModeTypeMask |= StateModeTypeMask.KiboBeHitWaterSurface;
					}
					break;
				}
			}
		}
		if (AzurAssets.CheckLocationValid(unitConfig.animatorConfig[7]))
		{
			PreloadAnimatorController(unitConfig.animatorConfig[7], new PriorityData(stateModeTypeMask), new PriorityData(101, stateModeTypeMask));
		}
		else
		{
			PreloadAnimatorController(unitConfig.animatorConfig[1], new PriorityData(stateModeTypeMask), new PriorityData(101, stateModeTypeMask));
		}
		EarlyStoreAnimatorController();
		CostProfiler.EndRecord(_entityID, "Preload Other", CostType.None, ",加载其他资源：Fsm/CharacterControl...", this, "Preload");
		CostProfiler.BeginRecord(_entityID, "PreloadAnimatorTimeline", CostType.None, this, "Preload");
		if (!AzurAssets.CheckLocationValid(unitConfig.animatorConfig[10]))
		{
			await PreloadAnimatorTimeline(unitConfig.animatorConfig[4], token, stateModeTypeMask);
		}
		else
		{
			await PreloadAnimatorTimeline(unitConfig.animatorConfig[10], token, stateModeTypeMask);
		}
		CostProfiler.EndRecord(_entityID, "PreloadAnimatorTimeline", CostType.None, ",预加载Timeline", this, "Preload");
		CostProfiler.BeginRecord(_entityID, "PreloadGraph", CostType.None, this, "Preload");
		int num = unitProperty.behavior;
		if (data.isWorldMonster && data.aiId != 0)
		{
			TDWorldAi data3 = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(data.aiId);
			if (data3 != null && data3.changeBattleTreeId != 0)
			{
				num = data3.changeBattleTreeId;
			}
		}
		TDBattleBehaviortree data4 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(num);
		if (data4 != null)
		{
			string path = data4.behaviorTree[0];
			PreloadGraph(path);
		}
		else
		{
			MJLog.LogError("[{0}-{1}-{2}]Can NOT get Behaviortree Config!! behavior:{3}", enemyID, enemyConfig.unitId, enemyConfig.propertyId, num);
		}
		CostProfiler.EndRecord(_entityID, "PreloadGraph", CostType.None, ",预加载Graph", this, "Preload");
		CostProfiler.BeginRecord(_entityID, "PreloadMediaPackEffect", CostType.None, this, "Preload");
		PreloadMediaPackEffect("pre_common_monster_birth");
		if (enemyUnit != null)
		{
			TDWorldEnemyGroup data5 = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(enemyUnit.BelongGroup.GroupID);
			m_groupTimelines.Clear();
			if (data5 != null && data5.battleFsmType != 0 && ResStrategyMgr.memoryLevel == MemoryLevel.ExtremelyHigh)
			{
				string value = null;
				if (BattleConfigManager.Data.battleTypeEnumDic.TryGetValue(data5.battleFsmType, ref value) && !string.IsNullOrEmpty(value))
				{
					PreloadGraph(value);
				}
				else
				{
					MJLog.LogError("预加载战场状态机失败，battleFsmType:{0} 未在 battleTypeEnumDic 配置, groupID:{1}", data5.battleFsmType, data5.id, ELogModule.Entity);
				}
			}
		}
		CostProfiler.EndRecord(_entityID, "PreloadMediaPackEffect", CostType.None, ",预加载MediaPackEffect", this, "Preload");
		CostProfiler.BeginRecord(_entityID, "StoreLookAtVisualCamera", CostType.None, this, "Preload");
		(CameraManager.GetTactics(ECameraType.LookAt) as LookAtCameraTacticsManager).StoreLookAtVisualCamera(unitConfig.looaAtCamera, _entityID);
		CostProfiler.EndRecord(_entityID, "StoreLookAtVisualCamera", CostType.None, null, this, "Preload");
		await Build(() =>
		{
			onStoreOver?.Invoke();
			CostProfiler.EndModule(_entityID);
		}, token);
	}

	public async UniTask Preload(int _entityID, EntityManager.CreateControllableData data, EnemyUnit enemyUnit, Action onStoreOver, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		LoadPriority loadPriority = AssetLoadPriority.GetPriority("Battle_Hero_Model");
		if (Priority < loadPriority)
		{
			Priority = loadPriority;
		}
		EntityID = _entityID;
		configID = data.configID;
		CostProfiler.BeginModule("ControllableMonster", _entityID, data.configID);
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty unitProperty = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		PreloadFsm(data3.fsmconfig[0]);
		PreloadCharacterControlConfig(data3.characterControl[0]);
		PreloadModel(data3.GetModelPath(data.specialParam));
		if (data3.animBakeConfig.Length != 0)
		{
			PreloadBakeAnimationConfig(data3.animBakeConfig[0]);
		}
		PreloadDeadEffect(data3.GetDeadEffect());
		StateModeTypeMask stateModeTypeMask = StateModeTypeMask.None;
		for (int i = 0; i < data2.GetMoveType().Count; i++)
		{
			switch ((ControlProperty.EMoveType)data2.GetMoveType().get_Item(i))
			{
			case ControlProperty.EMoveType.Ground:
				stateModeTypeMask |= StateModeTypeMask.Kibo3CGround;
				if (ResStrategyMgr.preloadSkill.PreloadBeHitAnimation)
				{
					stateModeTypeMask |= StateModeTypeMask.KiboBeHitGround;
				}
				break;
			case ControlProperty.EMoveType.Air:
				stateModeTypeMask |= StateModeTypeMask.Kibo3CAir;
				if (ResStrategyMgr.preloadSkill.PreloadBeHitAnimation)
				{
					stateModeTypeMask |= StateModeTypeMask.KiboBeHitAir;
				}
				break;
			case ControlProperty.EMoveType.WaterSurface:
				stateModeTypeMask |= StateModeTypeMask.Kibo3CAir;
				if (ResStrategyMgr.preloadSkill.PreloadBeHitAnimation)
				{
					stateModeTypeMask |= StateModeTypeMask.KiboBeHitWaterSurface;
				}
				break;
			}
		}
		if (AzurAssets.CheckLocationValid(data3.animatorConfig[7]))
		{
			PreloadAnimatorController(data3.animatorConfig[7], new PriorityData(stateModeTypeMask), new PriorityData(101, stateModeTypeMask));
		}
		else
		{
			PreloadAnimatorController(data3.animatorConfig[1], new PriorityData(stateModeTypeMask), new PriorityData(101, stateModeTypeMask));
		}
		if (!AzurAssets.CheckLocationValid(data3.animatorConfig[10]))
		{
			await PreloadAnimatorTimeline(data3.animatorConfig[4], token, stateModeTypeMask);
		}
		else
		{
			await PreloadAnimatorTimeline(data3.animatorConfig[10], token, stateModeTypeMask);
		}
		string path = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(unitProperty.behavior).behaviorTree[0];
		PreloadGraph(path);
		PreloadMediaPackEffect("pre_common_monster_birth");
		await Build(() =>
		{
			onStoreOver?.Invoke();
			CostProfiler.EndModule(_entityID);
		}, token);
	}

	private void PreloadDeadEffect(List<string> deadEffect)
	{
		foreach (string item in deadEffect)
		{
			PreloadMediaPackEffect(item);
		}
	}

	public override void OnReset()
	{
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(configID).unitId);
		(CameraManager.GetTactics(ECameraType.LookAt) as LookAtCameraTacticsManager)?.RemoveLookAtVisualCamera(data.looaAtCamera, entityID);
		base.OnReset();
	}
}
