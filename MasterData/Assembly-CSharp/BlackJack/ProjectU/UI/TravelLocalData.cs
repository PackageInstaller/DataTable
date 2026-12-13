using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class TravelLocalData
{
	public Dictionary<int, TravelSnapshot> TravelSnapshotDict;

	public TravelLocalData()
	{
		TravelSnapshotDict = new Dictionary<int, TravelSnapshot>();
	}
}
