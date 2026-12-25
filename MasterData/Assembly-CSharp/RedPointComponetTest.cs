using BlackJack.ProjectU.Common;
using UnityEngine;

public class RedPointComponetTest : RedPointComponent
{
	protected override void OnNotifyChangeNum(RedPointNode p1)
	{
		if (p1.PointNum > 0)
		{
			gameObject.GetComponent<Renderer>().material.color = Color.red;
		}
		else
		{
			gameObject.GetComponent<Renderer>().material.color = Color.white;
		}
		base.OnNotifyChangeNum(p1);
	}
}
