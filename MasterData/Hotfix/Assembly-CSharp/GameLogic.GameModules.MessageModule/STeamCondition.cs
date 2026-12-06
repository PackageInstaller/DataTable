using System.Collections.Generic;

namespace GameLogic.GameModules.MessageModule;

public struct STeamCondition
{
	public bool limited;

	public int banNum;

	public List<int> listLockBuddy;

	public List<int> listVirtualBuddy;

	public List<int> listBanBuddy;

	public List<int> listOptionBuddy;

	public static STeamCondition Default => new STeamCondition
	{
		limited = false,
		banNum = 0
	};

	public void Dispose()
	{
		listLockBuddy?.Clear();
		listLockBuddy = null;
		listVirtualBuddy?.Clear();
		listVirtualBuddy = null;
		listBanBuddy?.Clear();
		listBanBuddy = null;
		listOptionBuddy?.Clear();
		listOptionBuddy = null;
	}
}
