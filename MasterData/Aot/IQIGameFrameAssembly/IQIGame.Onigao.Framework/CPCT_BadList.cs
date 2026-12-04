using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class CPCT_BadList : IReusableClass
{
	public List<int> List = new List<int>();

	public uint MaxStore => 8u;

	public void OnReset()
	{
	}
}
