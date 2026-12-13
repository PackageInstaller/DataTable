using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerStaticActorPool : StaticActorPoolBase
{
	private IClimbTowerGame _0024mZA;

	public ClimbTowerStaticActorPool(IClimbTowerGame _1)
	{
		_0024mZA = _1;
	}

	public override IEnumerable<IStaticActor> _0024OPd()
	{
		return _0024mZA.GetStaticActors();
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_ClimbTower;
	}
}
