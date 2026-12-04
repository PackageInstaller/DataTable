using System.Collections.Generic;

namespace CustomGamePlay;

public class QueryBatch
{
	public List<int> queryIds = new List<int>();

	public void Prepare(int count)
	{
		if (queryIds.Capacity < count)
		{
			queryIds.Capacity = count;
		}
		queryIds.Clear();
	}
}
