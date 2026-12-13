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

	public BufSrcType _0024oIC()
	{
		return BufSrcType.DivineWeapon;
	}

	public IEnumerable<int> _0024OIC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	public void _0024gJC(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
	}

	public int _0024GJC()
	{
		return 0;
	}

	public void _0024hJC(Action _1)
	{
	}

	public void _0024HJC(Action _1)
	{
	}

	public void _0024iJC()
	{
	}

	public int _0024FJC()
	{
		return 0;
	}
}
