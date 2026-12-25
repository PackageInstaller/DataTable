namespace BlackJack.BJFramework.Runtime.UI;

public class UIIntent
{
	public string TargetTaskName { get; private set; }

	public string TargetMode { get; set; }

	public UIIntent(string p1, string p2 = null)
	{
		TargetTaskName = p1;
		TargetMode = p2;
	}
}
