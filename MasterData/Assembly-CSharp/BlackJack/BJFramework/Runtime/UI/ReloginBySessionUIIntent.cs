using System;

namespace BlackJack.BJFramework.Runtime.UI;

public class ReloginBySessionUIIntent : UIIntent
{
	public Action m_onReloginSuccessCallBack;

	public ReloginBySessionUIIntent(string p1, Action p2, string p3 = "WaitForReloginConfirm")
		: base(p1, p3)
	{
		m_onReloginSuccessCallBack = p2;
	}
}
