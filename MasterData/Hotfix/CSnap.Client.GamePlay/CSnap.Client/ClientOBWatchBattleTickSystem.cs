#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientOBWatchBattleTickSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	private uint targetRoleEntityID;

	private uint targetPlayerEntityID;

	private List<uint> playerList;

	public override bool ExecuteInOBMode => true;

	public ClientOBWatchBattleTickSystem()
		: base((IMatcher)Matcher.AllOfTags(4))
	{
	}

	public void Initialize()
	{
		World world = GetWorld();
		if (world.IsOBMode)
		{
			if (InitPlayerList(world))
			{
				TrySwitchOBCameraOwner(world);
			}
			else
			{
				Log.Error("[ClientOBWatchBattleSystem]:初始化OB观战对象不存在 ");
			}
		}
	}

	private void TrySwitchOBCameraOwner(World world)
	{
		Entity entity = world.GetEntity(targetPlayerEntityID);
		if (entity != null)
		{
			Entity currentRoleEntity = PawnUtil.GetCurrentRoleEntity(world, entity);
			targetRoleEntityID = currentRoleEntity.ID;
			CameraUtil.SetCameraOwnerEntity(world, targetRoleEntityID);
		}
	}

	private bool InitPlayerList(World world)
	{
		playerList = CollectionPool<List<uint>, uint>.Get();
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
			.GetEntities();
		foreach (Entity item in entities)
		{
			list.Add(item);
		}
		if (list.Count > 0)
		{
			for (int j = 0; j < list.Count; j++)
			{
				playerList.Add(list.get_Item(j).ID);
				list.get_Item(j).GetComponent<PlayerPropertyAvartarComponent, Game>();
			}
			targetPlayerEntityID = playerList.get_Item(0);
		}
		CollectionPool<List<Entity>, Entity>.Release(list);
		return targetPlayerEntityID != 0;
	}

	public override void Execute()
	{
		World world = GetWorld();
		if (!world.IsOBMode)
		{
			return;
		}
		if (targetPlayerEntityID == 0)
		{
			if (InitPlayerList(world))
			{
				TrySwitchOBCameraOwner(world);
			}
			else
			{
				Log.Error("[ClientOBWatchBattleSystem]:连续初始化OB观战对象不存在 ");
			}
		}
		else if (targetRoleEntityID == 0)
		{
			TrySwitchOBCameraOwner(world);
			if (targetRoleEntityID == 0)
			{
				Log.Error($"[ClientOBWatchBattleSystem]:连续初始化OB观战对象不存在,{targetPlayerEntityID} Player不存在Role ");
			}
		}
		base.Execute();
	}
}
