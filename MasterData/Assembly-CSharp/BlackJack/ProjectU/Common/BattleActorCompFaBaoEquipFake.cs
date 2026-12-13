using System.Collections.Generic;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompFaBaoEquipFake : BattleActorCompBase, IBattleActorCompFaBaoEquip, IBattleActorComp, ICommonActorComp, IBattleActorFaBaoEquip, IBattleActorEquipByEnv
{
	public BattleActorCompFaBaoEquipFake(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		return true;
	}

	public Fix64 _0024kV()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024KV()
	{
		return Fix64.Zero;
	}

	public void _0024okC(int _1, IEnumerable<BattleActorFaBao> _1)
	{
	}
}
