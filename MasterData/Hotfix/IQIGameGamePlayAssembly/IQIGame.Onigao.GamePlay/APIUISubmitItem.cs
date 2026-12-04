namespace IQIGame.Onigao.GamePlay;

public static class APIUISubmitItem
{
	public static string GetPutInButtonText(bool isSubmitted)
	{
		if (!isSubmitted)
		{
			return UIAPI.GetText(1000218);
		}
		return UIAPI.GetText(1000217);
	}
}
