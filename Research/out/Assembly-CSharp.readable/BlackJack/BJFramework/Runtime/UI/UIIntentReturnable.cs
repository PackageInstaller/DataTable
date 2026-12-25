using System.Collections.Generic;

namespace BlackJack.BJFramework.Runtime.UI;

public class UIIntentReturnable : UIIntentCustom
{
	private static List<string> taskStack = new List<string>();

	public UIIntent PrevTaskIntent { get; set; }

	public UIIntentReturnable(UIIntent p1, string p2, string p3 = null)
		: base(p2, p3)
	{
		PrevTaskIntent = p1;
		taskStack.Clear();
		CollapseRetIntent(taskStack);
	}

	public void CollapseRetIntent(List<string> p1)
	{
		p1.Add(TargetTaskName);
		if (p1.Count > 10)
		{
			return;
		}
		int num = 10;
		while (PrevTaskIntent != null && num > 0 && p1.IndexOf(PrevTaskIntent.TargetTaskName) >= 0)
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
			uIIntentReturnable2.CollapseRetIntent(p1);
		}
	}
}
