using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class SummaryExtention
{
	public static UserSummary _0024XIb(this UserSummary p1)
	{
		UserSummary userSummary = new UserSummary
		{
			UserId = p1.UserId,
			Name = p1.Name,
			Level = p1.Level,
			HeadIcon = p1.HeadIcon,
			Online = p1.Online,
			LogoutTime = p1.LogoutTime,
			ChampionCharId = p1.ChampionCharId,
			AllCharBattlePower = p1.AllCharBattlePower,
			CurrChannelId = p1.CurrChannelId,
			GuildName = p1.GuildName,
			PeakArenaPlayOffRank = p1.PeakArenaPlayOffRank,
			PeakArenaFlag = new BitArray(p1.PeakArenaFlag.Bits),
			SBSectPlaqueStyleId = p1.SBSectPlaqueStyleId,
			BattleShowIcon = p1.BattleShowIcon
		};
		foreach (KeyValuePair<CharacterShowSwitchType, bool> item in p1.CharacterShowSwitchState)
		{
			userSummary.CharacterShowSwitchState.set_Item(item.Key, item.Value);
		}
		return userSummary;
	}
}
