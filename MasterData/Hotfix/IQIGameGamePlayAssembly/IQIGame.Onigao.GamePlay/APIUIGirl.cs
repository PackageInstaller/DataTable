using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIGirl
{
	public const float TipsDuration = 1f;

	public const int GiftItemNotEnoughNotice = 20108;

	public const int GiveGiftCountMaxNotice = 20107;

	public const int HeroFateTrajectoryNotEnoughNotice = 20128;

	public const int NewMemoryLock = 20123;

	public const int NoticeAcceptPlotChapterQuest = 20135;

	public const int SoulMemoryNotOpenNotice = 20138;

	public const string MemoryBookPageFlipDownAnim = "R2L";

	public const string MemoryBookPageFlipUpAnim = "L2R";

	public const float MemoryBookPageFlipDuration = 1.4f;

	public const float MemoryBookFadeDuration = 0.5f;

	public const float MemoryDissolveDuration = 0.5f;

	public static int Notice_SavePosAndScale = 20150;

	public static string TodayGiftExhaustedTips => UIAPI.GetText(1000085);

	public static int MaxFavor => 10;

	public static string QuestionTimer => UIAPI.GetText(1000096);

	public static string GetFavorStageByStyle(int style)
	{
		return style switch
		{
			1 => UIAPI.GetText(1000086), 
			2 => UIAPI.GetText(1000087), 
			3 => UIAPI.GetText(1000088), 
			4 => UIAPI.GetText(1000089), 
			5 => UIAPI.GetText(1000090), 
			_ => "", 
		};
	}

	public static string GetGiftInclination(int inclination)
	{
		return inclination switch
		{
			1 => UIAPI.GetText(1000091), 
			2 => UIAPI.GetText(1000092), 
			3 => UIAPI.GetText(1000093), 
			_ => UIAPI.GetText(1000094), 
		};
	}

	public static string GetGiftInclinationIcon(int inclination)
	{
		return inclination switch
		{
			1 => "Res/05_Images/Sprite/UIGirl/UIGirl_Gift01.png", 
			2 => "Res/05_Images/Sprite/UIGirl/UIGirl_Gift02.png", 
			3 => "Res/05_Images/Sprite/UIGirl/UIGirl_Gift03.png", 
			_ => "", 
		};
	}

	public static string GetFavorabilityBackground(int favorLevel)
	{
		if (favorLevel < 0)
		{
			favorLevel = 0;
		}
		if (favorLevel <= 14)
		{
			return "Res/05_Images/Sprite/UIGirl/UIGirlMian/FavorabilityBg_01.png";
		}
		if (favorLevel <= 30)
		{
			return "Res/05_Images/Sprite/UIGirl/UIGirlMian/FavorabilityBg_02.png";
		}
		return "Res/05_Images/Sprite/UIGirl/UIGirlMian/FavorabilityBg_03.png";
	}

	public static string GetSoulItemFavorBg(int favorLevel)
	{
		if (favorLevel < 0)
		{
			favorLevel = 0;
		}
		if (favorLevel <= 14)
		{
			return "Res/05_Images/Sprite/UIGirl/UIGirlMian/SoulListLvBg_01.png";
		}
		if (favorLevel <= 30)
		{
			return "Res/05_Images/Sprite/UIGirl/UIGirlMian/SoulListLvBg_01.png";
		}
		return "Res/05_Images/Sprite/UIGirl/UIGirlMian/SoulListLvBg_02.png";
	}

	public static string GetHeroFateTrajectoryStage(string soulName, string fateTrajectoryName)
	{
		return string.Format(UIAPI.GetText(1000095), soulName, fateTrajectoryName);
	}

	public static string GetMemoryChapterNum(int lv)
	{
		return lv switch
		{
			0 => "00", 
			1 => "01", 
			2 => "02", 
			3 => "03", 
			4 => "04", 
			5 => "05", 
			6 => "06", 
			7 => "07", 
			8 => "08", 
			9 => "09", 
			_ => lv.ToString(), 
		};
	}

	public static string GetUnlockMemoryEffectPath()
	{
		return "Res/03_Prefabs/Effect/UI_Effect/FX_UI_UIGirlMemory_01.prefab";
	}

	public static string GetBookEffectPath()
	{
		return "Res/03_Prefabs/Effect/UI_Effect/FX_UI_fanbai_zhuanchang.prefab";
	}

	public static Vector2 GetUnianimQuestionPos(int pos)
	{
		if (pos == 1)
		{
			return new Vector2(517f, 87f);
		}
		return new Vector2(820f, 267f);
	}
}
