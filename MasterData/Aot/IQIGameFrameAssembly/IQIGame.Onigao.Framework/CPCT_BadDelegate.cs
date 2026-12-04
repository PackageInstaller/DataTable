using System;

namespace IQIGame.Onigao.Framework;

public class CPCT_BadDelegate : IReusableClass
{
	public Action OnDone;

	public uint MaxStore => 8u;

	public void OnReset()
	{
	}
}
