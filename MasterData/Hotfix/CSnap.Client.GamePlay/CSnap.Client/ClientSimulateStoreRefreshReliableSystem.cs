using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientSimulateStoreRefreshReliableSystem : ClientProcessReliableMsgBaseSystem<ReqStoreRefreshC2SReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(ReqStoreRefreshC2SReliableMsg requestMsg)
	{
		base.ProcessSingleReliableMsg(requestMsg);
		Entity entity = PawnUtil.LocalPlayerEntity(GetWorld());
		if (entity == null)
		{
			return true;
		}
		RefreshStoreInfo(entity.ID);
		return true;
	}

	private void RefreshStoreInfo(uint playerEntityId)
	{
		if (playerEntityId == 0)
		{
			return;
		}
		Entity entity = GetWorld().GetEntity(playerEntityId);
		if (entity == null)
		{
			return;
		}
		PlayerStoreComponent component = entity.GetComponent<PlayerStoreComponent, Game>();
		if (component != null)
		{
			GlobalStoreComponent singletonComponent = GetWorld().GetSingletonComponent<GlobalStoreComponent>();
			CheckRefreshTimes(GetWorld(), component);
			if (component.refresh_times > 0)
			{
				component.refresh_times--;
				CheckRefreshTimes(GetWorld(), component);
				DoRefresh(entity, component);
				StoreUtils.NotifyStoreChangeClient(GetWorld(), entity, component);
			}
			else if (BackPackUtils.GetItemNum(GetWorld(), entity, singletonComponent.CurrencyID) > singletonComponent.RefreshCost)
			{
				BackPackUtils.ChangeBackPackItemToEntity(GetWorld(), entity.ID, EBackPackItemType.Item, singletonComponent.CurrencyID, -singletonComponent.RefreshCost, EEnterBackPackWay.None);
				DoRefresh(entity, component, addExp: true);
				StoreUtils.NotifyStoreChangeClient(GetWorld(), entity, component);
			}
		}
	}

	private void DoRefresh(Entity playerEntity, PlayerStoreComponent playerStoreComp, bool addExp = false)
	{
		GlobalStoreComponent singletonComponent = GetWorld().GetSingletonComponent<GlobalStoreComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component != null)
		{
			StoreUtils.RefreshPlayerStore(GetWorld(), playerEntity, singletonComponent, playerStoreComp, component);
			if (addExp)
			{
				StoreUtils.ChangeStoreExpToEntity(GetWorld(), playerEntity, playerStoreComp, singletonComponent.Exp_Refresh);
			}
		}
	}

	public static void CheckRefreshTimes(World world, PlayerStoreComponent playerStoreComp)
	{
		GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
		if (playerStoreComp.refresh_times >= playerStoreComp.refresh_timesLimit)
		{
			return;
		}
		if (playerStoreComp.refresh_addFrame == 0)
		{
			playerStoreComp.refresh_addFrame = world.CommandFrame + (uint)(singletonComponent.RefreshInterval * world.CommandFrameRate);
		}
		else
		{
			if (playerStoreComp.refresh_addFrame >= world.CommandFrame)
			{
				return;
			}
			playerStoreComp.refresh_times++;
			if (playerStoreComp.refresh_times < playerStoreComp.refresh_timesLimit)
			{
				uint num = world.CommandFrame - playerStoreComp.refresh_addFrame;
				uint num2 = (uint)(singletonComponent.RefreshInterval * world.CommandFrameRate);
				uint num3 = num / num2;
				int num4 = math.min(playerStoreComp.refresh_times + (int)num3, playerStoreComp.refresh_timesLimit);
				int num5 = 1 + num4 - playerStoreComp.refresh_times;
				playerStoreComp.refresh_times = num4;
				if (playerStoreComp.refresh_times < playerStoreComp.refresh_timesLimit)
				{
					playerStoreComp.refresh_addFrame += (uint)((int)num2 * num5);
				}
				else
				{
					playerStoreComp.refresh_addFrame = 0u;
				}
			}
			else
			{
				playerStoreComp.refresh_addFrame = 0u;
			}
		}
	}

	public static void NotifyStoreChangeClient(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<StoreBatchRefreshS2CReliableMsg>.Index) is StoreBatchRefreshS2CReliableMsg storeBatchRefreshS2CReliableMsg)
		{
			storeBatchRefreshS2CReliableMsg.roleBDGoodsList.AddRange(playerStoreComp.roleBDGoodsList);
			storeBatchRefreshS2CReliableMsg.normalBDGoodsList.AddRange(playerStoreComp.normalBDGoodsList);
			storeBatchRefreshS2CReliableMsg.curRefreshTimes = playerStoreComp.curRefreshTimes;
			storeBatchRefreshS2CReliableMsg.refresh_times = playerStoreComp.refresh_times;
			storeBatchRefreshS2CReliableMsg.refresh_addFrame = playerStoreComp.refresh_addFrame;
			ReliableEventUtil.ServerSendReliableEvent(world, storeBatchRefreshS2CReliableMsg);
		}
	}
}
