using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompStarCrystalFake : CommonActorCompBase, ICommonActorCompStarCrystal, ICommonActorComp, ICommonActorStarCrystal
{
	public CommonActorCompStarCrystalFake(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public Dictionary<int, int> _0024DOC()
	{
		return new Dictionary<int, int>();
	}

	public int _0024eOC(int _1)
	{
		return 0;
	}

	public int _0024EOC()
	{
		return 0;
	}

	public int _0024fOC(int _1, int _1)
	{
		return 0;
	}

	public void _0024FOC(Action _1)
	{
	}
}
