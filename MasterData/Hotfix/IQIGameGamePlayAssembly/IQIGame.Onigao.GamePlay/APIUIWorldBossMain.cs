using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class APIUIWorldBossMain
{
	public const int NoticeCid_WorldBossFrequent = 20194;

	public static List<int> assetBarItems = new List<int> { 4, 1 };

	public static string WorldBossResidentActivitiePath = "Res/05_Images/Sprite/Icon_Challenge/Challenge_03.png";

	public static string GetLockDes(int unlockLevel)
	{
		return string.Format(UIAPI.GetText(1000235), unlockLevel);
	}

	public static string ShowWorldBossLV(int lv)
	{
		return string.Format($"Lv{lv}");
	}

	public static string WorldBossResidentDes()
	{
		return UIAPI.GetText(1000236);
	}

	public static string GetWorldBossRankBgPath(int rank, int type)
	{
		if (type == 1)
		{
			switch (rank)
			{
			case 1:
				return "Res/05_Images/Texture/UIBackground/UIWorldBossMain/UIWorldBossMain_SortBg_02.png";
			case 2:
				return "Res/05_Images/Texture/UIBackground/UIWorldBossMain/UIWorldBossMain_SortBg_02.png";
			case 3:
				return "Res/05_Images/Texture/UIBackground/UIWorldBossMain/UIWorldBossMain_SortBg_02.png";
			}
		}
		return "Res/05_Images/Texture/UIBackground/UIWorldBossMain/UIWorldBossMain_SortBg_01.png";
	}
}
