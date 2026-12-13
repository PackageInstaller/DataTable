using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanActorInfo
{
	[CompilerGenerated]
	private int _0024zWA;

	[CompilerGenerated]
	private bool _0024ZWA;

	public List<int> Skills = new List<int>();

	public List<int> PassiveSkills = new List<int>();

	private List<int> _0024axA = new List<int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024zWA;
		}
		[CompilerGenerated]
		set
		{
			_0024zWA = value;
		}
	}

	public bool CanUse
	{
		[CompilerGenerated]
		get
		{
			return _0024ZWA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZWA = value;
		}
	}

	public void _0024vnb(IEnumerable<int> _1)
	{
		_0024axA.Clear();
		_0024axA.AddRange(_1);
	}

	public IEnumerable<int> _0024Vnb()
	{
		foreach (int item in _0024axA)
		{
			yield return item;
		}
	}

	public int _0024wnb(ushort _1)
	{
		if (_0024axA.Count <= _1)
		{
			return 0;
		}
		return _0024axA.get_Item((int)_1);
	}

	public bool _0024Wnb(int _1, ushort _1)
	{
		ushort num = 2;
		if (_1 >= num)
		{
			return false;
		}
		int num2 = _1 - _0024axA.Count + 1;
		if (num2 > 0)
		{
			_0024axA.AddRange(Enumerable.Repeat(0, num2));
		}
		_0024axA.set_Item((int)_1, _1);
		return true;
	}

	public void _0024xnb(ushort _1)
	{
		if (_0024axA.Count > _1)
		{
			_0024axA.set_Item((int)_1, 0);
		}
	}

	public void _0024Xnb(int _1)
	{
		for (int i = 0; i < _0024axA.Count; i++)
		{
			if (_0024axA.get_Item(i) == _1)
			{
				_0024axA.set_Item(i, 0);
				break;
			}
		}
	}
}
