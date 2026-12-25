using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssUtility
{
	public static string GetFormatDamageNum(long p1)
	{
		if (p1 < 10000)
		{
			return $"{p1:0.#}";
		}
		if (p1 < 100000000)
		{
			double num = Math.Floor((float)p1 / 1000f) / 10.0;
			string arg = $"{num:0.#}";
			return string.Format(StringTableId.StringTableId_SoulAbyssDamageUnit.GetString(), arg);
		}
		double num2 = Math.Floor((float)p1 / 10000000f) / 10.0;
		string arg2 = $"{num2:0.#}";
		return string.Format(StringTableId.StringTableId_SoulAbyssDamageUnit2.GetString(), arg2);
	}

	public static string FormatDamage(long p1)
	{
		if (p1 < 10000)
		{
			return $"{p1:0.#}";
		}
		if (p1 < 100000000)
		{
			decimal num = (decimal)p1 / 10000m;
			string arg = $"{Math.Truncate(num * 10m) / 10m:0.#}";
			return string.Format(StringTableId.StringTableId_SoulAbyssDamageUnit.GetString(), arg);
		}
		decimal num2 = (decimal)p1 / 100000000m;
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
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_AbysslChallenge, 1010, out var p))
		{
			return p != curRankIndex;
		}
		return true;
	}

	public static void SetRankResetData()
	{
		if (GameStaticVar.gamePlayer != null)
		{
			int curRankIndex = ConfigDataAbysslChallengeInfo.Default.CurRankIndex;
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_AbysslChallenge, 1010);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_AbysslChallenge, 1010, curRankIndex);
		}
	}
}
