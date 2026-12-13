using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDetachBufBySelfOnStage : ActorBufDisperseBufBySelf
{
	public ActorBufDetachBufBySelfOnStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024NGC(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1)
	{
		ActorBufTriggerHelper._0024aU(_1, _1, _1, _1, _1);
	}
}
