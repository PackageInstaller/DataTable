using Azur.Gameplay.Table;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_KiboTravel : GameEventData
{
	private KiboTourGroup tourGroup;

	public override void InitEvent(int id, ActivityType eType)
	{
		base.InitEvent(id, eType);
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		StoreManager.GetStore<GameActDispatchSetStore>().SetCfg(data);
	}

	public override void Populate(ActivityConf data)
	{
		base.Populate(data);
	}

	public override void PopulateEventData(Activity protoData)
	{
		base.PopulateEventData(protoData);
		tourGroup = protoData.data.tourGroup;
		StoreManager.GetStore<GameActDispatchSetStore>().SetData(protoData.data.tourGroup);
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override bool GetRedState()
	{
		if (IsConditionComplete())
		{
			if (HasCanDispatchCount())
			{
				return true;
			}
			if (HasAnyRewardNewData())
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyRewardNewData()
	{
		foreach (TourGroup tourData in tourGroup.tourDatas)
		{
			if (HasRewardNewData((int)tourData.tourId))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasRewardNewData(int cid)
	{
		if (GetTravelState(cid) == ActivityRewardState.ArsFinish)
		{
			return true;
		}
		return false;
	}

	public ActivityRewardState GetTravelState(int cid)
	{
		foreach (TourGroup tourData in tourGroup.tourDatas)
		{
			if (tourData.tourId == cid)
			{
				return tourData.state;
			}
		}
		return ActivityRewardState.ArsNone;
	}

	public bool HasCanDispatchCount()
	{
		if (GetTotalTimes() < GetMaxTravelCount() && GetTourDatasCount() < GetMaxSameTravelCount())
		{
			return true;
		}
		return false;
	}

	public int GetTotalTimes()
	{
		int num = (int)tourGroup.totalTimes;
		if (tourGroup.tourDatas != null)
		{
			num += tourGroup.tourDatas.Count;
		}
		return num;
	}

	public int GetTourDatasCount()
	{
		if (tourGroup.tourDatas != null)
		{
			return tourGroup.tourDatas.Count;
		}
		return 0;
	}

	public int GetMaxTravelCount()
	{
		return TDGameTable.QueryInt(ConstType.GAME_EVENT_KIBO_TOUR_TOTAL_NUM, 10);
	}

	public int GetMaxSameTravelCount()
	{
		return TDGameTable.QueryInt(ConstType.GAME_EVENT_KIBO_TOUR_SAME_TIME_NUM, 10);
	}
}
