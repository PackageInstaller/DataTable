using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class SelfBuildSectStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompSelfBuildSectBase _0024tab;

	private readonly IGamePlayerCharacterBase _0024Tab;

	private bool _0024uab;

	public SelfBuildSectStaticActorPool(IGamePlayerCompSelfBuildSectBase p1, IGamePlayerCharacterBase p2)
	{
		_0024tab = p1;
		_0024Tab = p2;
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		if (!_0024uab)
		{
			foreach (IStaticActor item in _0024tab._0024fMe())
			{
				m_staticActors.Add(item);
			}
			_0024uab = true;
		}
		return m_staticActors;
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_SelfBuildSect;
	}
}
