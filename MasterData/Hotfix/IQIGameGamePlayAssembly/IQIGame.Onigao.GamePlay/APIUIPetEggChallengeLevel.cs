namespace IQIGame.Onigao.GamePlay;

public class APIUIPetEggChallengeLevel
{
	public static readonly int NoticeCid_PetEggChallengeLevelLock = 20126;

	public static string PetEggChallengeTimeStr(string time)
	{
		return string.Format(UIAPI.GetText(1000192), time);
	}
}
