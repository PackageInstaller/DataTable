using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public class DayStartSnapshot
{
	public Dictionary<int, int> TrainAttrs = new Dictionary<int, int>();

	public List<GrowUpStatus> Status = new List<GrowUpStatus>();

	public bool IsInit;

	public void RefreshData(GrowUpDayStartSnapshot syncData, int activityId)
	{
		IsInit = true;
		foreach (GrowUpStatus item in Status)
		{
			ClassManager.Free(item);
		}
		Status.Clear();
		TrainAttrs.Clear();
		foreach (KeyValuePair<int, TDGameEventsCulAttr> item2 in TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance())
		{
			if (item2.Value.systemId == activityId)
			{
				TrainAttrs.set_Item(item2.Key, 0);
			}
		}
		if (syncData != null && syncData.trainAttrs != null)
		{
			foreach (GrowUpTrainAttr trainAttr in syncData.trainAttrs)
			{
				int attrId = (int)trainAttr.attrId;
				TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(attrId);
				if (!(data == null) && data.systemId == activityId)
				{
					TrainAttrs.set_Item(attrId, (int)trainAttr.attrValue);
				}
			}
		}
		if (syncData == null || syncData.statuses == null)
		{
			return;
		}
		foreach (Protocal.Cs.GrowUpStatus status in syncData.statuses)
		{
			int statusId = (int)status.statusId;
			TDGameEventsCulStatus data2 = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(statusId);
			if (!(data2 == null) && data2.activityid == activityId)
			{
				GrowUpStatus growUpStatus = ClassManager.Get<GrowUpStatus>();
				growUpStatus.id = statusId;
				growUpStatus.curCount = (int)status.curCount;
				growUpStatus.curDurationTime = (int)status.curDurationTime;
				growUpStatus.curEnableTime = (int)status.curEnableTime;
				Status.Add(growUpStatus);
			}
		}
	}

	public void Clear()
	{
		TrainAttrs.Clear();
		Status.Clear();
		IsInit = false;
	}
}
