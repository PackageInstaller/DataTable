namespace IQIGame.Onigao.GamePlay;

public static class APICommonScenePlay
{
	public const int BubbleShowSound = 990002;

	public const int MonsterInAlertSound = 991001;

	public const int MonsterAlertToWarnSound = 991002;

	public const int MonsterChaseBGM = 991003;

	public const int BuddyNormalPetShowEffect = 100032;

	public const int PlayerLevelUpEffect = 100062;

	public static int GetDropItemArriveSound(int quality)
	{
		return quality switch
		{
			1 => 990001, 
			2 => 990004, 
			3 => 990005, 
			4 => 990006, 
			5 => 990007, 
			_ => 990001, 
		};
	}
}
