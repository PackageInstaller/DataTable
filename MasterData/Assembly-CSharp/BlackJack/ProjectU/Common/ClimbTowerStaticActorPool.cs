using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerStaticActorPool : StaticActorPoolBase
{
	private IClimbTowerGame _0024Jab;

	public ClimbTowerStaticActorPool(IClimbTowerGame p1)
	{
		_0024Jab = p1;
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		return _0024Jab.GetStaticActors();
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_ClimbTower;
	}
}
