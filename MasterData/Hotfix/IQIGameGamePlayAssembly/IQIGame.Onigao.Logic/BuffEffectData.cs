using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class BuffEffectData : IReusableClass
{
	public EBuffEffectiveType type;

	public BuffEffective effective;

	public int id;

	public List<int> param = new List<int>();

	public List<string> paramStr = new List<string>();

	public BuffEffectiveConfig userData;

	public BuffHandler BuffHandle;

	public uint MaxStore => 3u;

	public void OnReset()
	{
		type = EBuffEffectiveType.Min;
		effective = null;
		id = 0;
		param.Clear();
		paramStr.Clear();
		if (userData != null)
		{
			ClassPool.PutAutoType(userData);
		}
		userData = null;
		BuffHandle = null;
	}
}
