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

	public WeaponInstanceInfo _0024hv()
	{
		return null;
	}

	public void _0024Hv()
	{
	}

	public void _0024xnC(int _1)
	{
	}

	public void _0024XnC()
	{
	}

	public void _0024ynC()
	{
	}

	public void _0024YnC()
	{
	}

	public void _0024qiC()
	{
	}

	public void _0024iv(long _1, SoulItemInfo _1)
	{
	}

	public void _0024PiC(SoulItemInfo _1)
	{
	}

	public int _0024QiC()
	{
		return 1;
	}

	public void _0024Iv(long _1)
	{
	}

	public SoulItemInfo _0024znC(long _1)
	{
		return null;
	}

	public int _0024jv()
	{
		return 1;
	}

	public int _0024ZnC()
	{
		return 0;
	}

	public bool _0024aNC(SoulItemInfo _1, int _1, out int _1)
	{
		_1 = int.MinValue;
		return false;
	}

	public bool _0024ANC(SoulItemInfo _1, int _1, out int _1)
	{
		_1 = int.MinValue;
		return false;
	}

	public void _0024bNC(SoulItemInfo _1, int _1)
	{
	}

	public void _0024BNC(long _1)
	{
	}

	public void _0024cNC(Action _1)
	{
	}

	public SoulItemInfo[] _0024riC()
	{
		return new SoulItemInfo[3];
	}

	public int _0024RiC()
	{
		return 0;
	}

	public ConfigDataWeaponGradeInfo _0024siC()
	{
		return null;
	}

	public ConfigDataWeaponGradeInfo _0024SiC(int _1)
	{
		return null;
	}

	public bool _0024tiC()
	{
		return false;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.Weapon;
	}

	public IEnumerable<int> _0024lnC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
