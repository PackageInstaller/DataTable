using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class DatingModule : Singleton<DatingModule>
{
	private DatingModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.todayDatingCount = playerPOD.todayDatingCount;
		GameDataCenter.PlayerData.finishedDatingList = playerPOD.finishedDatingList;
	}

	public List<int> GetDatingPlaces(int soulCid)
	{
		List<int> list = new List<int>();
		if (!TableCenter.datingEvents.DatingSoulList.TryGetValue(soulCid, out var value))
		{
			return list;
		}
		for (int i = 0; i < value.Count; i++)
		{
			CfgDatingEvents cfgDatingEvents = TableCenter.datingEvents.Get(value.get_Item(i));
			if (ConditionSystemUtil.Check(cfgDatingEvents.ConditionId).Item1 && !list.Contains(cfgDatingEvents.PlaceID))
			{
				list.Add(cfgDatingEvents.PlaceID);
			}
		}
		return list;
	}

	public bool HasAvailableDatingPlace(int soulCid)
	{
		if (!TableCenter.datingEvents.DatingSoulList.TryGetValue(soulCid, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (ConditionSystemUtil.Check(TableCenter.datingEvents.Get(value.get_Item(i)).ConditionId).Item1)
			{
				return true;
			}
		}
		return false;
	}

	public int GetPlaceNewDatingCount(int soulCid, int datingPlaceID)
	{
		int num = 0;
		IReadOnlyList<CfgDatingEvents> eventsBySoulPlace = TableCenter.datingEvents.GetEventsBySoulPlace(soulCid, datingPlaceID);
		for (int i = 0; i < eventsBySoulPlace.Count; i++)
		{
			CfgDatingEvents cfgDatingEvents = eventsBySoulPlace.get_Item(i);
			if (ConditionSystemUtil.Check(cfgDatingEvents.ConditionId).Item1 && !GameDataCenter.PlayerData.finishedDatingList.Contains(cfgDatingEvents.Id))
			{
				num++;
			}
		}
		return num;
	}

	public int GetDatingRemainCount()
	{
		return TableCenter.global.DailyDatingMaxCount - GameDataCenter.PlayerData.todayDatingCount;
	}

	public void GetAvailableDatingEvents(int soulId, int placeId, List<CfgDatingEvents> results)
	{
		results.Clear();
		IReadOnlyList<CfgDatingEvents> dataList = TableCenter.datingEvents.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			CfgDatingEvents cfgDatingEvents = dataList.get_Item(i);
			if (cfgDatingEvents.SoulId == soulId && cfgDatingEvents.PlaceID == placeId && ConditionSystemUtil.Check(cfgDatingEvents.ConditionId).Item1)
			{
				results.Add(cfgDatingEvents);
			}
		}
	}

	public async UniTask StartDating(int soulid, int placeId)
	{
		CNetSoul.DatingResultData datingResultData = await SoulModule.NetCore.CS_dating(soulid, placeId);
		if (datingResultData.IsCanceled)
		{
			return;
		}
		if (datingResultData.IsFail)
		{
			NoticeModule.ShowErrorNotice(datingResultData.code);
			LogGame.LogError($"约会失败, errorCode={datingResultData.code}, soulId={soulid}, placeId={placeId}");
			return;
		}
		GameDataCenter.PlayerData.todayDatingCount++;
		PlayerData playerData = GameDataCenter.PlayerData;
		if (playerData.finishedDatingList == null)
		{
			playerData.finishedDatingList = new List<int>();
		}
		if (!GameDataCenter.PlayerData.finishedDatingList.Contains(datingResultData.datingCid))
		{
			GameDataCenter.PlayerData.finishedDatingList.Add(datingResultData.datingCid);
		}
		Singleton<SoulModule>.Instance.RefreshDatingRedDot();
		CfgDatingEvents rDatingEvent = TableCenter.datingEvents.Get(datingResultData.datingCid);
		await Singleton<StoryManager>.Instance.StartPlayStoryById(rDatingEvent.DialogId);
		NoticeModule.ShowUIItemGet(CreateDatingRewardShowList(rDatingEvent));
	}

	private List<ItemShowPOD> CreateDatingRewardShowList(CfgDatingEvents datingEvent)
	{
		if (datingEvent == null || datingEvent.Reward == null || datingEvent.Reward.Count == 0)
		{
			return null;
		}
		List<ItemShowPOD> list = new List<ItemShowPOD>();
		for (int i = 0; i < datingEvent.Reward.Count - 1; i += 2)
		{
			list.Add(new ItemShowPOD(datingEvent.Reward.get_Item(i), datingEvent.Reward.get_Item(i + 1), ItemTag.DEFAULT));
		}
		return list;
	}

	public void ClearModule()
	{
		Singleton<StoryManager>.Instance.ForceShutDownSync();
	}
}
