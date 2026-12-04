namespace Model;

public struct TroopUserData
{
	public static TroopUserData NULL;

	public TroopMemberInfo[] aryTroopInfo;

	public int troopIndex;

	public int aiId;

	static TroopUserData()
	{
		NULL = default;
		NULL.aryTroopInfo = new TroopMemberInfo[0];
	}

	public int IndexOf(int id)
	{
		if (id == 0)
		{
			return -1;
		}
		int i = 0;
		for (int num = aryTroopInfo.Length; i < num; i++)
		{
			if (aryTroopInfo[i].id == id)
			{
				return i;
			}
		}
		return -1;
	}
}
