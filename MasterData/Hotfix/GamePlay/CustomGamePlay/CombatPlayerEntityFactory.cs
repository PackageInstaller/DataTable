#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class CombatPlayerEntityFactory : BasePlayerPawnFactory
{
	private InitializationResult initSpawnResult;

	public CombatPlayerEntityFactory()
	{
		SpawnParametersType = typeof(CombatPlayerSpawnParameters);
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		InitCombatActorPlayerComponent(world, entity);
		InitInputRequestComponent(world, entity);
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
		entity.AddComponent(0, (PlayerPropertyAvartarComponent comp) =>
		{
			comp.PlayerIndex = initSpawnResult.PlayerIndex;
			comp.GroupId = initSpawnResult.GroupId;
			comp.PlayerName = ((!string.IsNullOrEmpty(initSpawnResult.PlayerName)) ? RoleUtil.ClientDisplayUserName(initSpawnResult.PlayerName) : ("Player" + entity.GetComponent<PlayerIdComponent, Game>().PlayerId));
			for (int i = 0; i < initSpawnResult.RoleInfos.Count; i++)
			{
				comp.m_RoleIDs.Add(initSpawnResult.RoleInfos.get_Item(i).RoleId);
			}
			if (m_SpawnParameter is CombatPlayerSpawnParameters combatPlayerSpawnParameters2)
			{
				comp.IsVip = combatPlayerSpawnParameters2.IsVip;
				comp.NameplateId = combatPlayerSpawnParameters2.NameplateId;
				comp.AFKCheck = combatPlayerSpawnParameters2.AFKCheck;
				Log.Publish($"[CombatPlayerEntityFactory] player entity = {entity.ID}, AFKCheck = {combatPlayerSpawnParameters2.AFKCheck}, IsAI = {combatPlayerSpawnParameters2.IsAIPlayer}");
			}
		});
		entity.AddComponent<ActorEventComponent>(1);
		entity.Add<BlipPropertScouterComponent, Game>(1, (BlipPropertScouterComponent com) =>
		{
			com.SpottedFlag = 0;
		});
		entity.AddComponent<PlayerRoleComponent, Game>(1);
		entity.AddComponent<PlayerCurrentRoleComponent, Game>(1);
		entity.AddComponent<PlayerRescueComponent, Game>(1);
		entity.AddComponent<PlayerCurrencyComponent, Game>(1);
		entity.AddComponent<PlayerBDDataComponent, Game>(1);
		entity.AddComponent<PlayerStoreComponent, Game>(1);
		entity.AddComponent<PlayerKillStreakComponent, Game>(1);
		entity.AddComponent<PlayerGameStatisticDataComponent, Game>(1);
		if (m_SpawnParameter is CombatPlayerSpawnParameters combatPlayerSpawnParameters)
		{
			OnInitBackPack_Authority(world, entity, combatPlayerSpawnParameters);
			if (combatPlayerSpawnParameters.IsPreCreatePlayer)
			{
				entity.AddTag(11);
			}
		}
	}

	private static void OnInitBackPack_Authority(World world, Entity entity, CombatPlayerSpawnParameters spawnParameter)
	{
		entity.AddComponent<PlayerBackPackComponent, Game>(1, (PlayerBackPackComponent comp) =>
		{
			Dictionary<int, int> dictionary = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
			foreach (KeyValuePair<uint, uint> item in spawnParameter.EquipBags.ItemBag)
			{
				int key = (int)item.Key;
				if (dictionary.ContainsKey(key))
				{
					dictionary[key] += (int)item.Value;
				}
				else
				{
					dictionary[key] = (int)item.Value;
				}
			}
			foreach (KeyValuePair<int, int> startRe in GameConfigManager.GetCurModeConfigData(world).StartRes)
			{
				int key2 = startRe.Key;
				if (dictionary.ContainsKey(key2))
				{
					dictionary[key2] += startRe.Value;
				}
				else
				{
					dictionary[key2] = startRe.Value;
				}
			}
			Dictionary<int, int> recordItemDic = LevelUtils.GetRecordItemDic(world, entity);
			if (recordItemDic != null)
			{
				foreach (KeyValuePair<int, int> item2 in recordItemDic)
				{
					int key3 = item2.Key;
					if (dictionary.ContainsKey(key3))
					{
						dictionary[key3] += item2.Value;
					}
					else
					{
						dictionary[key3] = item2.Value;
					}
				}
			}
			if (world.IsRunningDedicatedServer() || world.IsStandalone)
			{
				entity.GetComponent<PlayerGameStatisticDataComponent, Game>().OnInit();
			}
			foreach (KeyValuePair<int, int> item3 in dictionary)
			{
				int key4 = item3.Key;
				comp.BackPackItemInfos.Add(new FBackPackItemInfo
				{
					Id = key4,
					Num = item3.Value,
					TakeOut = BackPackUtils.CheckItemTakeOut(world, key4)
				});
				if ((world.IsRunningDedicatedServer() || world.IsStandalone) && key4 == PawnUtil.GetCurrencyID(world))
				{
					PlayerGameStatisticDataComponent component = entity.GetComponent<PlayerGameStatisticDataComponent, Game>();
					if (component != null)
					{
						component.StatisList.get_Item(1) += item3.Value;
						entity.ModifyComponent<PlayerGameStatisticDataComponent, Game>(1);
					}
				}
			}
			CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dictionary);
		});
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		CombatPlayerSpawnParameters combatPlayerSpawnParameters = m_SpawnParameter as CombatPlayerSpawnParameters;
		if (world.IsStandalone && !combatPlayerSpawnParameters.IsAIPlayer)
		{
			entity.AddTag(5);
		}
		if (entity.HasComponent<BotTagComponent, Game>())
		{
			entity.AddTag(35);
		}
		if (world.IsStandalone && !entity.HasTag(35))
		{
			entity.AddTag(1);
		}
		if (!entity.HasTag(1) && !world.IsStandalone)
		{
			return;
		}
		if (!entity.HasTag(1))
		{
			if (world.IsStandalone && !entity.HasTag(35))
			{
				entity.AddTag(1);
			}
			return;
		}
		world.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId = entity.ID;
		world.GetSingletonEntity().ModifyComponent<FastToolComponent>(1);
		entity.AddComponent<LocalPlayerRevengeTargetComponent, Game>(1);
		if (world.IsStandalone)
		{
			entity.AddComponent<StandalonePlayerDataComponent>(1);
		}
	}

	protected override void OnInitComponent_OnlyServer(World world, Entity entity)
	{
		base.OnInitComponent_OnlyServer(world, entity);
		entity.RemoveTag(6);
		initSpawnResult = InitSpawnParameterResult(world, entity);
		entity.AddComponent<BlipComponent, Game>(1, (BlipComponent com) =>
		{
			com.blipype = BlipType.Player;
		});
		entity.AddComponent<PlayerRoleConfigComponent, Game>(0, (PlayerRoleConfigComponent com) =>
		{
			com.RoleDatas.AddRange(initSpawnResult.RoleInfos);
			com.initRoleIndex = initSpawnResult.InitRoleIndex;
		});
		if ((m_SpawnParameter as CombatPlayerSpawnParameters).IsAIPlayer)
		{
			entity.AddTag(9);
			entity.AddTag(35);
			InitComponent_Bot(world, entity);
		}
	}

	private void InitCombatActorPlayerComponent(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.GetComponent<BaseCombatActorComponent>();
		if (baseCombatActorComponent == null)
		{
			baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent>(1);
		}
		entity.AddComponent<PlayerCombatComponent, Game>(1, (PlayerCombatComponent component) =>
		{
			component.PlayerCombatState = EPlayerCombatState.OutOfCombat;
		});
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorPlayer(world, entity);
		}
	}

	protected void InitComponent_Bot(World world, Entity entity)
	{
		entity.AddComponent<BotTagComponent, Game>(1);
	}

	private InitializationResult InitSpawnParameterResult(World world, Entity entity)
	{
		InitializationResult result = new InitializationResult
		{
			PlayerName = string.Empty,
			PlayerRoleId = 0u,
			RoleInfos = new VersionList<RoleInfo>(),
			PlayerIndex = 0u,
			GroupId = 0u,
			InitRoleIndex = 0
		};
		InitializeForNormalMode(world, entity, ref result);
		return result;
	}

	private void InitInputRequestComponent(World world, Entity entity)
	{
		entity.AddComponent<PlayerInputComponent>(1);
	}

	private void InitializeForNormalMode(World world, Entity entity, ref InitializationResult result)
	{
		if (m_SpawnParameter is CombatPlayerSpawnParameters combatPlayerSpawnParameters)
		{
			result.PlayerIndex = combatPlayerSpawnParameters.PlayerIndex;
			result.GroupId = combatPlayerSpawnParameters.GroupId;
			result.PlayerName = combatPlayerSpawnParameters.PlayerName;
			int mainRoleIndex = combatPlayerSpawnParameters.MainRoleIndex;
			for (int i = 0; i < combatPlayerSpawnParameters.RoleDatas.Count; i++)
			{
				RoleInfo item = combatPlayerSpawnParameters.RoleDatas.get_Item(i);
				result.RoleInfos.Add(item);
			}
			result.PlayerRoleId = combatPlayerSpawnParameters.RoleDatas.get_Item(mainRoleIndex).RoleId;
			result.InitRoleIndex = mainRoleIndex;
		}
	}
}
