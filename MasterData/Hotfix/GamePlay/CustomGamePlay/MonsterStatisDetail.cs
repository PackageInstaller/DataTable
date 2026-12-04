using System.Collections.Generic;

namespace CustomGamePlay;

public class MonsterStatisDetail
{
	public int MonsterConfigId;

	public uint MonsterEntityId;

	public List<int> StatisList = new List<int>(9);

	public MonsterStatisDetail()
	{
		int num = 9;
		for (int i = 0; i < num; i++)
		{
			StatisList.Add(0);
		}
	}
}
