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

	public GuildBattleLevelGroupInfo _0024pIb(int _1, int _1)
	{
		if (_1 < 0 || _1 >= 3)
		{
			return null;
		}
		return _1 switch
		{
			1 => Library1[_1], 
			2 => Library2[_1], 
			_ => null, 
		};
	}

	public GuildBattleLevelGroupInfo _0024PIb(int _1, int _1)
	{
		GuildBattleLevelGroupInfo[] array = null;
		switch (_1)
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
			if (array[i].LevelGroupId == _1)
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
