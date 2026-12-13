using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanActorInfo
{
	[CompilerGenerated]
	private int _0024ivA;

	[CompilerGenerated]
	private bool _0024IvA;

	public List<int> Skills = new List<int>();

	public List<int> PassiveSkills = new List<int>();

	private List<int> _0024jvA = new List<int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024ivA;
		}
		[CompilerGenerated]
		set
		{
			_0024ivA = value;
		}
	}

	public bool CanUse
	{
		[CompilerGenerated]
		get
		{
			return _0024IvA;
		}
		[CompilerGenerated]
		set
		{
			_0024IvA = value;
		}
	}

	public void _0024Rnb(IEnumerable<int> _1)
	{
		_0024jvA.Clear();
		_0024jvA.AddRange(_1);
	}

	public IEnumerable<int> _0024snb()
	{
		foreach (int item in _0024jvA)
		{
			yield return item;
		}
	}

	public int _0024Snb(ushort _1)
	{
		if (_0024jvA.Count <= _1)
		{
			return 0;
		}
		return _0024jvA.get_Item((int)_1);
	}

	public bool _0024tnb(int _1, ushort _1)
	{
		ushort num = 2;
		if (_1 >= num)
		{
			return false;
		}
		int num2 = _1 - _0024jvA.Count + 1;
		if (num2 > 0)
		{
			_0024jvA.AddRange(Enumerable.Repeat(0, num2));
		}
		_0024jvA.set_Item((int)_1, _1);
		return true;
	}

	public void _0024Tnb(ushort _1)
	{
		if (_0024jvA.Count > _1)
		{
			_0024jvA.set_Item((int)_1, 0);
		}
	}

	public void _0024unb(int _1)
	{
		for (int i = 0; i < _0024jvA.Count; i++)
		{
			if (_0024jvA.get_Item(i) == _1)
			{
				_0024jvA.set_Item(i, 0);
				break;
			}
		}
	}
}
