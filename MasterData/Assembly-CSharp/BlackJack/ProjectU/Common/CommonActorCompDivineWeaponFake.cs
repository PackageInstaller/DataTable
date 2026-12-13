using System;
using System.Collections.Generic;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompDivineWeaponFake : CommonActorCompBase, ICommonActorCompDivineWeapon, ICommonActorComp, ICommonActorDivineWeapon, IBufProvider
{
	public CommonActorCompDivineWeaponFake(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.DivineWeapon;
	}

	public IEnumerable<int> _0024lnC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	public void _0024CoC(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
	}

	public int _0024doC()
	{
		return 0;
	}

	public void _0024DoC(Action _1)
	{
	}

	public void _0024eoC(Action _1)
	{
	}

	public void _0024EoC()
	{
	}

	public int _0024coC()
	{
		return 0;
	}
}
