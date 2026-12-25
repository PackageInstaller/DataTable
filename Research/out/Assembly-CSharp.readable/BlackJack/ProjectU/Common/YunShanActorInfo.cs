using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanActorInfo
{
	[CompilerGenerated]
	private int _0024UxA;

	[CompilerGenerated]
	private bool _0024vxA;

	public List<int> Skills = new List<int>();

	public List<int> PassiveSkills = new List<int>();

	private List<int> _0024VxA = new List<int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024UxA;
		}
		[CompilerGenerated]
		set
		{
			_0024UxA = value;
		}
	}

	public bool CanUse
	{
		[CompilerGenerated]
		get
		{
			return _0024vxA;
		}
		[CompilerGenerated]
		set
		{
			_0024vxA = value;
		}
	}

	public void _0024bob(IEnumerable<int> p1)
	{
		_0024VxA.Clear();
		_0024VxA.AddRange(p1);
	}

	public IEnumerable<int> _0024Bob()
	{
		foreach (int item in _0024VxA)
		{
			yield return item;
		}
	}

	public int _0024cob(ushort p1)
	{
		if (_0024VxA.Count <= p1)
		{
			return 0;
		}
		return _0024VxA.get_Item((int)p1);
	}

	public bool _0024Cob(int p1, ushort p2)
	{
		ushort num = 2;
		if (p2 >= num)
		{
			return false;
		}
		int num2 = p2 - _0024VxA.Count + 1;
		if (num2 > 0)
		{
			_0024VxA.AddRange(Enumerable.Repeat(0, num2));
		}
		_0024VxA.set_Item((int)p2, p1);
		return true;
	}

	public void _0024dob(ushort p1)
	{
		if (_0024VxA.Count > p1)
		{
			_0024VxA.set_Item((int)p1, 0);
		}
	}

	public void _0024Dob(int p1)
	{
		for (int i = 0; i < _0024VxA.Count; i++)
		{
			if (_0024VxA.get_Item(i) == p1)
			{
				_0024VxA.set_Item(i, 0);
				break;
			}
		}
	}
}
