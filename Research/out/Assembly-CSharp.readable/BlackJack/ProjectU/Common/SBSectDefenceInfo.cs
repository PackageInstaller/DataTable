using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceInfo
{
	[CompilerGenerated]
	private SBSectDefencePlayerInfo _0024DQA;

	public Dictionary<int, SBSectCityDefenceInfo> CityDefenceInfos = new Dictionary<int, SBSectCityDefenceInfo>();

	public SBSectDefencePlayerInfo PlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024DQA;
		}
		[CompilerGenerated]
		set
		{
			_0024DQA = value;
		}
	}

	public SBSectDefenceInfo _0024YLb()
	{
		SBSectDefenceInfo sBSectDefenceInfo = new SBSectDefenceInfo();
		if (PlayerInfo != null)
		{
			sBSectDefenceInfo.PlayerInfo = PlayerInfo._0024ULb();
		}
		foreach (SBSectCityDefenceInfo value in CityDefenceInfos.Values)
		{
			SBSectCityDefenceInfo sBSectCityDefenceInfo = value._0024xLb();
			sBSectDefenceInfo.CityDefenceInfos.Add(sBSectCityDefenceInfo.Id, sBSectCityDefenceInfo);
		}
		return sBSectDefenceInfo;
	}

	public void _0024zLb(int p1)
	{
		foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in CityDefenceInfos)
		{
			cityDefenceInfo.Value._0024XLb(p1);
		}
	}

	public int _0024ZLb(int p1, int p2)
	{
		if (!CityDefenceInfos.TryGetValue(p1, out var value))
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
				if (configDataSBSectRobotCityInfo.CityID != p1 || configDataSBSectRobotCityInfo.LevelBattlePowers == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> levelBattlePower in configDataSBSectRobotCityInfo.LevelBattlePowers)
				{
					if (levelBattlePower.Key == p2)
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
