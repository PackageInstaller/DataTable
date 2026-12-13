using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SelfBuildSectSeasonHelper
{
	public static SBSectSeasonStage _0024llb(ConfigDataSelfBuildSectSeasonInfo _1, DateTime _1, DateTime _1)
	{
		if (_1 == null)
		{
			return SBSectSeasonStage.OffDuty;
		}
		DateTime now = DateTime.Now;
		if (now >= _1.StartDate && now < _1.SeasonRewardProtectDate)
		{
			if (now >= _1 && now < _1 && _1 < _1.SeasonRewardProtectDate)
			{
				return SBSectSeasonStage.WeekRewardProtect;
			}
			return SBSectSeasonStage.Battle;
		}
		if (now >= _1.SeasonRewardProtectDate && now < _1.RewardStartDate)
		{
			return SBSectSeasonStage.SeasonRewardProtect;
		}
		if (now >= _1.RewardStartDate && now < _1.RewardEndDate)
		{
			return SBSectSeasonStage.SBSectReward;
		}
		if (now >= _1.RewardEndDate)
		{
			_ = now < _1.FinishDate;
			return SBSectSeasonStage.OffDuty;
		}
		return SBSectSeasonStage.OffDuty;
	}

	public static bool _0024Llb(SBSectSeasonStage _1)
	{
		if (_1 == SBSectSeasonStage.Battle)
		{
			return true;
		}
		return false;
	}

	public static bool _0024mlb(SBSectSeasonStage _1)
	{
		if (_1 >= SBSectSeasonStage.Battle && _1 < SBSectSeasonStage.SBSectReward)
		{
			return true;
		}
		return false;
	}

	public static bool _0024Mlb(SBSectSeasonStage _1)
	{
		return _1 != SBSectSeasonStage.OffDuty;
	}

	public static bool _0024nlb(SBSectSeasonStage _1)
	{
		return _1 == SBSectSeasonStage.SeasonRewardProtect;
	}

	public static bool _0024Nlb(SBSectSeasonStage _1)
	{
		return _1 == SBSectSeasonStage.SBSectReward;
	}

	public static bool _0024olb(DateTime _1)
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectSeasonInfo())
		{
			ConfigDataSelfBuildSectSeasonInfo value = item.Value;
			if (value.StartDate <= _1 && _1 < value.RewardStartDate)
			{
				return true;
			}
		}
		return false;
	}
}
