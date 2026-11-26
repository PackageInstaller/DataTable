using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class NestCoopStore : BaseStore
{
	private readonly Dictionary<uint, NestCoopSiteInfo> m_NestCoopSites = new Dictionary<uint, NestCoopSiteInfo>();

	private List<uint> m_NpcHeros = new List<uint>();

	private Dictionary<uint, int> m_NpcPos = new Dictionary<uint, int>();

	private uint dailyGainCurrencyNum;

	private uint dailyCatchPetTimes;

	private Dictionary<uint, int> m_LevelStarSuccessNum = new Dictionary<uint, int>();

	public IReadOnlyDictionary<uint, NestCoopSiteInfo> GetSiteDataDic => m_NestCoopSites;

	public void SyncNestCoopSiteData(NestCoopSiteData data)
	{
		if (data?.sites == null)
		{
			return;
		}
		bool full = data.full;
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (Protocal.Cs.NestCoopSiteInfo site in data.sites)
		{
			hashSet.Add(site.siteId);
			if (m_NestCoopSites.TryGetValue(site.siteId, out var value))
			{
				value.siteId = site.siteId;
				value.siteLevel = site.siteLevel;
				value.status = (NestCoopSiteStatus)site.status;
				value.version++;
			}
			else
			{
				NestCoopSiteInfo nestCoopSiteInfo = ClassManager.Get<NestCoopSiteInfo>();
				nestCoopSiteInfo.siteId = site.siteId;
				nestCoopSiteInfo.siteLevel = site.siteLevel;
				nestCoopSiteInfo.status = (NestCoopSiteStatus)site.status;
				nestCoopSiteInfo.version = 0;
				m_NestCoopSites.set_Item(site.siteId, nestCoopSiteInfo);
			}
		}
		List<uint> list = new List<uint>();
		if (data.teamHeros != null)
		{
			uint[] array = data?.teamHeros;
			foreach (uint item in array)
			{
				list.Add(item);
			}
			if (list.Count >= 2)
			{
				m_NpcHeros.Clear();
				m_NpcHeros = list;
			}
		}
		if (full)
		{
			List<uint> list2 = new List<uint>();
			foreach (KeyValuePair<uint, NestCoopSiteInfo> nestCoopSite in m_NestCoopSites)
			{
				if (!hashSet.Contains(nestCoopSite.Key))
				{
					list2.Add(nestCoopSite.Key);
				}
			}
			foreach (uint item2 in list2)
			{
				if (m_NestCoopSites.TryGetValue(item2, out var value2))
				{
					ClassManager.Free(value2);
				}
				m_NestCoopSites.Remove(item2);
			}
		}
		if (data.limitInfo != null)
		{
			bool flag = false;
			bool flag2 = false;
			if (data.limitInfo.ShouldSerializeCurrencyNum())
			{
				dailyGainCurrencyNum = data.limitInfo.currencyNum;
				flag = true;
			}
			if (data.limitInfo.ShouldSerializeCatchPetTimes())
			{
				dailyCatchPetTimes = data.limitInfo.catchPetTimes;
				flag2 = true;
			}
			if (flag)
			{
				EventAdapter<ENestStoreEvent>.instance.Dispatch(ENestStoreEvent.refreshDailyGainCurrencyNum);
			}
			if (flag2)
			{
				EventAdapter<ENestStoreEvent>.instance.Dispatch(ENestStoreEvent.refreshDailyCatchPetTimes);
			}
		}
		EventAdapter<ENestStoreEvent>.instance.Dispatch(ENestStoreEvent.RefreshNestCoopSiteData);
	}

	public void ReqNestCoopAddNpc()
	{
	}

	public void ReqEnterLevel(int levelId)
	{
	}

	public void SyncLevelStarCountInfo(NestCoopStarCount rsp)
	{
		List<NestCoopStarCount.Info> infos = rsp.infos;
		if (infos != null)
		{
			foreach (NestCoopStarCount.Info item in infos)
			{
				m_LevelStarSuccessNum.set_Item(item.star, (int)item.count);
			}
		}
		EventAdapter<ENestStoreEvent>.instance.Dispatch(ENestStoreEvent.RefreshLevelStarSuccessNum);
	}

	public void ReqNestCoopStarlinkAbort()
	{
	}

	public void SyncKiboSummonInfo(NestCoopSummonInfo rsp)
	{
		if (rsp != null)
		{
			AzurWorld.NestCoopMgr.SetCSKiboSummonSyncInfo(rsp);
		}
	}

	public void SyncNestCoopInfo_11503(NestCoopInfo rsp)
	{
		if (rsp != null)
		{
			AzurWorld.NestCoopMgr.SetNestCoopInfo(rsp);
		}
	}

	public void SyncNestCoopInfo_11504(NestCoopStat rsp)
	{
		if (rsp != null)
		{
			AzurWorld.NestCoopMgr.SetNestCoopStat(rsp);
		}
	}

	public void SyncNestCoopInfo_11505(SCNestCoopCampaign rsp)
	{
		if (rsp != null)
		{
			AzurWorld.NestCoopMgr.SetNestCoopCampaign(rsp);
		}
	}

	public void SyncNestCoopInfo_11511(NestCoopPlayerStateInfo rsp)
	{
		if (rsp != null)
		{
			AzurWorld.NestCoopMgr.SetNestCoopPlayerState(rsp);
		}
	}

	public void SyncNestCoopInfo_11521(NestCoopStarlinkResult rsp)
	{
		if (rsp != null)
		{
			AzurWorld.NestCoopMgr.SetNestCoopStarlinkResult(rsp);
		}
	}

	public void SyncNestCoopInfo_11522(MapPlayerWorldBuffSync rsp)
	{
		if (rsp != null)
		{
			AzurWorld.NestCoopMgr.SyncMapPlayerWorldBuff(rsp);
		}
	}

	public bool TryGetSiteDataById(uint siteId, out NestCoopSiteInfo info)
	{
		info = null;
		if (m_NestCoopSites.TryGetValue(siteId, out var value))
		{
			info = value;
			return true;
		}
		return false;
	}

	public bool TryGetSiteDataByLevel(int level, out NestCoopSiteInfo info)
	{
		info = null;
		bool result = false;
		foreach (KeyValuePair<uint, NestCoopSiteInfo> nestCoopSite in m_NestCoopSites)
		{
			if (nestCoopSite.Value.siteLevel == level)
			{
				info = nestCoopSite.Value;
				result = true;
				break;
			}
		}
		return result;
	}

	public uint GetDailyGainCurrencyNum()
	{
		return dailyGainCurrencyNum;
	}

	public uint GetDailyCatchPetTimes()
	{
		return dailyCatchPetTimes;
	}

	public bool CheckDailyCatchPetTimesReachLimit()
	{
		return dailyCatchPetTimes >= TDGameTable.GetData("NESTCOOP_CATCH_DAILY_LIMIT").intVal;
	}

	public List<uint> GetNpcList()
	{
		return m_NpcHeros;
	}

	public void AddNpcPosInfo(uint npcId, int pos)
	{
		m_NpcPos.Add(npcId, pos);
	}

	public void ClearNpcPosInfo()
	{
		m_NpcPos.Clear();
	}

	public bool TryGetPosByNpcId(uint npcId, out int info)
	{
		info = -1;
		if (m_NpcPos.TryGetValue(npcId, out var value))
		{
			info = value;
			return true;
		}
		return false;
	}

	public bool CheckByAreaNodeId(int worldMapId)
	{
		if (TDNestcoopSiteTable.TryGetDataByMapAreaID(worldMapId, out var cfgData))
		{
			int id = cfgData.id;
			return CheckAndTipSiteIsOpen(id);
		}
		MJLog.LogError("未找到节点对应的巢穴点位配置,ID:{0}", worldMapId, ELogModule.MultiNest);
		return false;
	}

	public bool CheckAndTipSiteIsOpen(int siteId)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(2001))
		{
			return false;
		}
		if (TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetData(siteId) == null)
		{
			MJLog.LogError("不存在配置数据，巢穴id:{0}", siteId, ELogModule.MultiNest);
			return false;
		}
		if (!TryGetSiteDataById((uint)siteId, out var info))
		{
			MJLog.LogError("不存在的服务器数据，巢穴id：{0}", siteId, ELogModule.MultiNest);
			return false;
		}
		if (info.status == NestCoopSiteStatus.Active)
		{
			return true;
		}
		return false;
	}

	public static bool CheckNestCoopSiteIsActive(uint siteId)
	{
		if (StoreManager.GetStore<NestCoopStore>().TryGetSiteDataById(siteId, out var info))
		{
			return info.status == NestCoopSiteStatus.Active;
		}
		return false;
	}

	public static NestCoopSiteInfo TryGetSiteDataByLevelLua(int level)
	{
		StoreManager.GetStore<NestCoopStore>().TryGetSiteDataByLevel(level, out var info);
		return info;
	}

	public int GetTargetStarSucceedCount(uint targetStar)
	{
		return m_LevelStarSuccessNum.GetValueOrDefault(targetStar, 0);
	}

	public static int GetTargetStarSucceedCountByLua(uint targetStar)
	{
		return StoreManager.GetStore<NestCoopStore>().GetTargetStarSucceedCount(targetStar);
	}

	public List<int> GetRecElementList(List<int> enemyEleList)
	{
		List<int> list = new List<int>();
		int[] array = new int[10];
		foreach (int enemyEle in enemyEleList)
		{
			TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(enemyEle);
			for (int i = 0; i < data.GetRestraint().Count; i++)
			{
				int num = data.GetRestraint().get_Item(i).get_Item(0);
				int num2 = data.GetRestraint().get_Item(i).get_Item(1);
				if (enemyEle == 8 || enemyEle == 9)
				{
					array[num] -= num2;
				}
				else
				{
					array[num] += num2;
				}
			}
		}
		int num3 = int.MaxValue;
		int num4 = int.MaxValue;
		int num5 = -1;
		int item = -1;
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j] < num3)
			{
				num4 = num3;
				item = num5;
				num3 = array[j];
				num5 = j;
			}
			else if (array[j] < num4)
			{
				num4 = array[j];
				item = j;
			}
		}
		list.Add(num5);
		list.Add(item);
		return list;
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		m_NestCoopSites.Clear();
		dailyGainCurrencyNum = 0u;
		dailyCatchPetTimes = 0u;
		m_LevelStarSuccessNum.Clear();
	}
}
