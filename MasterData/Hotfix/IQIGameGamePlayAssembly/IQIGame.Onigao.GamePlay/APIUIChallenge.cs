using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIChallenge
{
	public static List<int> assetBarItems = new List<int> { 4 };

	public static string originTrialImagePath = "Res/05_Images/Sprite/Share_Main/UIMain_Button_11.png";

	public static string levelPlayTrailImagePath = "Res/05_Images/Sprite/Share_Main/UIMain_Button_11_02.png";

	public static readonly float TweenTime = 0.2f;

	public static readonly int NoticeCid_NoPower = 20093;

	public static readonly int NoticeCid_LevelLock = 20142;

	public static readonly int NoticeCid_EmptyClick = 20109;

	public static readonly int NoticeCid_JumpScene = 20116;

	public static readonly int JumpCid = 10008;

	public static string GetLockDes(int unlockLevel)
	{
		return string.Format(UIAPI.GetText(1000048), unlockLevel);
	}

	public static string GetChallengeLevelLockDes(int unlockLevel)
	{
		return string.Format(UIAPI.GetText(1000049), unlockLevel);
	}

	public static string GetDifficultyTopImage(int difficulty)
	{
		return difficulty switch
		{
			1 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_01_02.png", 
			2 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_01_02.png", 
			3 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_01_02.png", 
			4 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_01_02.png", 
			5 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_02_02.png", 
			6 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_02_02.png", 
			7 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_02_02.png", 
			8 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_03_02.png", 
			9 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_03_02.png", 
			10 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_03_02.png", 
		};
	}

	public static string GetDifficultyBgImage(int difficulty)
	{
		return difficulty switch
		{
			1 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_01_01.png", 
			2 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_01_01.png", 
			3 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_01_01.png", 
			4 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_01_01.png", 
			5 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_02_01.png", 
			6 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_02_01.png", 
			7 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_02_01.png", 
			8 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_03_01.png", 
			9 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_03_01.png", 
			10 => "Res/05_Images/Sprite/UITrial/Challenge/UIChallenge_Difficulty_03_01.png", 
		};
	}
}
