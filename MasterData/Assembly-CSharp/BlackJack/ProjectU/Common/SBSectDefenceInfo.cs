using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceInfo
{
	[CompilerGenerated]
	private SBSectDefencePlayerInfo _0024aPA;

	public Dictionary<int, SBSectCityDefenceInfo> CityDefenceInfos = new Dictionary<int, SBSectCityDefenceInfo>();

	public SBSectDefencePlayerInfo PlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024aPA;
		}
		[CompilerGenerated]
		set
		{
			_0024aPA = value;
		}
	}

	public SBSectDefenceInfo _0024plb()
	{
		SBSectDefenceInfo sBSectDefenceInfo = new SBSectDefenceInfo();
		if (PlayerInfo != null)
		{
			sBSectDefenceInfo.PlayerInfo = PlayerInfo._0024llb();
		}
		foreach (SBSectCityDefenceInfo value in CityDefenceInfos.Values)
		{
			SBSectCityDefenceInfo sBSectCityDefenceInfo = value._0024Nlb();
			sBSectDefenceInfo.CityDefenceInfos.Add(sBSectCityDefenceInfo.Id, sBSectCityDefenceInfo);
		}
		return sBSectDefenceInfo;
	}

	public void _0024Plb(int _1)
	{
		foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in CityDefenceInfos)
		{
			cityDefenceInfo.Value._0024olb(_1);
		}
	}

	public int _0024qlb(int _1, int _1)
	{
		if (!CityDefenceInfos.TryGetValue(_1, out var value))
		{
			return 0;
		}
		if (PlayerInfo.IsRobot)
		{
			if (!int.TryParse(PlayerInfo.UserId, out var result))
			{
				return 0;
			}
			ConfigDataSelfBuildSectRobotDefenceInfo configDataSelfBuildSectRobotDefenceInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectRobotDefenceInfo(result);
			if (configDataSelfBuildSectRobotDefenceInfo == null)
			{
				return 0;
			}
			foreach (int city in configDataSelfBuildSectRobotDefenceInfo.CityList)
			{
				ConfigDataSBSectRobotCityInfo configDataSBSectRobotCityInfo = ConfigDataLoader.Instance.GetConfigDataSBSectRobotCityInfo(city);
				if (configDataSBSectRobotCityInfo.CityID != _1 || configDataSBSectRobotCityInfo.LevelBattlePowers == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> levelBattlePower in configDataSBSectRobotCityInfo.LevelBattlePowers)
				{
					if (levelBattlePower.Key == _1)
					{
						return levelBattlePower.Value;
					}
				}
			}
			return 0;
		}
		int num = 0;
		foreach (SBSectDefenceCharInfo charInfo in value.CharInfos)
		{
			num += charInfo.InstanceInfo.m_battlePower;
		}
		return num;
	}
}
