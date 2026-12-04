using System.Collections.Generic;

namespace CustomGamePlay;

public class GlobalPermanentStaticsDetail
{
	public List<TrackingData> TrackingDataList = new List<TrackingData>();

	public void Reset()
	{
		TrackingDataList.Clear();
	}
}
