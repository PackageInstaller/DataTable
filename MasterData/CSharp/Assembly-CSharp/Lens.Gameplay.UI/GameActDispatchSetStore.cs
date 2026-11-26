using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class GameActDispatchSetStore : BaseStore
{
	public TDGameEventsKiboTourGroup CurrAreaCfg;

	public TourGroup CurTourData;

	public TDGameEvents Cfg;

	private uint activeId;

	public int MaxTravelCount = TDGameTable.GetDataByDefaultInt("GAME_EVENT_KIBO_TOUR_TOTAL_NUM", 10);

	public int SameTravelMaxCount = TDGameTable.GetDataByDefaultInt("GAME_EVENT_KIBO_TOUR_SAME_TIME_NUM", 1);

	public List<PetData> slotPetList = new List<PetData>();

	private Dictionary<ulong, int> maxLevelDic = new Dictionary<ulong, int>();

	private List<PetData> allPetList;

	private Dictionary<uint, uint> m_remainCountDict = new Dictionary<uint, uint>();

	private List<TourGroup> emptyList = new List<TourGroup>();

	public KiboTourGroup Data { get; set; }

	public DoubleDrop DoubleDropData { get; set; }

	public void SelectArea(TDGameEventsKiboTourGroup areaCfg)
	{
		CurrAreaCfg = areaCfg;
		CurTourData = GetCurTourData();
	}

	public int GetAreaState(int cid)
	{
		if (Data != null)
		{
			foreach (TourGroup tourData in Data.tourDatas)
			{
				if (tourData.tourId == cid)
				{
					return (int)tourData.state;
				}
			}
		}
		return -1;
	}

	private TourGroup GetCurTourData()
	{
		if (Data != null)
		{
			foreach (TourGroup tourData in Data.tourDatas)
			{
				if (tourData.tourId == CurrAreaCfg.id)
				{
					return tourData;
				}
			}
		}
		return null;
	}

	public int PetMaxLevel(PetData pet)
	{
		int value = 0;
		if (maxLevelDic.TryGetValue(pet.guid, out value))
		{
			return value;
		}
		int num = 0;
		foreach (KeyValuePair<int, TDPetLevel> item in TDBaseTable<TDPetLevelTable, TDPetLevel, int>.GetInstance())
		{
			TDPetLevel value2 = item.Value;
			if (IsUnlockLevel(item.Value))
			{
				if (value2.lv > num)
				{
					num = value2.lv;
				}
				continue;
			}
			break;
		}
		if (num > 0)
		{
			maxLevelDic.Add(pet.guid, num);
		}
		return num;
	}

	public bool IsUnlockLevel(TDPetLevel cfg)
	{
		return WorldAdapter.CheckConditionIsComplete(cfg.condition, isGroup: false);
	}

	public void SetCfg(TDGameEvents data)
	{
		Cfg = data;
		activeId = (uint)Cfg.id;
	}

	public void SetData(KiboTourGroup data)
	{
		Data = data;
		EventAdapter<GameActDispatchSetEvents>.instance.Dispatch(GameActDispatchSetEvents.UpdateData);
	}

	public void SetData(DoubleDrop data)
	{
		DoubleDropData = data;
		if (data != null && data != null)
		{
			foreach (DoubleDropData data2 in data.datas)
			{
				m_remainCountDict.set_Item(data2.id, data2.times);
			}
		}
		EventAdapter<GameActDispatchSetEvents>.instance.Dispatch(GameActDispatchSetEvents.DoubleDropUpdate);
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		maxLevelDic.Clear();
		slotPetList.Clear();
		allPetList = null;
		m_remainCountDict?.Clear();
	}

	public void PetsUpdate()
	{
		maxLevelDic.Clear();
		allPetList = null;
	}

	public bool IsDispatching(PetData pet)
	{
		if ((int)pet.tourState > 0)
		{
			return true;
		}
		return false;
	}

	public bool HasAreaElement(PetData pet)
	{
		List<int> element = TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId).element;
		foreach (int item in CurrAreaCfg.element)
		{
			if (element.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public void SortPets(List<PetData> list, Func<PetData, PetData, int> firstCall = null)
	{
		list.Sort((PetData a, PetData b) =>
		{
			if (firstCall != null)
			{
				int num = firstCall(a, b);
				if (num != 0)
				{
					return num;
				}
			}
			bool flag = a.lv >= PetMaxLevel(a);
			bool flag2 = a.lv >= PetMaxLevel(b);
			if (!flag & flag2)
			{
				return -1;
			}
			if (flag && !flag2)
			{
				return 1;
			}
			bool flag3 = HasAreaElement(a);
			bool flag4 = HasAreaElement(b);
			if (flag3 && !flag4)
			{
				return -1;
			}
			if (!flag3 & flag4)
			{
				return 1;
			}
			if (a.heroId != 0 && b.heroId == 0L)
			{
				return -1;
			}
			if (a.heroId == 0L && b.heroId != 0)
			{
				return 1;
			}
			if (a.lv > b.lv)
			{
				return -1;
			}
			if (a.lv < b.lv)
			{
				return 1;
			}
			if (a.configId > b.configId)
			{
				return -1;
			}
			if (a.configId < b.configId)
			{
				return 1;
			}
			if (a.guid > b.guid)
			{
				return -1;
			}
			return (a.guid < b.guid) ? 1 : 0;
		});
	}

	public bool IsDispating(ulong petGuid)
	{
		if (Data != null)
		{
			foreach (TourGroup tourData in Data.tourDatas)
			{
				if (tourData.petIds != null && tourData.petIds.Contains(petGuid))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HasCanDispatchCount()
	{
		if (GetTotalTimes() >= MaxTravelCount)
		{
			return false;
		}
		if (GetDispatchingCount() >= SameTravelMaxCount)
		{
			return false;
		}
		return true;
	}

	public int GetTotalTimes()
	{
		return GetDispatchCompleteCount() + GetDispatchingCount();
	}

	public int GetDispatchCompleteCount()
	{
		int result = 0;
		if (Data != null)
		{
			return (int)Data.totalTimes;
		}
		return result;
	}

	public int GetDispatchingCount()
	{
		int num = 0;
		if (Data != null)
		{
			foreach (TourGroup tourData in Data.tourDatas)
			{
				if (tourData.state != ActivityRewardState.ArsRewarded)
				{
					num++;
				}
			}
		}
		return num;
	}

	public List<PetData> GetPetList()
	{
		if (allPetList == null)
		{
			List<PetData> petList = AzurWorld.petMgr.GetPetList();
			allPetList = new List<PetData>(petList);
		}
		return allPetList;
	}

	public PetData GetPetData(ulong guid)
	{
		return AzurWorld.petMgr.GetPetItem(guid);
	}

	public List<PetData> GetPetListInIds(List<ulong> petGuids)
	{
		GetPetList();
		List<PetData> list = new List<PetData>();
		foreach (ulong petGuid in petGuids)
		{
			PetData petData = GetPetData(petGuid);
			if (petData != null)
			{
				list.Add(petData);
			}
		}
		return list;
	}

	public bool HasMaxLevelPet(List<ulong> petList)
	{
		foreach (ulong pet in petList)
		{
			PetData petData = GetPetData(pet);
			if (petData.lv >= PetMaxLevel(petData))
			{
				return true;
			}
		}
		return false;
	}

	public void TryDispatch()
	{
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < slotPetList.Count; i++)
		{
			PetData petData = slotPetList.get_Item(i);
			list.Add(petData.guid);
		}
		SendCSProtoStartKiboTour((uint)CurrAreaCfg.id, list);
	}

	public void SendCSProtoStartKiboTour(uint tout_Id, List<ulong> petList)
	{
		CSStartKiboTour cSStartKiboTour = new CSStartKiboTour();
		cSStartKiboTour.activityId = activeId;
		cSStartKiboTour.tourId = tout_Id;
		cSStartKiboTour.petIdLists = petList.ToArray();
		NetManager.SendMessage(CSProtoIDType.CSProtoStartKiboTour, cSStartKiboTour, (int errCode, object obj) =>
		{
			if (errCode == 0)
			{
				EventAdapter<GameActDispatchSetEvents>.instance.Dispatch(GameActDispatchSetEvents.DispatchSucess);
			}
		}, isMask: false);
	}

	public void SendCSKiboTourCancel(uint tout_Id)
	{
		CSKiboTourCancel cSKiboTourCancel = new CSKiboTourCancel();
		cSKiboTourCancel.activityId = activeId;
		cSKiboTourCancel.tourId = tout_Id;
		NetManager.SendMessage(CSProtoIDType.CSProtoKiboTourCancel, cSKiboTourCancel, null, isMask: false);
	}

	public void SendCSKiboTourReward(uint tout_Id)
	{
		DispatchSetRewardInfo RewardInfo = CreateRewardParam();
		CSKiboTourReward cSKiboTourReward = new CSKiboTourReward();
		cSKiboTourReward.activityId = activeId;
		cSKiboTourReward.tourId = tout_Id;
		NetManager.SendMessage(CSProtoIDType.CSProtoKiboTourReward, cSKiboTourReward, (int id, object obj) =>
		{
			Rewards list = obj as Rewards;
			OpenReward(RewardInfo, list);
		});
	}

	private DispatchSetRewardInfo CreateRewardParam()
	{
		DispatchSetRewardInfo dispatchSetRewardInfo = ClassManager.Get<DispatchSetRewardInfo>();
		dispatchSetRewardInfo.OnReset();
		dispatchSetRewardInfo.AreaCid = CurrAreaCfg.id;
		dispatchSetRewardInfo.PetList = new List<CellPetExpItem.CellPetExpItemParams>();
		for (int i = 0; i < CurTourData.petIds.Length; i++)
		{
			CellPetExpItem.CellPetExpItemParams cellPetExpItemParams = new CellPetExpItem.CellPetExpItemParams();
			PetData petData = GetPetData(CurTourData.petIds[i]);
			cellPetExpItemParams.guid = petData.guid;
			cellPetExpItemParams.oldExp = (int)petData.exp;
			cellPetExpItemParams.oldLevel = petData.lv;
			dispatchSetRewardInfo.PetList.Add(cellPetExpItemParams);
		}
		return dispatchSetRewardInfo;
	}

	private void OpenReward(DispatchSetRewardInfo info, Rewards list)
	{
		info.List = list.rewards;
		for (int i = 0; i < info.PetList.Count; i++)
		{
			CellPetExpItem.CellPetExpItemParams cellPetExpItemParams = info.PetList.get_Item(i);
			PetData petData = GetPetData(cellPetExpItemParams.guid);
			cellPetExpItemParams.nowExp = (int)petData.exp;
			cellPetExpItemParams.nowLevel = petData.lv;
		}
		UIManager.Open("PageGameActkiboDispatchSetReward", info);
	}

	public List<TourGroup> GetTravelList()
	{
		if (Data != null)
		{
			return Data.tourDatas;
		}
		return emptyList;
	}

	public int getTravelState(int cid)
	{
		foreach (TourGroup travel in GetTravelList())
		{
			if (travel.tourId == cid)
			{
				return (int)travel.state;
			}
		}
		return -1;
	}

	public bool isTravelRuning(int cid)
	{
		int travelState = getTravelState(cid);
		if (travelState == 0 || travelState == 1)
		{
			return true;
		}
		return false;
	}

	public bool HasRedPointData(int cid)
	{
		int areaState = GetAreaState(cid);
		if (areaState == 1)
		{
			return true;
		}
		if (areaState < 0 && GetTotalTimes() < MaxTravelCount)
		{
			return true;
		}
		return false;
	}

	public void GetDoubleDropCountAndMaxCount(int id, out int count, out int maxCount)
	{
		TDGameEventsDoubleDrop data = TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetData(id);
		if (data != null)
		{
			maxCount = data.upTime;
			m_remainCountDict.TryGetValue((uint)id, out var value);
			count = maxCount - (int)value;
		}
		else
		{
			count = 2;
			maxCount = 2;
		}
	}

	public bool CheckDoubleDropLockState()
	{
		int num = 40001;
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(num);
		GameEventStore store = StoreManager.GetStore<GameEventStore>();
		if (data != null && store != null && store.TryGetGameEventData(num, out var gameEventData) && gameEventData != null)
		{
			double nowServer = TimeUtility.NowServer;
			if (nowServer < (double)gameEventData.StartTime || nowServer > (double)gameEventData.EndTime)
			{
				return true;
			}
			string[] array = data.condition.Split("|");
			foreach (string obj in array)
			{
				List<int> list = ListPool2<int>.Get();
				string[] array2 = obj.Split("#");
				foreach (string s in array2)
				{
					list.Add(int.Parse(s));
				}
				if (!AzurWorld.ConditionMgr.CheckCond(list))
				{
					return true;
				}
				ListPool2<int>.Release(list);
			}
			return false;
		}
		return true;
	}
}
