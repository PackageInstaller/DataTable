using System.Collections.Generic;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompFaBaoEquipFake : BattleActorCompBase, IBattleActorCompFaBaoEquip, IBattleActorComp, ICommonActorComp, IBattleActorFaBaoEquip, IBattleActorEquipByEnv
{
	public BattleActorCompFaBaoEquipFake(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		return true;
	}

	public Fix64 _0024lV()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024LV()
	{
		return Fix64.Zero;
	}

	public void _0024jPC(int p1, IEnumerable<BattleActorFaBao> p2)
	{
	}
}
