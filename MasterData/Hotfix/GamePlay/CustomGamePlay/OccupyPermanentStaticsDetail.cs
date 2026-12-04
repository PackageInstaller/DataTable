using System.Collections.Generic;

namespace CustomGamePlay;

public class OccupyPermanentStaticsDetail
{
	public int takeOccupyOwnerCount;

	public List<IOccupyCompeteData> OccupyCompeteDataList = new List<IOccupyCompeteData>();

	public List<IOccupyBelongChangeData> OccupyBelongChangeDataList = new List<IOccupyBelongChangeData>();
}
