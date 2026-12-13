using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssUtility
{
	public static string GetFormatDamageNum(long _1)
	{
		if (_1 < 10000)
		{
			return $"{_1:0.#}";
		}
		if (_1 < 100000000)
		{
			double num = Math.Floor((float)_1 / 1000f) / 10.0;
			string arg = $"{num:0.#}";
			return string.Format(StringTableId.StringTableId_SoulAbyssDamageUnit.GetString(), arg);
		}
		double num2 = Math.Floor((float)_1 / 10000000f) / 10.0;
		string arg2 = $"{num2:0.#}";
		return string.Format(StringTableId.StringTableId_SoulAbyssDamageUnit2.GetString(), arg2);
	}

	public static string FormatDamage(long _1)
	{
		if (_1 < 10000)
		{
			return $"{_1:0.#}";
		}
		if (_1 < 100000000)
		{
			decimal num = (decimal)_1 / 10000m;
			string arg = $"{Math.Truncate(num * 10m) / 10m:0.#}";
			return string.Format(StringTableId.StringTableId_SoulAbyssDamageUnit.GetString(), arg);
		}
		decimal num2 = (decimal)_1 / 100000000m;
		string arg2 = $"{Math.Truncate(num2 * 10m) / 10m:0.#}";
		return string.Format(StringTableId.StringTableId_SoulAbyssDamageUnit.GetString(), arg2);
	}

	public static bool NeedTipRankReset()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		int curRankIndex = ConfigDataAbysslChallengeInfo.Default.CurRankIndex;
		if (GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_AbysslChallenge, 1010, out var ))
		{
			return  != curRankIndex;
		}
		return true;
	}

	public static void SetRankResetData()
	{
		if (GameStaticVar.gamePlayer != null)
		{
			int curRankIndex = ConfigDataAbysslChallengeInfo.Default.CurRankIndex;
			GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_AbysslChallenge, 1010);
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_AbysslChallenge, 1010, curRankIndex);
		}
	}
}
