using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSBSectOrganType : ActorBufActiveCondBase
{
	private SBSectOrganType _0024dh;

	public ActorBufActiveCondSBSectOrganType(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024dh = (SBSectOrganType)p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (battleActorChar._0024xKC() && battleActorChar._0024YKC() == _0024dh)
		{
			return true;
		}
		return false;
	}
}
