using System;

namespace IQIGame.Onigao.Framework;

public class BetterLinearMap<T> : BetterLinearMapBase<T> where T : class
{
	public BetterLinearMap(int cap = 16)
		: base(cap)
	{
	}

	public uint Add(uint id, T value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		return AddInternal(id, value);
	}
}
