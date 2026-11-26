using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class MultiNestExternalData : MultiTeamExternalData
{
	private NestCoopEndSettlement m_endSettlement = new NestCoopEndSettlement();

	private Dictionary<ulong, NestCoopPetDuelData> m_Data = new Dictionary<ulong, NestCoopPetDuelData>();

	private Dictionary<ulong, NestSettlementEndData> m_EndData = new Dictionary<ulong, NestSettlementEndData>();

	private ulong m_MvpPlayerId;

	private int m_useTime;

	private bool m_isMultiTeam = true;

	private Dictionary<ECatchType, string> m_tmp_data = new Dictionary<ECatchType, string>();

	public MultiNestExternalData(EMultiTeamType teamType)
		: base(teamType)
	{
	}

	public MultiNestExternalData()
	{
	}

	public override void Dispose()
	{
		m_endSettlement.Dispose();
		RemoveAll();
	}

	public void UpdateSingleEndData(ulong player, ECatchType type, bool isNpc, PetData petData)
	{
		InitDesc();
		if (!m_EndData.ContainsKey(player))
		{
			NestSettlementEndData nestSettlementEndData = ClassManager.Get<NestSettlementEndData>();
			nestSettlementEndData.PlayerId = player;
			m_EndData.Add(player, nestSettlementEndData);
		}
		m_EndData.get_Item(player).CatchType = type;
		m_EndData.get_Item(player).IsNpc = isNpc;
		m_EndData.get_Item(player).petData = petData;
		m_EndData.get_Item(player).IsSetData = true;
		VarList varList = VarList.Get() < player < (type == ECatchType.Catch) < isNpc;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnNestCoopStarLinkResult, varList);
	}

	public void CreateEndData(ulong playerId, bool isNpc = false)
	{
		if (!m_EndData.ContainsKey(playerId))
		{
			NestSettlementEndData nestSettlementEndData = ClassManager.Get<NestSettlementEndData>();
			nestSettlementEndData.PlayerId = playerId;
			m_EndData.TryAdd(playerId, nestSettlementEndData);
		}
		TeamType = EMultiTeamType.MultiNest;
		InitDesc();
	}

	public void UpdatePetDuel(List<MatchTeamMemberData> playerData)
	{
		foreach (MatchTeamMemberData playerDatum in playerData)
		{
			if (playerDatum.petGroup != null)
			{
				InternalUpdateSinglePetDuel(playerDatum.pid, (int)playerDatum.petGroup.heroId, playerDatum.petGroup.petInfos, playerDatum.petGroup.skills);
			}
		}
	}

	public void UpdateSinglePetDuel(ulong playerId, int HeroId, List<TeamMemberPetDuel> petInfos, List<UnitSkillInfo> skills)
	{
		InternalUpdateSinglePetDuel(playerId, HeroId, petInfos, skills);
	}

	public bool TryGetPetDuelData(ulong pid, ref NestCoopPetDuelData data)
	{
		data.OnReset();
		bool result = false;
		if (m_Data.ContainsKey(pid))
		{
			result = true;
			data.HeroId = m_Data.get_Item(pid).HeroId;
			data.PetList = new List<NestCoopPetData>();
			foreach (NestCoopPetData pet in m_Data.get_Item(pid).PetList)
			{
				NestCoopPetData nestCoopPetData = ClassManager.Get<NestCoopPetData>();
				nestCoopPetData.Id = pet.Id;
				nestCoopPetData.Level = pet.Level;
				nestCoopPetData.Special = pet.Special;
				data.PetList.Add(nestCoopPetData);
			}
			data.SkillList.Clear();
			foreach (int skill in m_Data.get_Item(pid).SkillList)
			{
				data.SkillList.Add(skill);
			}
		}
		return result;
	}

	public void UpdateEndSettlement(SCTeamPlayerSettlementInfo settlement)
	{
		if (settlement == null)
		{
			return;
		}
		m_MvpPlayerId = settlement.mvpPlayerId;
		m_useTime = (int)settlement.passTime;
		if (settlement.infoes == null)
		{
			return;
		}
		foreach (TeamPlayerSettlementItemInfo info in settlement.infoes)
		{
			if (!m_EndData.ContainsKey(info.playerId))
			{
				NestSettlementEndData value = ClassManager.Get<NestSettlementEndData>();
				m_EndData.TryAdd(info.playerId, value);
			}
			NestSettlementEndData nestSettlementEndData = m_EndData.get_Item((ulong)info.playerId);
			nestSettlementEndData.PlayerId = info.playerId;
			nestSettlementEndData.Score = (int)info.score;
			nestSettlementEndData.TeamScore = (int)info.teamScore;
			nestSettlementEndData.IsNpc = true;
			nestSettlementEndData.CurrentData = (int)info.curCurrency;
			nestSettlementEndData.MvpPlayerId = m_MvpPlayerId;
			if (info.passRewards != null)
			{
				ProtoItemToItem(info.passRewards.rewards, ref nestSettlementEndData.PassRewards);
			}
			if (info.captainRewards != null)
			{
				ProtoItemToItem(info.captainRewards.rewards, ref nestSettlementEndData.CaptainRewards);
			}
			if (info.mvpRewards != null)
			{
				ProtoItemToItem(info.mvpRewards.rewards, ref nestSettlementEndData.MvpRewards);
			}
			if (info.extRewards != null)
			{
				DataUtil.ParseRewardConfig(info.extRewards.rewards, needSort: true);
				ProtoItemToItem(info.extRewards.rewards, ref nestSettlementEndData.ExtraRewards);
			}
		}
	}

	public bool TryGetEndSettlement(ulong pid, ref NestSettlementEndData data)
	{
		if (m_EndData.TryGetValue(pid, out var value))
		{
			data.OnReset();
			data.CopyFrom(value);
			return true;
		}
		return false;
	}

	public ulong GetMvpPlayerId()
	{
		return m_MvpPlayerId;
	}

	public void SetupPetDuel(NestCoopEndSettlementType type, Action action = null)
	{
		if (type == NestCoopEndSettlementType.Success)
		{
			NestSettlementData nestSettlementData = CreateUISuccessData();
			if (nestSettlementData != null)
			{
				m_endSettlement.InitUIEndSettlementData(nestSettlementData);
			}
			else
			{
				MJLog.LogError("CreateUISuccessData is null", ELogModule.MultiTeam);
			}
		}
		m_endSettlement.StartSettlement(type, action);
	}

	public void SetPetCatchingState()
	{
		foreach (KeyValuePair<ulong, NestSettlementEndData> endDatum in m_EndData)
		{
			if (!endDatum.Value.IsSetData)
			{
				endDatum.Value.CatchType = ECatchType.Catching;
			}
		}
	}

	public void UpdateCatchBuffData(ulong playerId, bool isAdd, ulong buffGuid = 0uL)
	{
		if (m_Data.TryGetValue(playerId, out var value))
		{
			if (isAdd)
			{
				value.SetCatchBuffData(buffGuid);
				VarList varList = VarList.Get() < playerId < value: true;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnNestCoopStarLinkBuffChange, varList);
			}
			else if (value.catchBuffGuid == buffGuid)
			{
				value.SetCatchBuffData(0uL);
				VarList varList2 = VarList.Get() < playerId < value: false;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnNestCoopStarLinkBuffChange, varList2);
			}
		}
	}

	public void RemoveSingle(ulong pid)
	{
		if (m_Data.TryGetValue(pid, out var value))
		{
			value.OnReset();
		}
		if (m_EndData.TryGetValue(pid, out var value2))
		{
			value2.OnReset();
		}
	}

	public void RemoveAll()
	{
		foreach (NestCoopPetDuelData value in m_Data.Values)
		{
			value.OnReset();
		}
		m_Data.Clear();
		foreach (NestSettlementEndData value2 in m_EndData.Values)
		{
			value2.OnReset();
		}
		m_EndData.Clear();
	}

	public bool GetIsMultiTeam()
	{
		return m_isMultiTeam;
	}

	private void InitDesc()
	{
		if (!m_tmp_data.ContainsKey(ECatchType.Catch))
		{
			string value = TDWordsTable.GetData("nestcoop_getkibo_text_1").words.value;
			m_tmp_data.Add(ECatchType.Catch, value);
		}
		if (!m_tmp_data.ContainsKey(ECatchType.Catching))
		{
			string value2 = TDWordsTable.GetData("nestcoop_getkibo_text_1").words.value;
			m_tmp_data.Add(ECatchType.Catching, value2);
		}
		if (!m_tmp_data.ContainsKey(ECatchType.NoCatch))
		{
			string value3 = TDWordsTable.GetData("nestcoop_getkibo_text_2").words.value;
			m_tmp_data.Add(ECatchType.NoCatch, value3);
		}
		if (!m_tmp_data.ContainsKey(ECatchType.Fail))
		{
			string value4 = TDWordsTable.GetData("nestcoop_getkibo_text_2").words.value;
			m_tmp_data.Add(ECatchType.Fail, value4);
		}
	}

	private void DisposeCallback()
	{
		Dispose();
	}

	private void ProtoItemToItem(List<Protocal.Cs.CommonItem> protoItems, ref List<Lens.Gameplay.UI.CommonItem> localItems)
	{
		localItems.Clear();
		if (protoItems == null)
		{
			return;
		}
		foreach (Protocal.Cs.CommonItem protoItem in protoItems)
		{
			localItems.Add(new Lens.Gameplay.UI.CommonItem
			{
				itemId = protoItem.itemid,
				itemNum = protoItem.itemnum,
				itemType = protoItem.itemtype,
				guid = protoItem.guid
			});
		}
	}

	private NestSettlementData CreateUISuccessData()
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		NestSettlementEndData data = ClassManager.Get<NestSettlementEndData>();
		if (!TryGetEndSettlement(myPlayerId, ref data))
		{
			data.OnReset();
			return null;
		}
		NestSettlementData nestSettlementData = ClassManager.Get<NestSettlementData>();
		List<int> list = TDGameTable.GetData("NESTCOOP_CURRENY").listVal.ToList();
		if (list != null && list.Count >= 2)
		{
			nestSettlementData.MaxLimit = list.get_Item(1);
		}
		list.Clear();
		AzurWorld.KiboDuelSystemMgr.GetNestNpcInfoByPos(2, out var npcId, out var _);
		AzurWorld.KiboDuelSystemMgr.GetNestNpcInfoByPos(3, out var npcId2, out var _);
		if (npcId != 0 && npcId2 != 0)
		{
			nestSettlementData.IsMulti = false;
		}
		else
		{
			nestSettlementData.IsMulti = true;
		}
		nestSettlementData.UseTime = m_useTime;
		nestSettlementData.CommonCoinReward = (int)((data.PassRewards.Count > 0) ? data.PassRewards.get_Item(0).itemNum : 0);
		nestSettlementData.LeaderCoinReward = (int)((data.CaptainRewards.Count > 0) ? data.CaptainRewards.get_Item(0).itemNum : 0);
		nestSettlementData.MvpCoinReward = (int)((data.MvpRewards.Count > 0) ? data.MvpRewards.get_Item(0).itemNum : 0);
		nestSettlementData.EntrustRewards.AddRange(data.ExtraRewards);
		nestSettlementData.PlayerData = new List<NestSettlementPlayerData>();
		nestSettlementData.EndAction = Dispose;
		nestSettlementData.MvpPlayerId = data.MvpPlayerId;
		for (int i = 0; i < 3; i++)
		{
			KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
			MatchTeamMemberData matchTeamMemberData = null;
			if (store != null)
			{
				matchTeamMemberData = store.GetNestTeamMemberData(i + 1);
			}
			int key = i + 1;
			if (StoreManager.GetStore<KiBoDuelStore>().posToNestTeamMemberData.TryGetValue(key, out var value))
			{
				NestSettlementPlayerData item = new NestSettlementPlayerData
				{
					IsSelf = (value.pid == AzurWorld.playerMgr.myPlayerId),
					PlayerId = value.pid,
					Name = value.name
				};
				if (m_tmp_data.TryGetValue(ECatchType.Fail, out var value2))
				{
					item.States = value2;
				}
				if (m_EndData.TryGetValue(matchTeamMemberData.pid, out var _))
				{
					item.petData = m_EndData.get_Item((ulong)matchTeamMemberData.pid)?.petData;
				}
				else
				{
					item.petData = null;
				}
				if (m_EndData.get_Item((ulong)matchTeamMemberData.pid) != null)
				{
					item.catchType = m_EndData.get_Item((ulong)matchTeamMemberData.pid).CatchType;
				}
				item.isNpc = false;
				nestSettlementData.PlayerData.Add(item);
				if (matchTeamMemberData.pid == AzurWorld.playerMgr.myPlayerId)
				{
					nestSettlementData.CurrentLimit = m_EndData.get_Item((ulong)matchTeamMemberData.pid).CurrentData;
				}
			}
			else if (!nestSettlementData.IsMulti)
			{
				int num = ((i == 1) ? npcId : npcId2);
				string name = string.Empty;
				TDNestcoopNpc data2 = TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>.GetData(num);
				if (data2 != null)
				{
					name = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data2.heroID).name.value;
				}
				NestSettlementPlayerData item2 = new NestSettlementPlayerData
				{
					IsSelf = false,
					PlayerId = (ulong)num,
					Name = name
				};
				if (m_tmp_data.TryGetValue(m_EndData.get_Item((ulong)num).CatchType, out var value4))
				{
					item2.States = value4;
				}
				item2.petData = m_EndData.get_Item((ulong)num).petData;
				item2.isNpc = true;
				item2.catchType = m_EndData.get_Item((ulong)num).CatchType;
				nestSettlementData.PlayerData.Add(item2);
			}
			if (store != null)
			{
			}
		}
		return nestSettlementData;
	}

	private void InternalUpdateSinglePetDuel(ulong playerId, int HeroId, List<TeamMemberPetDuel> petInfos, List<UnitSkillInfo> skills)
	{
		if (!m_Data.ContainsKey(playerId))
		{
			NestCoopPetDuelData value = ClassManager.Get<NestCoopPetDuelData>();
			m_Data.TryAdd(playerId, value);
		}
		NestCoopPetDuelData nestCoopPetDuelData = m_Data.get_Item(playerId);
		if (HeroId == 0)
		{
			HeroId = ((AzurWorld.playerMgr.myPlayerData.baseInfoData.sex != EPlayerSexType.Male) ? TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID")) : TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_MALE")));
		}
		nestCoopPetDuelData.HeroId = HeroId;
		nestCoopPetDuelData.SkillList.Clear();
		foreach (UnitSkillInfo skill in skills)
		{
			nestCoopPetDuelData.SkillList.Add((int)skill.skillId);
		}
		nestCoopPetDuelData.PetList.Clear();
		foreach (TeamMemberPetDuel petInfo in petInfos)
		{
			NestCoopPetData nestCoopPetData = ClassManager.Get<NestCoopPetData>();
			nestCoopPetData.Id = petInfo.id;
			nestCoopPetData.Level = (int)petInfo.level;
			nestCoopPetData.Special = (int)petInfo.speccial;
			nestCoopPetDuelData.PetList.Add(nestCoopPetData);
		}
	}

	public void SyncSettlements()
	{
	}
}
