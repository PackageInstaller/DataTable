using System.Collections.Generic;

namespace BlackJack.BJFramework.Runtime.UI;

public class UIIntentReturnable : UIIntentCustom
{
	private static List<string> taskStack = new List<string>();

	public UIIntent PrevTaskIntent { get; set; }

	public UIIntentReturnable(UIIntent _1, string _1, string _1 = null)
		: base(_1, _1)
	{
		PrevTaskIntent = _1;
		taskStack.Clear();
		CollapseRetIntent(taskStack);
	}

	public void CollapseRetIntent(List<string> _1)
	{
		_1.Add(TargetTaskName);
		if (_1.Count > 10)
		{
			return;
		}
		int num = 10;
		while (PrevTaskIntent != null && num > 0 && _1.IndexOf(PrevTaskIntent.TargetTaskName) >= 0)
		{
			if (PrevTaskIntent is UIIntentReturnable uIIntentReturnable)
			{
				PrevTaskIntent = uIIntentReturnable.PrevTaskIntent;
			}
			else
			{
				PrevTaskIntent = null;
			}
			num--;
		}
		if (PrevTaskIntent != null && PrevTaskIntent is UIIntentReturnable uIIntentReturnable2)
		{
			uIIntentReturnable2.CollapseRetIntent(_1);
		}
	}
}
