using System;
using UnityEngine;

namespace Flux;

[Serializable]
public struct XCRange
{
	[SerializeField]
	private int _start;

	[SerializeField]
	private int _end;

	public int Start
	{
		get
		{
			return _start;
		}
		set
		{
			_start = value;
		}
	}

	public int End
	{
		get
		{
			return _end;
		}
		set
		{
			_end = value;
		}
	}

	public int Length
	{
		get
		{
			return _end - _start;
		}
		set
		{
			End = _start + value;
		}
	}

	public XCRange(int start, int end)
	{
		_start = start;
		_end = end;
	}

	public int Cull(int i)
	{
		return Mathf.Clamp(i, _start, _end);
	}

	public bool Contains(int i)
	{
		if (i >= _start)
		{
			return i <= _end;
		}
		return false;
	}

	public bool ContainsExclusive(int i)
	{
		if (i > _start)
		{
			return i < _end;
		}
		return false;
	}

	public bool Collides(XCRange range)
	{
		if (_start < range._end)
		{
			return _end > range._start;
		}
		return false;
	}

	public bool Overlaps(XCRange range)
	{
		if (range.End >= _start)
		{
			return range.Start <= _end;
		}
		return false;
	}

	public override string ToString()
	{
		return $"[{_start}; {_end}]";
	}
}
