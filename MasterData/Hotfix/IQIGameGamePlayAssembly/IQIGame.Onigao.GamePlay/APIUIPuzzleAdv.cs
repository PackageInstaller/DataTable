namespace IQIGame.Onigao.GamePlay;

public static class APIUIPuzzleAdv
{
	public const int BackNotice = 20112;

	public const int CloseTipNotice = 20114;

	public const int TalkType_Talk = 1;

	public const int TalkType_Option = 2;

	public const int TalkType_Item = 3;

	public static string GetOptionLockStr(string clueName)
	{
		return string.Format(UIAPI.GetText(1000195), clueName);
	}
}
