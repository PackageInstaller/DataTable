#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using cfg.common;

namespace CSnap.Core;

public abstract class GmCommandHandlerBase
{
	protected World world;

	public GmCommandHandlerBase(World world)
	{
		this.world = world;
	}

	protected bool AllAIBehaviorEnable(Entity playerEntity, List<string> paramList)
	{
		bool flag = paramList.Count > 0;
		Log.Publish("[GM][AI][Monster] GM {0} 所有AI逻辑", flag ? "启用" : "停止");
		return MonsterUtility.AllAIBehaviorEnable(playerEntity.GetEntityWorld() as World, flag);
	}

	protected bool EnemyAIBehaviorEnable(Entity playerEntity, List<string> paramList)
	{
		bool flag = paramList.Count > 0;
		Log.Publish("[GM][AI][Monster] GM {0} {1} 所有敌方AI逻辑", flag ? "启用" : "停止", playerEntity.ID);
		return MonsterUtility.PlayerEnemyAIBehaviorEnable(playerEntity.GetEntityWorld() as World, playerEntity, flag);
	}

	protected bool AllyAIBehaviorEnable(Entity playerEntity, List<string> paramList)
	{
		bool flag = paramList.Count > 0;
		Log.Publish("[GM][AI][Monster] GM {0}  {1} 所有友方AI逻辑", flag ? "启用" : "停止", playerEntity.ID);
		return MonsterUtility.PlayerAllyAIBehaviorEnable(playerEntity.GetEntityWorld() as World, playerEntity, flag);
	}

	protected bool SetBulletId(Entity entity, List<string> paramList)
	{
		Log.Publish($"[GM]SetBulletId Entity : 【{entity.ID}】 ParamCount : 【{paramList.Count}】");
		if (paramList.Count > 0)
		{
			PawnUtil.gmSetBulletId = int.Parse(paramList.get_Item(0));
		}
		Log.Publish("[GM]PawnUtil.gmSetBulletId:" + PawnUtil.gmSetBulletId);
		return false;
	}

	protected bool ClearBulletId(Entity entity, List<string> paramList)
	{
		Log.Publish($"[GM]ClearBulletId Entity : 【{entity.ID}】 ParamCount : 【{paramList.Count}】");
		PawnUtil.gmSetBulletId = 0;
		return false;
	}

	protected bool AddItemByID(Entity playerEntity, List<string> paramList)
	{
		Log.Publish($"[GM]AddItemByID Entity : 【{playerEntity.ID}】 ParamCount : 【{paramList.Count}】");
		if (paramList.Count == 0)
		{
			Log.Error($"GM.AddItemByID: {playerEntity?.ID} getIDMS error");
			return false;
		}
		string[] array = paramList.get_Item(0).Split(",");
		if (array.Length < 2)
		{
			return false;
		}
		int.TryParse(array[0], out var result);
		int.TryParse(array[1], out var result2);
		BackPackUtils.ChangeBackPackItemToEntity(world, playerEntity.ID, EBackPackItemType.Item, result, result2, EEnterBackPackWay.None);
		return true;
	}

