using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompStarCrystalFake : CommonActorCompBase, ICommonActorCompStarCrystal, ICommonActorComp, ICommonActorStarCrystal
{
	public CommonActorCompStarCrystalFake(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public Dictionary<int, int> _0024cPC()
	{
		return new Dictionary<int, int>();
	}

	public int _0024CPC(int p1)
	{
		return 0;
	}

	public int _0024dPC()
	{
		return 0;
	}

	public int _0024DPC(int p1, int p2)
	{
		return 0;
	}

	public void _0024ePC(Action p1)
	{
	}
}
