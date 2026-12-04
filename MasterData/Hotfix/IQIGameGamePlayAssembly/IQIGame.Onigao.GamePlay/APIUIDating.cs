namespace IQIGame.Onigao.GamePlay;

public class APIUIDating
{
	public static int Notice_DatingPlaces = 20184;

	public static string GetDatingTimes(int count, int totalCount)
	{
		return string.Format(UIAPI.GetText(1000064), count, totalCount);
	}
}
