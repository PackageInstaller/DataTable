namespace IQIGame.Onigao.GamePlay;

public static class APIUIMail
{
	public static string ExpireTimeStr => UIAPI.GetText(1000137);

	public static string TextLinkTitle(string tilte)
	{
		return $"<color=#676EFF>{tilte}</color>";
	}
}
