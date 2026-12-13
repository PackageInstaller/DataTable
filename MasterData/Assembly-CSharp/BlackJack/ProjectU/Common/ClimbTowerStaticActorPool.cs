using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerStaticActorPool : StaticActorPoolBase
{
	private IClimbTowerGame _0024vXA;

	public ClimbTowerStaticActorPool(IClimbTowerGame _1)
	{
		_0024vXA = _1;
	}

	public override IEnumerable<IStaticActor> _0024Lld()
	{
		return _0024vXA.GetStaticActors();
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_ClimbTower;
	}
}
