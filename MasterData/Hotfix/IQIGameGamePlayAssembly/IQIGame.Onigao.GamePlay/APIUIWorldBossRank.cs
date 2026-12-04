namespace IQIGame.Onigao.GamePlay;

public class APIUIWorldBossRank
{
	public static string GetWorldBossRankRewardIndex(int rankLowerLimit, int rankUpperLimit, int type)
	{
		if (type == 1)
		{
			if (rankLowerLimit == rankUpperLimit)
			{
				return rankUpperLimit.ToString();
			}
			return string.Format($"{rankLowerLimit}\n-\n{rankUpperLimit}");
		}
		return string.Format($"{rankLowerLimit}%\n-\n{rankUpperLimit}%");
	}

	public static string GetWorldBossRankIconPath(int rank, int type)
	{
		if (type == 1)
		{
			return string.Empty;
		}
		if (rank < 11)
		{
			return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossMain_RankLevel_01.png";
		}
		if (rank < 21)
		{
			return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossMain_RankLevel_02.png";
		}
		if (rank < 31)
		{
			return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossMain_RankLevel_04.png";
		}
		if (rank < 41)
		{
			return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossMain_RankLevel_05.png";
		}
		if (rank < 61)
		{
			return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossMain_RankLevel_07.png";
		}
		if (rank < 81)
		{
			return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossMain_RankLevel_08.png";
		}
		return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossMain_RankLevel_11.png";
	}

	public static string GetWorldBossRankBgPath(int rank, int type)
	{
		if (type == 1)
		{
			switch (rank)
			{
			case 1:
				return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossRank_RankBG_01.png";
			case 2:
				return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossRank_RankBG_02.png";
			case 3:
				return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossRank_RankBG_03.png";
			}
		}
		return "Res/05_Images/Sprite/UIWorldBossMain/UIWorldBossRank_RankBG_04.png";
	}

	public static string ShowWorldBossLV(string lv)
	{
		return string.Format("Lv" + lv);
	}
}
