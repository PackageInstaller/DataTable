using System;

namespace IQIGame.Onigao.Framework;

public class BetterLinearAutoIdMap<T> : BetterLinearMapBase<T> where T : class
{
	protected uint _idGenerator;

	public BetterLinearAutoIdMap(int cap = 16)
		: base(cap)
	{
	}

	public override void Clear()
	{
		base.Clear();
		_idGenerator = 0u;
	}

	protected virtual uint GenerateId()
	{
		do
		{
			_idGenerator++;
		}
		while (_idGenerator == 0 || _indexMaping.ContainsKey(_idGenerator));
		return _idGenerator;
	}

	public uint Add(T value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		uint id = GenerateId();
		return AddInternal(id, value);
	}
}
