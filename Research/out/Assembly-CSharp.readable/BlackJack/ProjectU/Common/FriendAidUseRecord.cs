using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class FriendAidUseRecord
{
	public string UserId;

	public Dictionary<int, int> CharUseInfo = new Dictionary<int, int>();

	public int TotalUseCount
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<int, int> item in CharUseInfo)
			{
				num += item.Value;
			}
			return num;
		}
	}
}
