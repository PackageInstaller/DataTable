using System;

namespace BlackJack.BJFramework.Runtime.UI;

public class ReloginBySessionUIIntent : UIIntent
{
	public Action m_onReloginSuccessCallBack;

	public ReloginBySessionUIIntent(string _1, Action _1, string _1 = "WaitForReloginConfirm")
		: base(_1, _1)
	{
		m_onReloginSuccessCallBack = _1;
	}
}
