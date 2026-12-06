namespace GameLogic.Helper;

public class GotoWeb : FuncGoto
{
	private string _web = string.Empty;

	public bool CheckOpen()
	{
		return !string.IsNullOrEmpty(_web);
	}

	public GotoWeb(string path)
	{
		_web = path;
	}

	public void GotoPage()
	{
		ChannelSDKBridge.OpenURL(_web);
	}

	public void Dispose()
	{
		_web = string.Empty;
	}
}
