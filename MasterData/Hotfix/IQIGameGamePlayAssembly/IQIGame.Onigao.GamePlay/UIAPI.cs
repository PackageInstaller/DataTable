namespace IQIGame.Onigao.GamePlay;

public class UIAPI
{
	public static string GetText(int tcid)
	{
		return TableCenter.text.Get(tcid).Text;
	}

	public static string GetResUrl(int resCid)
	{
		return TableCenter.resource.Get(resCid).Url;
	}
}
