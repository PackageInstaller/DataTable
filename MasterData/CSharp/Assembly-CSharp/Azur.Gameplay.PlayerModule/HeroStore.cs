using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class HeroStore : PlayerBaseData
{
	private Dictionary<int, List<int>> heroOwnedClothingDic;

	private ulong m_DefaultHeroGuid;

	public Dictionary<ulong, HeroData> heroDic { get; private set; }

	public Dictionary<int, ulong> heroConfigId2Guid { get; private set; }

	public Dictionary<uint, HeroCharData> heroCharDataDic { get; private set; }

	public void SyncHeroAttrInfo(HeroAttrInfo heroInfo)
	{
		if (heroInfo != null)
		{
			int heroConfId = (int)heroInfo.heroConfId;
			ulong heroGuid = heroInfo.heroGuid;
			HeroData heroData = CheckHeroData(heroGuid, heroConfId);
			heroData.Populate(heroInfo);
			AzurWorld.heroMgr.Dispatch(EHeroEvent.ESyncHeroAttrData, VarList.Get() < heroData);
			if (heroData.configId == 0 || heroData.configId == heroConfId || heroData.serverConfigId == heroConfId)
			{
				SyncHeroDataToEntity(heroData);
			}
		}
	}

	public void SyncHeroBattleInfo(ObjBattleInfo heroInfo)
	{
		if (heroInfo != null)
		{
			_ = heroInfo.uuid;
			AzurWorld.service.entity.OnSyncEntityInfo(heroInfo.uuid, heroInfo);
		}
	}

	public HeroData SyncOneHeroBaseInfo(HeroItemInfo heroInfo)
	{
		if (heroInfo == null)
		{
			return null;
		}
		int confId = (int)heroInfo.confId;
		ulong guid = heroInfo.guid;
		HeroData heroData = CheckHeroData(guid, confId);
		heroData.Populate(heroInfo);
		long uuid2PlayerId = DataUtil.GetUuid2PlayerId(guid);
		int uuid2FightObjType = DataUtil.GetUuid2FightObjType(guid);
		if (heroData.type == 1 && uuid2PlayerId == AzurWorld.playerMgr.myPlayerId && uuid2FightObjType == 1)
		{
			m_DefaultHeroGuid = guid;
		}
		return heroData;
	}

	private HeroData CheckHeroData(ulong guid, int configId)
	{
		if (GetHero(guid) == null)
		{
			heroDic.set_Item(guid, new HeroData(guid));
		}
		int uuid2FightObjType = DataUtil.GetUuid2FightObjType(guid);
		long uuid2PlayerId = DataUtil.GetUuid2PlayerId(guid);
		if (uuid2FightObjType == 1 && uuid2PlayerId == AzurWorld.playerMgr.myPlayerId)
		{
			heroConfigId2Guid.set_Item(configId, guid);
		}
		return heroDic.get_Item(guid);
	}

	public void DisposeHeroDataByType(FightObjType objType)
	{
		if (heroDic == null || heroDic.Count == 0)
		{
			return;
		}
		List<long> list = new List<long>();
		foreach (KeyValuePair<ulong, HeroData> item in heroDic)
		{
			ulong key = item.Key;
			if (DataUtil.GetUuid2FightObjType(key) == (int)objType)
			{
				list.Add((long)key);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (long item2 in list)
		{
			RemoveHeroByPlayerId(item2);
		}
	}

	public void SyncHeroCharData(List<SCCharDataRsp> heroInfo)
	{
		foreach (SCCharDataRsp item in heroInfo)
		{
			if (!heroCharDataDic.ContainsKey(item.heroId))
			{
				heroCharDataDic.Add(item.heroId, new HeroCharData());
			}
			heroCharDataDic.get_Item(item.heroId).Populate(item);
		}
	}

	public void SyncHeroCharData(SCCharDataRsp heroInfo)
	{
		if (!heroCharDataDic.ContainsKey(heroInfo.heroId))
		{
			heroCharDataDic.Add(heroInfo.heroId, new HeroCharData());
		}
		heroCharDataDic.get_Item(heroInfo.heroId).Populate(heroInfo);
	}

	public void SyncHeroClothingOwned(SCHeroSkinMessageSync info)
	{
		foreach (HeroSkin heroSkinInfo in info.heroSkinInfoes)
		{
			ulong heroId = heroSkinInfo.heroId;
			if (!heroOwnedClothingDic.TryGetValue((int)heroId, out var value))
			{
				value = new List<int>();
			}
			else
			{
				value.Clear();
			}
			uint[] skinIds = heroSkinInfo.skinIds;
			for (int i = 0; i < skinIds.Length; i++)
			{
				int item = (int)skinIds[i];
				value.Add(item);
			}
		}
	}

	public void OnHeroSkinUnLockSync(SCHeroSkinUnlockSync info)
	{
		int skinId = (int)info.skinId;
		int hero = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(skinId).hero;
		AzurWorld.RedDotMgr.MarkNew($"HeroClothing_{skinId}");
		HeroData hero2 = GetHero(hero);
		if (hero2 != null)
		{
			AzurWorld.RedDotMgr.MarkDirty($"HeroClothing_{hero2.guid}");
		}
	}

	public override void Initialize()
	{
		heroDic = new Dictionary<ulong, HeroData>();
		heroConfigId2Guid = new Dictionary<int, ulong>();
		heroCharDataDic = new Dictionary<uint, HeroCharData>();
		heroOwnedClothingDic = new Dictionary<int, List<int>>();
		InitHeroClothing();
	}

	public Dictionary<ulong, HeroData> GetAllHero()
	{
		return heroDic;
	}

	public HeroData GetHero(ulong guid)
	{
		heroDic.TryGetValue(guid, out var value);
		return value;
	}

	public HeroData GetHero(int id)
	{
		heroConfigId2Guid.TryGetValue(id, out var value);
		return GetHero(value);
	}

	public ulong GetDefaultHeroGuid()
	{
		return m_DefaultHeroGuid;
	}

	public Dictionary<uint, HeroCharDataSingle> GetCharDataInfoList(uint heroConfigId)
	{
		if (heroCharDataDic.ContainsKey(heroConfigId))
		{
			return heroCharDataDic.get_Item(heroConfigId).infoDic;
		}
		return null;
	}

	public uint GetCharKiboState(ulong heroGuid)
	{
		return GetHero(heroGuid).charKiboState;
	}

	public void RemoveHeroByPlayerId(long playerId)
	{
		List<ulong> list = new List<ulong>();
		foreach (HeroData value in heroDic.Values)
		{
			if (DataUtil.GetUuid2PlayerId(value.guid) == playerId)
			{
				list.Add(value.guid);
			}
		}
		foreach (ulong item in list)
		{
			heroDic.Remove(item);
		}
	}

	public void RemoveAllOtherPlayerHero()
	{
		List<ulong> list = new List<ulong>();
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		foreach (HeroData value in heroDic.Values)
		{
			if (DataUtil.GetUuid2PlayerId(value.guid) != myPlayerId)
			{
				list.Add(value.guid);
			}
		}
		foreach (ulong item in list)
		{
			heroDic.Remove(item);
		}
	}

	public void RemoveMyPlayerCopyHero()
	{
		List<ulong> list = new List<ulong>();
		foreach (HeroData value in heroDic.Values)
		{
			if (DataUtil.GetUuid2FightObjType(value.guid) == 27)
			{
				list.Add(value.guid);
			}
		}
		foreach (ulong item in list)
		{
			heroDic.Remove(item);
		}
	}

	public int GetUsingClothingId(ulong guid, int configId)
	{
		if (Macro.IsBattleSimulator)
		{
			TeamHeroData heroSimulateDataByConfigId = BattleSimulatorManager.instance.battleTeam.GetHeroSimulateDataByConfigId(configId);
			if (heroSimulateDataByConfigId != null && heroSimulateDataByConfigId.clothingId > 0)
			{
				return heroSimulateDataByConfigId.clothingId;
			}
			return configId;
		}
		HeroData hero;
		if (guid != 0L)
		{
			hero = GetHero(guid);
			if (hero == null)
			{
				return configId;
			}
			if (hero.clothingId == 0)
			{
				return configId;
			}
			return hero.clothingId;
		}
		hero = GetHero(configId);
		if (hero != null && hero.clothingId != 0)
		{
			return hero.clothingId;
		}
		return configId;
	}

	public List<int> GetOwnedClothingIds(int heroId)
	{
		return heroOwnedClothingDic.get_Item(heroId);
	}

	public bool HasHeroClothing(int clothingId)
	{
		int hero = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId).hero;
		if (hero == clothingId)
		{
			return true;
		}
		return GetOwnedClothingIds(hero).Contains(clothingId);
	}

	public bool IsHeroClothingNew(int clothingId)
	{
		bool result = false;
		if (!GameUtil.GetLocalBoolValue("HeroClothing_ClearNew" + clothingId))
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
			double.TryParse(data.recommendST, out var result2);
			double.TryParse(data.recommendET, out var result3);
			double nowServer = TimeUtility.NowServer;
			if (result2 != 0.0 && result3 != 0.0 && result2 < result3 && nowServer > result2 && nowServer < result3)
			{
				result = true;
			}
		}
		return result;
	}

	private void InitHeroClothing()
	{
		foreach (KeyValuePair<int, TDHeroClothing> item in TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance())
		{
			TDHeroClothing value = item.Value;
			if (value.hero == value.clothingid)
			{
				heroOwnedClothingDic.Add(value.hero, new List<int> { value.hero });
			}
		}
	}

	private void SyncHeroDataToEntity(HeroData hero)
	{
		if (!KiboDuelAPI.IsInKiBoDuel() && !AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			EntityHandle heroByUUID = EntityManager.GetHeroByUUID(hero.guid);
			if (heroByUUID?.GetEntity<HeroEntity>() != null && heroByUUID.GetEntity<HeroEntity>().data.configId == hero.configId)
			{
				int entityId = heroByUUID.GetEntity<HeroEntity>().data.entityId;
				EntityServerDataSyncUtility.SyncServerSkillLevel(entityId, hero.GetCloneSkillLevel());
				EntityServerDataSyncUtility.SyncAttrDatas(entityId, hero.attrInfoCollection.ToList());
			}
		}
	}

	public override void Clear()
	{
		heroCharDataDic.Clear();
		heroDic.Clear();
	}

	public uint GetPlayerId(ulong heroId)
	{
		if (heroDic.TryGetValue(heroId, out var value))
		{
			return value.playerId;
		}
		return 0u;
	}
}
