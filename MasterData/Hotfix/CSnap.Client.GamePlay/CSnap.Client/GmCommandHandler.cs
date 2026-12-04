using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CSnap.Client;

public class GmCommandHandler : GmCommandHandlerBase, IGMCommandHandler
{
	private readonly Dictionary<string, Func<Entity, List<string>, bool>> _commandHandlers;

	public GmCommandHandler(World world)
		: base(world)
	{
		_commandHandlers = new Dictionary<string, Func<Entity, List<string>, bool>>();
		RegisterCommands();
	}

	private void RegisterCommands()
	{
		_commandHandlers.Clear();
		foreach (GMConfig data in world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGMConfig.DataList)
		{
			MethodInfo methodInfo = GetType().GetMethod(data.Handler, BindingFlags.Instance | BindingFlags.NonPublic);
			if (methodInfo == null)
			{
				methodInfo = GetType().BaseType?.GetMethod(data.Handler, BindingFlags.Instance | BindingFlags.NonPublic);
			}
			if (methodInfo != null)
			{
				Func<Entity, List<string>, bool> value = (Func<Entity, List<string>, bool>)Delegate.CreateDelegate(typeof(Func<Entity, List<string>, bool>), this, methodInfo);
				_commandHandlers.TryAdd(data.Handler.ToLower(CultureInfo.InvariantCulture), value);
			}
		}
	}

	public bool HandleCommand(Entity entity, string commandName, ref List<string> paramList)
	{
		if (_commandHandlers.TryGetValue(commandName.ToLower(CultureInfo.InvariantCulture), out var value))
		{
			return value(entity, paramList);
		}
		return false;
	}

	private bool ReloadLuaAI(Entity entity, List<string> paramList)
	{
		return true;
	}

	private bool SwitchRole(Entity entity, List<string> paramList)
	{
		uint result = 0u;
		if (paramList.Count == 0 || !uint.TryParse(paramList.get_Item(0), out result))
		{
			return false;
		}
		if (entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor is CombatActorPlayer combatActorPlayer)
		{
			combatActorPlayer.PrepareRoleInfo(result);
			combatActorPlayer.ServerProcessSwitchRolePawn(result);
		}
		return true;
	}

	private bool SwitchPOIEvent(Entity entity, List<string> paramList)
	{
		if (paramList.Count == 0 || !uint.TryParse(paramList.get_Item(0), out var result))
		{
			return false;
		}
		GameFaceDataComponent gameFaceDataComponent = world?.GetSingletonComponent<GameFaceDataComponent>();
		if (gameFaceDataComponent == null)
		{
			return false;
		}
		if (result != 0 && result != gameFaceDataComponent.Net_BattleMapID)
		{
			_ = gameFaceDataComponent.Net_BattleMapID;
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(5501u, result);
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(5501u, result, 0u, false);
		}
		return true;
	}

	private bool SwitchPOIEvent_V2(Entity entity, List<string> paramList)
	{
		if (paramList.Count == 0 || !uint.TryParse(paramList.get_Item(0), out var result))
		{
			return false;
		}
		GameFaceDataComponent gameFaceDataComponent = world?.GetSingletonComponent<GameFaceDataComponent>();
		if (gameFaceDataComponent == null)
		{
			return false;
		}
		if (result != 0 && result != gameFaceDataComponent.Net_BattleMapID)
		{
			_ = gameFaceDataComponent.Net_BattleMapID;
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(5501u, result, 0u, false);
		}
		return true;
	}

	private bool SingleDeathDontEndTheBattle(Entity playerEntity, List<string> paramList)
	{
		bool flag = paramList.Count > 0;
		(world?.GetSingletonComponent<GameStateComponent>()).SingleDeathDontEndTheBattle = flag;
		return flag;
	}

	private bool SetResurrectionCoin(Entity playerEntity, List<string> paramList)
	{
		uint num = 15u;
		if (paramList.Count > 0 && int.TryParse(paramList.get_Item(0), out var result))
		{
			ItemsBagComponent component = playerEntity.GetComponent<ItemsBagComponent, Game>();
			VersionList<ItemData> itemsBag = component.ItemsBag;
			int num2 = -1;
			for (int i = 0; i < itemsBag.Count; i++)
			{
				if (itemsBag.get_Item(i)._itemId == num)
				{
					num2 = i;
				}
			}
			if (num2 < 0)
			{
				return false;
			}
			ItemData value = component.ItemsBag.get_Item(num2);
			value._num = result;
			component.ItemsBag.set_Item(num2, value);
			ActorRemoteEvent_ItemBagNotify actorRemoteEvent_ItemBagNotify = new ActorRemoteEvent_ItemBagNotify();
			actorRemoteEvent_ItemBagNotify.ItemDatas.Add(new ItemData(num, value._num));
			Entity entity = world?.GetEntity(playerEntity.GetComponent<PlayerCurrentRoleComponent>().CurrentRoleEntityId);
			entity.GetComponent<ActorEventComponent>().AddActorRemoteEvent(world, entity, actorRemoteEvent_ItemBagNotify);
		}
		return true;
	}

	private bool RespawnLocalEntity(Entity playerEntity, List<string> paramList)
	{
		PlayerCurrentRoleComponent component = playerEntity.GetComponent<PlayerCurrentRoleComponent>();
		if (component == null)
		{
			return false;
		}
		uint currentRoleEntityId = component.CurrentRoleEntityId;
		Entity entity = world.GetEntity(currentRoleEntityId);
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
		if (curModeConfigData == null)
		{
			return false;
		}
		return PawnUtil.AutoRespawnHandler(world, entity, ERespawnType.InPosition, 0f, curModeConfigData.DeathCameraSeconds, curModeConfigData.InvincibleBuffId, curModeConfigData.SpawnSkillGroupID);
	}

	private bool DropTest(Entity playerEntity, List<string> paramList)
	{
		if (LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_DropItem>(world, EModuleCfgType.Drop) != null)
		{
			List<int> list = new List<int>();
			string[] array = paramList.get_Item(0).Split(",");
			if (!int.TryParse(array[0], out var _))
			{
				return false;
			}
			if (int.TryParse(array[1], out var result2) && result2 > 0)
			{
				for (int i = 0; i < result2; i++)
				{
				}
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (int item in list)
			{
				if (dictionary.TryGetValue(item, out var _))
				{
					dictionary.get_Item(item)++;
				}
				else
				{
					dictionary.Add(item, 1);
				}
			}
			string text = "打印最终掉落列表:\n";
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				text += $"道具:{item2.Key}, 数量:{item2.Value}\n";
			}
		}
		return true;
	}
}
