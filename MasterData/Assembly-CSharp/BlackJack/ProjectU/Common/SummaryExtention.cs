using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class SummaryExtention
{
	public static UserSummary _0024Rib(this UserSummary _1)
	{
		UserSummary userSummary = new UserSummary
		{
			UserId = _1.UserId,
			Name = _1.Name,
			Level = _1.Level,
			HeadIcon = _1.HeadIcon,
			Online = _1.Online,
			LogoutTime = _1.LogoutTime,
			ChampionCharId = _1.ChampionCharId,
			AllCharBattlePower = _1.AllCharBattlePower,
			CurrChannelId = _1.CurrChannelId,
			GuildName = _1.GuildName,
			PeakArenaPlayOffRank = _1.PeakArenaPlayOffRank,
			PeakArenaFlag = new BitArray(_1.PeakArenaFlag.Bits),
			SBSectPlaqueStyleId = _1.SBSectPlaqueStyleId,
			BattleShowIcon = _1.BattleShowIcon
		};
		foreach (KeyValuePair<CharacterShowSwitchType, bool> item in _1.CharacterShowSwitchState)
		{
			userSummary.CharacterShowSwitchState.set_Item(item.Key, item.Value);
		}
		return userSummary;
	}
}
