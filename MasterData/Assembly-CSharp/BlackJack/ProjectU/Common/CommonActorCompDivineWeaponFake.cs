using System;
using System.Collections.Generic;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompDivineWeaponFake : CommonActorCompBase, ICommonActorCompDivineWeapon, ICommonActorComp, ICommonActorDivineWeapon, IBufProvider
{
	public CommonActorCompDivineWeaponFake(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.DivineWeapon;
	}

	public IEnumerable<int> _0024JoC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	public void _0024bpC(CharacterDivineWeaponEnhanceUnitInfo p1)
	{
	}

	public int _0024BpC()
	{
		return 0;
	}

	public void _0024cpC(Action p1)
	{
	}

	public void _0024CpC(Action p1)
	{
	}

	public void _0024dpC()
	{
	}

	public int _0024ApC()
	{
		return 0;
	}
}
