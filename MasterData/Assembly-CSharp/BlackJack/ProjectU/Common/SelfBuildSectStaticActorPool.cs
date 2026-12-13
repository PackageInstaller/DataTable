using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class SelfBuildSectStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompSelfBuildSectBase _0024VZA;

	private readonly IGamePlayerCharacterBase _0024wZA;

	private bool _0024WZA;

	public SelfBuildSectStaticActorPool(IGamePlayerCompSelfBuildSectBase _1, IGamePlayerCharacterBase _1)
	{
		_0024VZA = _1;
		_0024wZA = _1;
	}

	public override IEnumerable<IStaticActor> _0024OPd()
	{
		if (!_0024WZA)
		{
			foreach (IStaticActor item in _0024VZA._0024qle())
			{
				m_staticActors.Add(item);
			}
			_0024WZA = true;
		}
		return m_staticActors;
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_SelfBuildSect;
	}
}
