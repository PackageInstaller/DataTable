using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SelfBuildSectSeasonHelper
{
	public static SBSectSeasonStage _0024rLb(ConfigDataSelfBuildSectSeasonInfo p1, DateTime p2, DateTime p3)
	{
		if (p1 == null)
		{
			return SBSectSeasonStage.OffDuty;
		}
		DateTime now = DateTime.Now;
		if (now >= p1.StartDate && now < p1.SeasonRewardProtectDate)
		{
			if (now >= p2 && now < p3 && p3 < p1.SeasonRewardProtectDate)
			{
				return SBSectSeasonStage.WeekRewardProtect;
			}
			return SBSectSeasonStage.Battle;
		}
		if (now >= p1.SeasonRewardProtectDate && now < p1.RewardStartDate)
		{
			return SBSectSeasonStage.SeasonRewardProtect;
		}
		if (now >= p1.RewardStartDate && now < p1.RewardEndDate)
		{
			return SBSectSeasonStage.SBSectReward;
		}
		if (now >= p1.RewardEndDate)
		{
			_ = now < p1.FinishDate;
			return SBSectSeasonStage.OffDuty;
		}
		return SBSectSeasonStage.OffDuty;
	}

	public static bool _0024RLb(SBSectSeasonStage p1)
	{
		if (p1 == SBSectSeasonStage.Battle)
		{
			return true;
		}
		return false;
	}

	public static bool _0024sLb(SBSectSeasonStage p1)
	{
		if (p1 >= SBSectSeasonStage.Battle && p1 < SBSectSeasonStage.SBSectReward)
		{
			return true;
		}
		return false;
	}

	public static bool _0024SLb(SBSectSeasonStage p1)
	{
		return p1 != SBSectSeasonStage.OffDuty;
	}

	public static bool _0024tLb(SBSectSeasonStage p1)
	{
		return p1 == SBSectSeasonStage.SeasonRewardProtect;
	}

	public static bool _0024TLb(SBSectSeasonStage p1)
	{
		return p1 == SBSectSeasonStage.SBSectReward;
	}

	public static bool _0024uLb(DateTime p1)
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectSeasonInfo())
		{
			ConfigDataSelfBuildSectSeasonInfo value = item.Value;
			if (value.StartDate <= p1 && p1 < value.RewardStartDate)
			{
				return true;
			}
		}
		return false;
	}
}
