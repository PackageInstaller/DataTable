namespace BlackJack.BJFramework.Runtime.UI;

public class UIIntent
{
	public string TargetTaskName { get; private set; }

	public string TargetMode { get; set; }

	public UIIntent(string _1, string _1 = null)
	{
		TargetTaskName = _1;
		TargetMode = _1;
	}
}
