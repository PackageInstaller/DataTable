using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class SelfBuildSectStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompSelfBuildSectBase _0024CyA;

	private readonly IGamePlayerCharacterBase _0024dyA;

	private bool _0024DyA;

	public SelfBuildSectStaticActorPool(IGamePlayerCompSelfBuildSectBase _1, IGamePlayerCharacterBase _1)
	{
		_0024CyA = _1;
		_0024dyA = _1;
	}

	public override IEnumerable<IStaticActor> _0024Lld()
	{
		if (!_0024DyA)
		{
			foreach (IStaticActor item in _0024CyA._0024efe())
			{
				m_staticActors.Add(item);
			}
			_0024DyA = true;
		}
		return m_staticActors;
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_SelfBuildSect;
	}
}
