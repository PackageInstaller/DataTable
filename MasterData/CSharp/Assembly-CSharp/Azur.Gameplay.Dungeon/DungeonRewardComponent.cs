using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Azur.Gameplay.Dungeon;

public class DungeonRewardComponent : IDungeonComponent, IClass
{
	private DungeonRewardStore m_RewardStore;

	private bool m_EventListened;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.DungeonReward;
	}

	public void Init(IDungeonComponentData data)
	{
		m_RewardStore = StoreManager.GetStore<DungeonRewardStore>();
		StartCollectData();
	}

	public void Execute(IDungeonComponentData data)
	{
		throw new NotImplementedException();
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
		CancelEventsListen();
		m_RewardStore.Clear();
	}

	public void StartCollectData()
	{
		m_RewardStore.Clear();
		ListenToEvents();
	}

	private void ListenToEvents()
	{
		if (!m_EventListened)
		{
			AzurWorld.DungeonMgr.ListenNetMsg(CSProtoIDType.CSProtoEntrustOverStarRewardSync, OnOverStarRewardsSync);
			AzurWorld.DungeonMgr.ListenNetMsg(CSProtoIDType.CSProtoRepeatEventFirstPassReward, OnRepeatEventFirstPassRewardSync);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonEntrustChestAcquire, OnDungeonEntrustChestSettle);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonEntrustExtraChestAcquire, OnDungeonEntrustExtraChestSettle);
			m_EventListened = true;
		}
	}

	private void CancelEventsListen()
	{
		if (m_EventListened)
		{
			AzurWorld.DungeonMgr.CancelNetMsg(CSProtoIDType.CSProtoEntrustOverStarRewardSync, OnOverStarRewardsSync);
			AzurWorld.DungeonMgr.CancelNetMsg(CSProtoIDType.CSProtoRepeatEventFirstPassReward, OnRepeatEventFirstPassRewardSync);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonEntrustChestAcquire, OnDungeonEntrustChestSettle);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonEntrustExtraChestAcquire, OnDungeonEntrustExtraChestSettle);
			m_EventListened = false;
		}
	}

	private void OnOverStarRewardsSync(int _, object obj)
	{
		if (obj is OverStarRewardSync overStarRewardSync)
		{
			m_RewardStore.HandleReceiveEntrustRewards(overStarRewardSync);
		}
	}

	private void OnDungeonEntrustChestSettle(EWorldEvent id, VarList args)
	{
		OnDungeonEntrustChestSettle(id, args, isExtra: false);
	}

	private void OnDungeonEntrustExtraChestSettle(EWorldEvent id, VarList args)
	{
		OnDungeonEntrustChestSettle(id, args, isExtra: true);
	}

	private void OnDungeonEntrustChestSettle(EWorldEvent id, VarList args, bool isExtra)
	{
		if (id != EWorldEvent.OnDungeonEntrustChestAcquire && id != EWorldEvent.OnDungeonEntrustExtraChestAcquire)
		{
			return;
		}
		int num = 0;
		for (object obj = args.GetObject(num); obj != null; obj = args.GetObject(num))
		{
			if (obj is Rewards rewards)
			{
				m_RewardStore.HandleReceiveReward(rewards, isExtra);
			}
			else if (obj is LuaTable luaRewards)
			{
				m_RewardStore.HandleReceiveLuaReward(luaRewards, isExtra);
			}
			else if (obj is List<Protocal.Cs.CommonItem> commonItems)
			{
				m_RewardStore.HandleReceiveRewards(commonItems, isExtra);
			}
			num++;
		}
	}

	private void OnRepeatEventFirstPassRewardSync(int _, object obj)
	{
		if (obj is RepeatEventFirstPassReward firstPassRewards)
		{
			m_RewardStore.HandleRepeatEventFirstPassRewards(firstPassRewards);
		}
	}
}
