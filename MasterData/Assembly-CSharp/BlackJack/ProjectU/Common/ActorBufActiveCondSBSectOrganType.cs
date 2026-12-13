using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSBSectOrganType : ActorBufActiveCondBase
{
	private SBSectOrganType _0024dh;

	public ActorBufActiveCondSBSectOrganType(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024dh = (SBSectOrganType)_1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar._0024dFC() && battleActorChar._0024EFC() == _0024dh)
		{
			return true;
		}
		return false;
	}
}
