using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompStarCrystalFake : CommonActorCompBase, ICommonActorCompStarCrystal, ICommonActorComp, ICommonActorStarCrystal
{
	public CommonActorCompStarCrystalFake(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public Dictionary<int, int> _0024hkC()
	{
		return new Dictionary<int, int>();
	}

	public int _0024HkC(int _1)
	{
		return 0;
	}

	public int _0024ikC()
	{
		return 0;
	}

	public int _0024IkC(int _1, int _1)
	{
		return 0;
	}

	public void _0024jkC(Action _1)
	{
	}
}
