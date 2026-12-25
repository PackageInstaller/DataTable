using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompWeaponFake : CommonActorCompBase, ICommonActorCompWeapon, ICommonActorComp, ICommonActorWeapon, IBufProvider
{
	public CommonActorCompWeaponFake(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public WeaponInstanceInfo _0024Iv()
	{
		return null;
	}

	public void _0024jv()
	{
	}

	public void _0024VoC(int p1)
	{
	}

	public void _0024woC()
	{
	}

	public void _0024WoC()
	{
	}

	public void _0024xoC()
	{
	}

	public void _0024mjC()
	{
	}

	public void _0024Jv(long p1, SoulItemInfo p2)
	{
	}

	public void _0024LjC(SoulItemInfo p1)
	{
	}

	public int _0024MjC()
	{
		return 1;
	}

	public void _0024kv(long p1)
	{
	}

	public SoulItemInfo _0024XoC(long p1)
	{
		return null;
	}

	public int _0024Kv()
	{
		return 1;
	}

	public int _0024yoC()
	{
		return 0;
	}

	public bool _0024YoC(SoulItemInfo p1, int p2, out int p3)
	{
		p3 = int.MinValue;
		return false;
	}

	public bool _0024zoC(SoulItemInfo p1, int p2, out int p3)
	{
		p3 = int.MinValue;
		return false;
	}

	public void _0024ZoC(SoulItemInfo p1, int p2)
	{
	}

	public void _0024aOC(long p1)
	{
	}

	public void _0024AOC(Action p1)
	{
	}

	public SoulItemInfo[] _0024njC()
	{
		return new SoulItemInfo[3];
	}

	public int _0024NjC()
	{
		return 0;
	}

	public ConfigDataWeaponGradeInfo _0024ojC()
	{
		return null;
	}

	public ConfigDataWeaponGradeInfo _0024OjC(int p1)
	{
		return null;
	}

	public bool _0024pjC()
	{
		return false;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.Weapon;
	}

	public IEnumerable<int> _0024JoC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