	protected bool SetSpawnMonsterLineTime(Entity playerEntity, List<string> paramList)
	{
		Log.Publish($"[GM]SetSpawnMonsterLineTime Entity : 【{playerEntity.ID}】 ParamCount : 【{paramList.Count}】");
		if (paramList == null || paramList.Count == 0)
		{
			return false;
		}
		if (!int.TryParse(paramList.get_Item(0), out var result))
		{
			Log.Error("输入的值不对,只能输入整形 value:" + paramList.get_Item(0));
			return false;
		}
		Dictionary<string, SceneAILineConfig> lineSpawnPointData = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(world, EModuleCfgType.AI).LineSpawnPointData;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, SceneAILineConfig> item in lineSpawnPointData)
		{
			list.Add(item.Value.EventName);
		}
		if (list.Count == 0)
		{
			Log.Error("哥们，这图没兵线吧！");
			return false;
		}
		LevelModuleDataImpl_Ai moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI);
		if (moduleDataImpl == null)
		{
			Log.Error("怪物模块 LevelAIDataSubSystemImpl还未加载完毕！");
			return false;
		}
		MatchPhaseBaseComponent singletonComponent = world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		uint num;
		if (singletonComponent == null)
		{
			Log.Error("阶段有误，因此不会修改怪物下次创建时间，但是怪物刷怪间隔会被改变");
			num = 0u;
		}
		else
		{
			num = math.max(0u, world.CommandFrame - singletonComponent.EnterMatchPhaseFrame);
		}
		foreach (string item2 in list)
		{
			if (lineSpawnPointData.TryGetValue(item2, out var value))
			{
				value.RespawnInterval = result;
			}
			moduleDataImpl.EventMonsterNextRefreshFrame.set_Item(item2, (int)num + result);
		}
		string text = "[GM]设置成功！";
		foreach (string item3 in list)
		{
			text = text + item3 + " ";
		}
		text += $" 时间间隔被设置为 {result}";
		Log.Publish(text);
		return true;
	}

	protected bool SetMaxHp(Entity entity, List<string> paramList)
	{
		Log.Publish($"[GM]SetMaxHp Entity : 【{entity.ID}】 ParamCount : 【{paramList.Count}】");
		if (paramList.Count == 0)
		{
			Log.Error("[GM]SetMaxHp Fail!!! Param Count Is 0!!!");
			return false;
		}
		if (!int.TryParse(paramList.get_Item(0), out var result))
		{
			Log.Error("[GM]SetMaxHp Fail!!! First Param Must Be Int Value!!!");
			return false;
		}
		if (result <= 0)
		{
			Log.Error($"[GM]SetMaxHp Fail!!! First Param Must > 0!!! Current : 【{result}】");
			return false;
		}
		if (!PawnUtil.IsAlive(entity))
		{
			Log.Error("[GM]SetMaxHp Fail!!! Entity Not Alive!!!");
			return false;
		}
		foreach (uint roleEntityId in entity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds)
		{
			if (PawnUtil.IsAlive(world.GetEntity(roleEntityId)))
			{
				float num = GamePlayStaticUtils.GetFinalPropertyValue(world, roleEntityId, EPropertyEnum.Health);
				if (num > (float)result)
				{
					num = result;
				}
				GamePlayStaticUtils.OverridePropertyNoCommand(world, roleEntityId, EPropertyEnum.MaxHealth, result);
				GamePlayStaticUtils.OverridePropertyNoCommand(world, roleEntityId, EPropertyEnum.Health, num);
			}
		}
		return true;
	}

	protected bool SetHp(Entity entity, List<string> paramList)
	{
		Log.Publish($"[GM]SetHp Entity : 【{entity.ID}】 ParamCount : 【{paramList.Count}】");
		if (paramList.Count == 0)
		{
			Log.Error("[GM]SetHp Fail!!! Param Count Is 0!!!");
			return false;
		}
		if (!int.TryParse(paramList.get_Item(0), out var result))
		{
			Log.Error("[GM]SetHp Fail!!! First Param Must Be Int Value!!!");
			return false;
		}
		if (result <= 0)
		{
			Log.Error($"[GM]SetHp Fail!!! First Param Must > 0!!! Current : 【{result}】");
			return false;
		}
		if (!PawnUtil.IsAlive(entity))
		{
			Log.Error("[GM]SetHp Fail!!! Entity Not Alive!!!");
			return false;
		}
		foreach (uint roleEntityId in entity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds)
		{
			if (PawnUtil.IsAlive(world.GetEntity(roleEntityId)))
			{
				float num = result;
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, roleEntityId, EPropertyEnum.MaxHealth);
				if (num > finalPropertyValue)
				{
					num = finalPropertyValue;
				}
				GamePlayStaticUtils.OverridePropertyNoCommand(world, roleEntityId, EPropertyEnum.Health, num);
			}
		}
		return true;
	}

	protected bool AddCampScore(Entity entity, List<string> paramList)
	{
		Log.Publish($"[GM]AddCampScore Entity : 【{entity.ID}】 ParamCount : 【{paramList.Count}】");
		if (paramList.Count < 2)
		{
			Log.Error("[GM]AddCampScore Fail!!! Must Has 2 Params!!!");
			return false;
		}
		int.TryParse(paramList.get_Item(0), out var result);
		int.TryParse(paramList.get_Item(1), out var result2);
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		int index = result - 1;
		singletonComponent.RoundTeamScoreList.set_Item(index, singletonComponent.RoundTeamScoreList.get_Item(index) + result2);
		world.GetSingletonEntity().ModifyComponent<GameStateComponent>(1);
		return true;
	}

	protected bool SetGameOver(Entity entity, List<string> paramList)
	{
		GameFaceDataComponent singletonComponent = world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		EGameResultPendState eGameResultPendState = EGameResultPendState.Win;
		if (paramList.Count <= 0 || !int.TryParse(paramList.get_Item(0), out var result))
		{
			Log.Publish($"[GM]SetGameOver Fail!!! Entity : 【{entity.ID}】 paramList.count : 【{paramList.Count}】");
			return false;
		}
		eGameResultPendState = ((result > 0) ? EGameResultPendState.Win : ((result >= 0) ? EGameResultPendState.Draw : EGameResultPendState.Failed));
		Log.Publish($"[GM]SetGameOver Entity : 【{entity.ID}】 SetRet : 【{eGameResultPendState}】 GM_VALUE : 【{paramList.get_Item(0)}】");
		singletonComponent.GMSetGameResult = eGameResultPendState;
		singletonComponent.GMSetGameResultParam = TeamUtils.GetTeamGroupId(world, entity);
		return true;
	}

	protected bool GmAddPassiveSkillGroup(Entity entity, List<string> paramList)
	{
		Log.Publish($"[GM]GmAddPassiveSkillGroup Entity : {entity.ID} ParamCount : {paramList.Count}");
		if (paramList.Count == 0)
		{
			Log.Error($"GM.GmAddPassiveSkillGroup: {entity?.ID} getIDMS error");
			return false;
		}
		string[] array = paramList.get_Item(0).Split(",");
		if (array.Length < 1)
		{
			return false;
		}
		int.TryParse(array[0], out var result);
		uint result2 = 0u;
		if (paramList.Count >= 2)
		{
			uint.TryParse(paramList.get_Item(1), out result2);
		}
		else
		{
			result2 = entity.GetComponent<PlayerCurrentRoleComponent>().CurrentRoleEntityId;
		}
		Entity entity2 = world.GetEntity(result2);
		if (entity2 == null)
		{
			Log.Error($"GM.GmAddPassiveSkillGroup: {entity?.ID} targetEntity is null");
			return false;
		}
		Log.Publish($"[GM]GmAddPassiveSkillGroup Entity : {entity2.ID} add skill group {result}");
		PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
		passiveGroupFromParams.CasterEntityId = entity2.ID;
		passiveGroupFromParams.TargetEntityID = entity2.ID;
		passiveGroupFromParams.CreateFromType = PassiveCreateFromType.TestOrGMCreate;
		passiveGroupFromParams.PassiveGroupID = result;
		PassiveGroupFromParams pParams = passiveGroupFromParams;
		PassiveSkillUtils.AddPassiveSkillGroup(world, pParams);
		return true;
	}

	protected bool GmRemovePassiveSkillGroup(Entity entity, List<string> paramList)
	{
		Log.Publish($"[GM]GmRemovePassiveSkillGroup Entity : {entity.ID} ParamCount : {paramList.Count}");
		if (paramList.Count == 0)
		{
			Log.Error($"GM.GmRemovePassiveSkillGroup: {entity?.ID} getIDMS error");
			return false;
		}
		string[] array = paramList.get_Item(0).Split(",");
		if (array.Length < 1)
		{
			return false;
		}
		int.TryParse(array[0], out var result);
		uint result2 = 0u;
		if (paramList.Count >= 2)
		{
			uint.TryParse(paramList.get_Item(1), out result2);
		}
		else
		{
			result2 = entity.GetComponent<PlayerCurrentRoleComponent>().CurrentRoleEntityId;
		}
		Entity entity2 = world.GetEntity(result2);
		if (entity2 == null)
		{
			Log.Error($"GM.GmRemovePassiveSkillGroup: {entity?.ID} roleEntity is null");
			return false;
		}
		Log.Publish($"[GM]GmRemovePassiveSkillGroup Entity : {entity2.ID} remove skill group {result}");
		PassiveSkillUtils.RemovePassiveSkillGroup(world, entity2.ID, entity2.ID, result);
		return true;
	}

	protected bool KillSelf(Entity playerEntity, List<string> paramList)
	{
		Log.Publish($"[GM]KillSelf Entity : 【{playerEntity.ID}】 ParamCount : 【{paramList.Count}】");
		Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, playerEntity);
		if (playerControlRole == null)
		{
			Log.Error($"[GM] KillSelf Error!! Control Role Of Player is null!!! playerEntity.ID : {playerEntity.ID}");
			return false;
		}
		Log.Publish($"[GM] KillSelf !!! playerEntity.ID : {playerEntity.ID} RoleEntityId : {playerControlRole.ID}");
		PawnUtil.GetCombatActor(playerControlRole).KillActorImmediately();
		return true;
	}

	protected bool ChangeInteractState(Entity playerEntity, List<string> paramList)
	{
		Log.Publish($"[GM]ChangeInteractState Entity : 【{playerEntity.ID}】 ParamCount : 【{paramList.Count}】");
		if (paramList == null || paramList.Count != 1)
		{
			return false;
		}
		string[] array = paramList.get_Item(0).Split(",");
		if (array.Length < 2)
		{
			return false;
		}
		if (!int.TryParse(array[0], out var result))
		{
			Log.Error("输入的值不对,只能输入整形 value:" + paramList.get_Item(0));
			return false;
		}
		if (!int.TryParse(array[1], out var result2))
		{
			Log.Error("输入的值不对,只能输入整形 value:" + paramList.get_Item(0));
			return false;
		}
		if (!LevelUtils.ChecKWorldValid(world))
		{
			Log.Error("[FlowLog][交互物Log][GM] World Invalid, GM Failed!!!!");
			return false;
		}
		LevelModuleDataImpl_Interact moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Interact>(world, EModuleCfgType.Interact);
		if (moduleDataImpl == null)
		{
			Log.Error("[FlowLog][交互物Log][GM] interactSystemImpl Invalid, GM Failed!!!!");
			return false;
		}
		HashSet<uint> allEntityId = moduleDataImpl.GetAllEntityId();
		if (allEntityId == null || allEntityId.Count == 0)
		{
			Log.Error($"[FlowLog][交互物Log]ChangeInteractHandleState Error!!! Can Not Find Interact With entityId {result}, GM Failed!!!!");
			return false;
		}
		Entity entity = world.GetEntity((uint)result);
		InteractNetDataComponent component = entity.GetComponent<InteractNetDataComponent>();
		if (component == null)
		{
			Log.Error($"[FlowLog][交互物Log]ChangeInteractHandleState Error!!! Can Not Find Interact With entityId {result}, GM Failed!!!!");
			return false;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
		if (combatActor == null)
		{
			Log.Error($"[FlowLog][交互物Log]ChangeInteractHandleState Error!!! Can Not Find Interact With entityId {result}, GM Failed!!!!");
			return false;
		}
		combatActor.ChangeHandleState(result2, world.CommandFrameTime);
		return true;
	}
}
