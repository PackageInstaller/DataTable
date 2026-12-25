using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class GuildBattlePveGlobalInfo
{
	public GuildBattleLevelGroupInfo[] Library1 = new GuildBattleLevelGroupInfo[3];

	public GuildBattleLevelGroupInfo[] Library2 = new GuildBattleLevelGroupInfo[3];

	public List<CharInstanceInfo> HeroList = new List<CharInstanceInfo>();

	public GuildBattlePveGlobalInfo()
	{
		for (int i = 0; i < 3; i++)
		{
			Library1[i] = new GuildBattleLevelGroupInfo();
			Library2[i] = new GuildBattleLevelGroupInfo();
		}
	}

	public GuildBattleLevelGroupInfo _0024Xjb(int p1, int p2)
	{
		if (p2 < 0 || p2 >= 3)
		{
			return null;
		}
		return p1 switch
		{
			1 => Library1[p2], 
			2 => Library2[p2], 
			_ => null, 
		};
	}

	public GuildBattleLevelGroupInfo _0024yjb(int p1, int p2)
	{
		GuildBattleLevelGroupInfo[] array = null;
		switch (p1)
		{
		case 1:
			array = Library1;
			break;
		case 2:
			array = Library2;
			break;
		}
		if (array == null)
		{
			return null;
		}
		int num = -1;
		for (int i = 0; i < 3; i++)
		{
			if (array[i].LevelGroupId == p2)
			{
				num = i;
				break;
			}
		}
		if (num == -1 || num == 2)
		{
			return null;
		}
		return array[num + 1];
	}
}
