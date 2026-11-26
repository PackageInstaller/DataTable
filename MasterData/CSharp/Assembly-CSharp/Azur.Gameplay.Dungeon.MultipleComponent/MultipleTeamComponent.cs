using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.World.Service;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.TeamMatch.Material;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleTeamComponent : IDungeonComponent, IClass
{
	private struct HeroData
	{
		public float hp;

		public float sp;
	}

	private struct TeamData
	{
		public List<ulong> heroId;

		public float hp;

		public float sp;

		public float damage;

		public float bossDamage;

		public float hpMax;

		public float spMax;

		public ulong currentHeroId;
	}

	private Dictionary<long, TeamData> m_TeamDict = new Dictionary<long, TeamData>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleTeamComponent;
	}

	public void Init(IDungeonComponentData data)
	{
	}

	public void Execute(IDungeonComponentData data)
	{
		InitTeamData();
		AddEvent();
	}

	public bool TryGetTeamMainControlUid(long playerId, out ulong heroUid)
	{
		heroUid = 0uL;
		if (m_TeamDict.TryGetValue(playerId, out var value))
		{
			heroUid = value.currentHeroId;
			return true;
		}
		return false;
	}

	private void InitTeamData()
	{
		List<long> value;
		using (AzurCollectionPool<List<long>, long>.Get(out value))
		{
			if (!PlayerUnitHelper.GetPlayerTeamHero(ref value))
			{
				return;
			}
			for (int i = 0; i < value.Count; i++)
			{
				PlayerUnit playerUnit = AzurWorld.playerMgr.GetPlayerUnit(value.get_Item(i));
				if (playerUnit != null)
				{
					TeamData value2 = default;
					PlayerInternalData internalData = PlayerHelper.GetInternalData(value.get_Item(i));
					ulong heroGuid = internalData.heroGuid;
					AzurWorld.service.entity.TryGetEntitySyncBlock(heroGuid, out var syncBlock);
					playerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerMainControlEntityIdRefresh, OnMainControlChange);
					HeroEntity heroEntity = EntityManager.GetAliveEntityByUUID(heroGuid)?.GetEntity<HeroEntity>();
					if (heroEntity != null)
					{
						value2.hpMax = heroEntity.data.aliveProperty.maxHp;
						value2.spMax = heroEntity.data.aliveProperty.maxSp;
					}
					value2.currentHeroId = heroGuid;
					value2.hp = syncBlock.hp;
					value2.sp = syncBlock.sp;
					value2.heroId = new List<ulong>();
					for (int j = 0; j < internalData.heroDatas.Count; j++)
					{
						value2.heroId.Add(internalData.heroDatas.get_Item(j).heroGuid);
					}
					m_TeamDict.set_Item(value.get_Item(i), value2);
					EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiDungeonTeamAttributeChange, VarList.Get() < value.get_Item(i) < value2.hp < value2.sp < 0 < value2.hpMax < value2.spMax < value2.bossDamage);
				}
			}
		}
	}

	private void AddEvent()
	{
		NetManager.AddListener(CSProtoIDType.SCProtoMultiCampaignPlayerDmgInfoSync, OnSyncDmgInfo);
		EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.OnEntityBasicInfoUpdate, OnDataChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerUnitCreateEvent, OnPlayerUnitCreateEvent);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerUnitDispose, OnPlayerUnitDispose);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
	}

	private void OnEntityAliveStateChange(EWorldEvent ev, VarList data)
	{
		IsAllDead();
	}

	private bool IsAllDead()
	{
		Dictionary<long, bool> dictionary = AzurCollectionPool<Dictionary<long, bool>, KeyValuePair<long, bool>>.Get();
		dictionary.Clear();
		if (AzurWorld.service.entity == null)
		{
			MJLog.LogError("AzurWorld.service.entity is null", ELogModule.Dungeon);
			return false;
		}
		foreach (KeyValuePair<long, TeamData> item in m_TeamDict)
		{
			for (int i = 0; i < item.Value.heroId.Count; i++)
			{
				if (AzurWorld.service.entity.TryGetEntitySyncBlock(item.Value.heroId.get_Item(i), out var syncBlock) && syncBlock.aliveState == AliveStateType.ASTOverHurt)
				{
					dictionary.set_Item(item.Key, true);
				}
			}
		}
		if (dictionary.Count >= m_TeamDict.Count)
		{
			dictionary.Clear();
			AzurCollectionPool<Dictionary<long, bool>, KeyValuePair<long, bool>>.Release(dictionary);
			return true;
		}
		dictionary.Clear();
		AzurCollectionPool<Dictionary<long, bool>, KeyValuePair<long, bool>>.Release(dictionary);
		return false;
	}

	private void OnSyncDmgInfo(int errorCode, object msgData)
	{
		if (errorCode != 0 || !(msgData is SCPlayerDmgInfoSync sCPlayerDmgInfoSync))
		{
			return;
		}
		if (IsNewTeamDungeon())
		{
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.AttributeDamageChange, VarList.Get() < msgData);
			return;
		}
		for (int i = 0; i < sCPlayerDmgInfoSync.infoes.Count; i++)
		{
			if (m_TeamDict.TryGetValue(sCPlayerDmgInfoSync.infoes.get_Item(i).playerId, out var value))
			{
				value.damage = sCPlayerDmgInfoSync.infoes.get_Item(i).sumDmg;
				value.bossDamage = sCPlayerDmgInfoSync.infoes.get_Item(i).bossDmg;
				m_TeamDict.set_Item((long)sCPlayerDmgInfoSync.infoes.get_Item(i).playerId, value);
				EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiDungeonTeamAttributeChange, VarList.Get() < (long)sCPlayerDmgInfoSync.infoes.get_Item(i).playerId < value.hp < value.sp < value.damage < value.hpMax < value.spMax < value.bossDamage);
			}
		}
	}

	private void RemoveEvent()
	{
		EventAdapter<EServiceEvent>.instance.Cancel(EServiceEvent.OnEntityBasicInfoUpdate, OnDataChange);
		NetManager.RemoveListener(CSProtoIDType.SCProtoMultiCampaignPlayerDmgInfoSync, OnSyncDmgInfo);
		foreach (KeyValuePair<long, TeamData> item in m_TeamDict)
		{
			AzurWorld.playerMgr.GetPlayerUnit(item.Key)?.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerMainControlEntityIdRefresh, OnMainControlChange);
		}
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerUnitCreateEvent, OnPlayerUnitCreateEvent);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerUnitDispose, OnPlayerUnitDispose);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
	}

	private void OnMainControlChange(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		if (!IsNewTeamDungeon() && m_TeamDict.TryGetValue(playerId, out var value))
		{
			PlayerInternalData internalData = PlayerHelper.GetInternalData(playerId);
			if (internalData.heroGuid != 0L)
			{
				value.currentHeroId = internalData.heroGuid;
			}
			if (AzurWorld.service.entity.TryGetEntitySyncBlock(value.currentHeroId, out var syncBlock))
			{
				value.hp = syncBlock.hp;
				value.sp = syncBlock.sp;
			}
			HeroEntity heroEntity = EntityManager.GetAliveEntityByUUID(value.currentHeroId)?.GetEntity<HeroEntity>();
			if (heroEntity != null)
			{
				value.hpMax = heroEntity.data.aliveProperty.maxHp;
				value.spMax = heroEntity.data.aliveProperty.maxSp;
			}
			m_TeamDict.set_Item(playerId, value);
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiDungeonTeamAttributeChange, VarList.Get() < playerId < value.hp < value.sp < value.damage < value.hpMax < value.spMax < value.bossDamage);
		}
	}

	private bool IsNewTeamDungeon()
	{
		if (AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetMatchType() == MatchType.TeamMatch)
		{
			return true;
		}
		return false;
	}

	private void OnDataChange(EServiceEvent id, VarList args)
	{
		if (IsNewTeamDungeon())
		{
			return;
		}
		ulong num = args.GetUlong(0);
		Dictionary<long, TeamData> dictionary = AzurCollectionPool<Dictionary<long, TeamData>, KeyValuePair<long, TeamData>>.Get();
		foreach (KeyValuePair<long, TeamData> item in m_TeamDict)
		{
			if (num != 0L && item.Value.currentHeroId == num)
			{
				TeamData value = item.Value;
				HeroEntity heroEntity = EntityManager.GetAliveEntityByUUID(num)?.GetEntity<HeroEntity>();
				if (heroEntity != null)
				{
					value.hpMax = heroEntity.data.aliveProperty.maxHp;
					value.spMax = heroEntity.data.aliveProperty.maxSp;
				}
				if (AzurWorld.service.entity.TryGetEntitySyncBlock(num, out var syncBlock))
				{
					value.hp = syncBlock.hp;
					value.sp = syncBlock.sp;
					dictionary.set_Item(item.Key, value);
					EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiDungeonTeamAttributeChange, VarList.Get() < item.Key < value.hp < value.sp < value.damage < value.hpMax < value.spMax < value.bossDamage);
				}
			}
		}
		foreach (KeyValuePair<long, TeamData> item2 in dictionary)
		{
			m_TeamDict.set_Item(item2.Key, item2.Value);
		}
		dictionary.Clear();
		AzurCollectionPool<Dictionary<long, TeamData>, KeyValuePair<long, TeamData>>.Release(dictionary);
	}

	private void OnPlayerUnitCreateEvent(EPlayerEvent id, VarList args)
	{
		uint num = args.GetUint(0);
		TeamData value = default;
		PlayerInternalData internalData = PlayerHelper.GetInternalData(num);
		ulong heroGuid = internalData.heroGuid;
		PlayerUnit playerUnit = AzurWorld.playerMgr.GetPlayerUnit(num);
		AzurWorld.service.entity.TryGetEntitySyncBlock(heroGuid, out var syncBlock);
		playerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerMainControlEntityIdRefresh, OnMainControlChange);
		value.currentHeroId = heroGuid;
		value.hp = syncBlock.hp;
		value.sp = syncBlock.sp;
		HeroEntity heroEntity = EntityManager.GetAliveEntityByUUID(heroGuid)?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			value.hpMax = heroEntity.data.aliveProperty.maxHp;
			value.spMax = heroEntity.data.aliveProperty.maxSp;
		}
		value.heroId = new List<ulong>();
		List<long> value2;
		using (AzurCollectionPool<List<long>, long>.Get(out value2))
		{
			if (PlayerUnitHelper.GetPlayerTeamHero(ref value2))
			{
				for (int i = 0; i < internalData.heroDatas.Count; i++)
				{
					value.heroId.Add(internalData.heroDatas.get_Item(i).heroGuid);
				}
			}
			m_TeamDict.set_Item((long)num, value);
		}
	}

	private void OnPlayerUnitDispose(EPlayerEvent id, VarList args)
	{
		uint num = args.GetUint(0);
		m_TeamDict.Remove(num);
	}

	public void Refresh(IDungeonComponentData data)
	{
		DungeonEnd();
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
		RemoveEvent();
		m_TeamDict.Clear();
	}

	private void DungeonEnd()
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		bool flag = true;
		if (m_TeamDict.TryGetValue(myPlayerId, out var value))
		{
			for (int i = 0; i < value.heroId.Count; i++)
			{
				if (value.heroId.get_Item(i) != 0L && AzurWorld.service.entity.TryGetEntitySyncBlock(value.heroId.get_Item(i), out var syncBlock) && syncBlock.aliveState == AliveStateType.ASTAlive)
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapPlayerRevive, null, OnReviveNetRespond);
		}
	}

	private void OnReviveNetRespond(int errCode, object netInfo)
	{
	}
}
