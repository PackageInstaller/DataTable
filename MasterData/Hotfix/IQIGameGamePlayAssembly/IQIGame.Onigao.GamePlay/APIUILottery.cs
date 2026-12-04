using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUILottery
{
	public const int Notice_RunOutOfDailyCount = 20124;

	public const int Notice_RunOutOfDailyCount10 = 20125;

	public const int Notice_BuyCostItemConfirm = 20129;

	public static List<int> assetBarItems = new List<int> { 101, 102 };

	public const int QuitLotterySceneDelay = 3700;

	public static readonly float[] SceneSoulEffectDelay = new float[10] { 3.5f, 0.3f, 0.3f, 0.3f, 0.3f, 0.3f, 0.3f, 0.3f, 0.3f, 0.3f };

	public static readonly Dictionary<int, int> lotteryMallMap = new Dictionary<int, int>
	{
		{ 1, 1010403002 },
		{ 2, 1010403001 },
		{ 10001, 1010403002 },
		{ 10003, 1010403002 },
		{ 20001, 1010403001 },
		{ 20003, 1010403001 }
	};

	public const int BGMAudioCid = 103;

	public static readonly int LotteryEquip = 20003;

	public static readonly int LotteryHero = 10003;

	public const float FirstModelDelay = 6.5f;

	public const float ModelInterval = 0.3f;

	public const float ModelEffectDelay = 1f;

	public const float ReturnFadeDuration = 0.5f;

	public const int RedrawInsufficientNotice = 20183;

	public const int GoldQuality = 5;

	public const int GoldOpeningCommonWeight = 9;

	public const int GoldOpeningRareWeight = 0;

	public const int SceneLoadingPrefab = 100064;

	public const int GoldModelEffectResourceId = 100042;

	public const int PurpleModelEffectResourceId = 100043;

	public const int BlueModelEffectResourceId = 100044;

	public static string GetOpeningVideoPath(bool hasGold)
	{
		if (!hasGold)
		{
			return "Lottery/Lottery_01";
		}
		if (UnityEngine.Random.Range(0, 9) >= 9)
		{
			return "Lottery/Lottery_01";
		}
		return "Lottery/Lottery_01";
	}

	public static int GetModelEffectResourceId(int quality)
	{
		if (quality >= 5)
		{
			return 100042;
		}
		return quality switch
		{
			4 => 100043, 
			3 => 100044, 
			_ => 0, 
		};
	}

	public static string GetPoolTypeName(int type)
	{
		return type switch
		{
			1 => UIAPI.GetText(1000132), 
			2 => UIAPI.GetText(1000133), 
			_ => "Error", 
		};
	}

	public static string GetVideoPath1()
	{
		return "Lottery/Lottery_02";
	}

	public static string GetVideoPath2(int quality)
	{
		if (quality == 5)
		{
			return "Lottery/Lottery_03";
		}
		return "Lottery/Lottery_01";
	}

	public static string GetSceneName()
	{
		return "Maincity_Lottery";
	}

	public static int GetEffectResId(int quality)
	{
		return quality switch
		{
			5 => 100042, 
			4 => 100043, 
			3 => 100044, 
			_ => 100045, 
		};
	}

	public static Color GetModelMatColor(int quality)
	{
		return quality switch
		{
			5 => new Color(149f / 256f, 71f / 128f, 55f / 128f), 
			4 => new Color(37f / 64f, 55f / 128f, 75f / 128f), 
			3 => new Color(55f / 128f, 31f / 64f, 149f / 256f), 
			_ => new Color(13f / 32f, 147f / 256f, 51f / 128f), 
		};
	}

	public static string GetDailyCountText(int todayCount, int dailyCount)
	{
		return string.Format(UIAPI.GetText(1000134), Math.Max(dailyCount - todayCount, 0));
	}

	public static string GetLotteryToggleTagBg(int insureId)
	{
		return insureId switch
		{
			1 => "Res/05_Images/Sprite/UIlottery/Lottery/UILottery_Tag_01.png", 
			2 => "Res/05_Images/Sprite/UIlottery/Lottery/UILottery_Tag_01.png", 
			_ => "Res/05_Images/Sprite/UIlottery/Lottery/UILottery_Tag_02.png", 
		};
	}
}
