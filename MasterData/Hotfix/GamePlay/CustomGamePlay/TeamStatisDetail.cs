using System.Collections.Generic;

namespace CustomGamePlay;

public class TeamStatisDetail
{
	public uint GroupId;

	public int lastExp;

	public List<long> StatisList = new List<long>(19);

	public TeamStatisDetail()
	{
		int num = 19;
		for (int i = 0; i < num; i++)
		{
			StatisList.Add(0L);
		}
	}
}
