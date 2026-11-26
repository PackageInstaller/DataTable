using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class AstraxiomStore : BaseStore
{
	private Dictionary<int, int> mRegionAstraxiomLvDic;

	private Dictionary<int, Dictionary<int, int>> mRegionSubmitDic;

	public void OnSyncPush(int errorCode, SCOculusSync syncData)
	{
		if (errorCode <= 0 && syncData != null)
		{
			for (int i = 0; i < syncData.areas.Count; i++)
			{
				SyncAreaInfo(syncData.areas.get_Item(i));
			}
			EventAdapter<EAstraxiomEvent>.GetInstance().DispatchEvent(EAstraxiomEvent.DataSynced);
		}
	}

	public void Req_AstraxiomSubmit(int areaId, int count, Action<AstraxiomSubmitResult> callback = null)
	{
		AstraxiomProgressSnapshot before = GetProgressSnapshot(areaId);
		if (areaId <= 0 || count <= 0)
		{
			callback?.Invoke(AstraxiomSubmitResult.Failure(-1, count, before));
			return;
		}
		CSOculusSubmit cSOculusSubmit = ProtoFactory.Get<CSOculusSubmit>();
		cSOculusSubmit.areaId = (uint)areaId;
		cSOculusSubmit.count = (uint)count;
		NetManager.SendMessage(CSProtoIDType.CSProtoOculusSubmit, cSOculusSubmit, (int errorCode, object msgData) =>
		{
			if (errorCode > 0)
			{
				callback?.Invoke(AstraxiomSubmitResult.Failure(errorCode, count, before));
			}
			else
			{
				SCOculusSubmitRsp sCOculusSubmitRsp = msgData as SCOculusSubmitRsp;
				if (sCOculusSubmitRsp?.area == null || sCOculusSubmitRsp.area.areaId != (uint)areaId)
				{
					callback?.Invoke(AstraxiomSubmitResult.Failure(-2, count, before));
				}
				else
				{
					SyncAreaInfo(sCOculusSubmitRsp.area);
					callback?.Invoke(AstraxiomSubmitResult.Success(count, before, GetProgressSnapshot(areaId)));
				}
			}
		});
	}

	public void BuildStageRewards(int regionId, int oldClaimedStage, int newClaimedStage, List<CellBasicItemParams> outList)
	{
		if (outList == null)
		{
			return;
		}
		outList.Clear();
		List<TDExploreOculus> exploreOculusData = TDExploreOculusTable.GetExploreOculusData(regionId);
		if (exploreOculusData == null)
		{
			return;
		}
		Dictionary<(int, int), int> dictionary = new Dictionary<(int, int), int>();
		for (int i = 0; i < exploreOculusData.Count; i++)
		{
			int lv = exploreOculusData.get_Item(i).lv;
			if (lv <= oldClaimedStage || lv > newClaimedStage)
			{
				continue;
			}
			List<List<int>> listListInt = Singleton<TableMgr>.Instance.GetListListInt(exploreOculusData.get_Item(i).rewardVStr);
			if (listListInt == null)
			{
				continue;
			}
			for (int j = 0; j < listListInt.Count; j++)
			{
				if (listListInt.get_Item(j).Count >= 3)
				{
					int item = listListInt.get_Item(j).get_Item(0);
					int item2 = listListInt.get_Item(j).get_Item(1);
					int num = listListInt.get_Item(j).get_Item(2);
					(int, int) key = (item, item2);
					if (dictionary.ContainsKey(key))
					{
						dictionary.get_Item(key) += num;
					}
					else
					{
						dictionary.set_Item(key, num);
					}
				}
			}
		}
		foreach (KeyValuePair<(int, int), int> item3 in dictionary)
		{
			outList.Add(new CellBasicItemParams
			{
				itemType = item3.Key.Item1,
				itemId = item3.Key.Item2,
				itemNum = item3.Value,
				qualityLineActive = true
			});
		}
	}

	public override void Initialize()
	{
		mRegionAstraxiomLvDic = new Dictionary<int, int>();
		mRegionSubmitDic = new Dictionary<int, Dictionary<int, int>>();
		InitRegionAstraxiomLvDic();
	}

	public override void Clear()
	{
		mRegionAstraxiomLvDic?.Clear();
		mRegionSubmitDic?.Clear();
	}

	private void InitRegionAstraxiomLvDic()
	{
		foreach (KeyValuePair<int, List<TDExploreOculus>> allDatum in TDExploreOculusTable.GetAllData())
		{
			mRegionAstraxiomLvDic.set_Item(allDatum.Key, 1);
			mRegionSubmitDic.set_Item(allDatum.Key, new Dictionary<int, int>());
		}
	}

	public void SyncAreaInfo(OculusAreaInfo info)
	{
		if (info != null)
		{
			int areaId = (int)info.areaId;
			int value = (int)(info.claimedStage + 1);
			mRegionAstraxiomLvDic.set_Item(areaId, value);
			CalcStageSubmit(areaId, (int)info.submittedCount);
		}
	}

	private void CalcStageSubmit(int regionId, int totalSubmitted)
	{
		List<TDExploreOculus> exploreOculusData = TDExploreOculusTable.GetExploreOculusData(regionId);
		if (exploreOculusData != null)
		{
			if (!mRegionSubmitDic.TryGetValue(regionId, out var value))
			{
				value = new Dictionary<int, int>();
				mRegionSubmitDic.set_Item(regionId, value);
			}
			value.Clear();
			int num = totalSubmitted;
			for (int i = 0; i < exploreOculusData.Count; i++)
			{
				int num2 = Math.Min(exploreOculusData.get_Item(i).oculusnum, Math.Max(0, num));
				value.set_Item(exploreOculusData.get_Item(i).lv, num2);
				num -= num2;
			}
		}
	}

	public int GetCurrentLvByRegionid(int regionId)
	{
		if (mRegionAstraxiomLvDic.TryGetValue(regionId, out var value))
		{
			return value;
		}
		return 1;
	}

	public EAstraxiomState GetStageEnum(int regionid, int lv)
	{
		int currentLvByRegionid = GetCurrentLvByRegionid(regionid);
		if (lv < currentLvByRegionid)
		{
			return EAstraxiomState.Completed;
		}
		if (lv == currentLvByRegionid)
		{
			return EAstraxiomState.InProgress;
		}
		return EAstraxiomState.NotUnlocked;
	}

	public int GetStageRequiredNum(int regionId, int lv)
	{
		List<TDExploreOculus> exploreOculusData = TDExploreOculusTable.GetExploreOculusData(regionId);
		if (exploreOculusData == null)
		{
			return 0;
		}
		for (int i = 0; i < exploreOculusData.Count; i++)
		{
			if (exploreOculusData.get_Item(i).lv == lv)
			{
				return exploreOculusData.get_Item(i).oculusnum;
			}
		}
		return 0;
	}

	public int GetCurrentSubmitAstraxiomNum(int regionId, int currentLv)
	{
		if (!mRegionSubmitDic.TryGetValue(regionId, out var value))
		{
			return 0;
		}
		if (value.TryGetValue(currentLv, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public int GetTotalSubmitted(int regionId)
	{
		if (!mRegionSubmitDic.TryGetValue(regionId, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in value)
		{
			num += item.Value;
		}
		return num;
	}

	public AstraxiomProgressSnapshot GetProgressSnapshot(int regionId)
	{
		int currentLvByRegionid = GetCurrentLvByRegionid(regionId);
		return new AstraxiomProgressSnapshot(regionId, currentLvByRegionid, GetCurrentSubmitAstraxiomNum(regionId, currentLvByRegionid), GetTotalSubmitted(regionId));
	}

	public int GetRemainNeedNum(int regionId)
	{
		List<TDExploreOculus> exploreOculusData = TDExploreOculusTable.GetExploreOculusData(regionId);
		if (exploreOculusData == null)
		{
			return 0;
		}
		int currentLvByRegionid = GetCurrentLvByRegionid(regionId);
		int num = 0;
		for (int i = 0; i < exploreOculusData.Count; i++)
		{
			int lv = exploreOculusData.get_Item(i).lv;
			if (lv >= currentLvByRegionid)
			{
				int num2 = exploreOculusData.get_Item(i).oculusnum;
				if (lv == currentLvByRegionid)
				{
					num2 -= GetCurrentSubmitAstraxiomNum(regionId, lv);
				}
				if (num2 > 0)
				{
					num += num2;
				}
			}
		}
		return num;
	}

	public (int, int) GetMaxLvAndAstraxiomNum(int regionId)
	{
		List<TDExploreOculus> exploreOculusData = TDExploreOculusTable.GetExploreOculusData(regionId);
		if (exploreOculusData == null || exploreOculusData.Count < 1)
		{
			return (0, 0);
		}
		TDExploreOculus tDExploreOculus = exploreOculusData.get_Item(exploreOculusData.Count - 1);
		return (tDExploreOculus.lv, tDExploreOculus.oculusnum);
	}

	public (int itemType, int itemId) GetAstraxiomItem(int regionId)
	{
		TDExploreOculusArea dataByRegionId = TDExploreOculusAreaTable.GetDataByRegionId(regionId);
		if (dataByRegionId == null)
		{
			return (itemType: 0, itemId: 0);
		}
		List<List<int>> listListInt = Singleton<TableMgr>.Instance.GetListListInt(dataByRegionId.rewardVStr);
		if (listListInt == null)
		{
			return (itemType: 0, itemId: 0);
		}
		for (int i = 0; i < listListInt.Count; i++)
		{
			if (listListInt.get_Item(i).Count >= 2)
			{
				return (itemType: listListInt.get_Item(i).get_Item(0), itemId: listListInt.get_Item(i).get_Item(1));
			}
		}
		return (itemType: 0, itemId: 0);
	}

	public int GetAstraxiomOwnNum(int regionId)
	{
		var (num, num2) = GetAstraxiomItem(regionId);
		if (num == 0 || num2 == 0)
		{
			return 0;
		}
		int itemNum = AzurWorld.ItemMgr.GetItemNum(num, num2);
		if (itemNum <= 0)
		{
			return 0;
		}
		return itemNum;
	}

	public string GetAstraxiomIcon(int regionId)
	{
		var (num, num2) = GetAstraxiomItem(regionId);
		if (num == 0 || num2 == 0)
		{
			return null;
		}
		return AzurWorld.ItemMgr.GetIcon(num, num2);
	}
}
