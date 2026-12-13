using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompWeaponFake : CommonActorCompBase, ICommonActorCompWeapon, ICommonActorComp, ICommonActorWeapon, IBufProvider
{
	public CommonActorCompWeaponFake(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public WeaponInstanceInfo _0024Hv()
	{
		return null;
	}

	public void _0024iv()
	{
	}

	public void _0024AjC(int _1)
	{
	}

	public void _0024bjC()
	{
	}

	public void _0024BjC()
	{
	}

	public void _0024cjC()
	{
	}

	public void _0024UDC()
	{
	}

	public void _0024Iv(long _1, SoulItemInfo _1)
	{
	}

	public void _0024uDC(SoulItemInfo _1)
	{
	}

	public int _0024vDC()
	{
		return 1;
	}

	public void _0024jv(long _1)
	{
	}

	public SoulItemInfo _0024CjC(long _1)
	{
		return null;
	}

	public int _0024Jv()
	{
		return 1;
	}

	public int _0024djC()
	{
		return 0;
	}

	public bool _0024DjC(SoulItemInfo _1, int _1, out int _1)
	{
		_1 = int.MinValue;
		return false;
	}

	public bool _0024ejC(SoulItemInfo _1, int _1, out int _1)
	{
		_1 = int.MinValue;
		return false;
	}

	public void _0024EjC(SoulItemInfo _1, int _1)
	{
	}

	public void _0024fjC(long _1)
	{
	}

	public void _0024FjC(Action _1)
	{
	}

	public SoulItemInfo[] _0024VDC()
	{
		return new SoulItemInfo[3];
	}

	public int _0024wDC()
	{
		return 0;
	}

	public ConfigDataWeaponGradeInfo _0024WDC()
	{
		return null;
	}

	public ConfigDataWeaponGradeInfo _0024xDC(int _1)
	{
		return null;
	}

	public bool _0024XDC()
	{
		return false;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.Weapon;
	}

	public IEnumerable<int> _0024OIC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
