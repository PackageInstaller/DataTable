using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDetachBufBySelfOnStage : ActorBufDisperseBufBySelf
{
	public ActorBufDetachBufBySelfOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024HmC(IEnumerable<BattleActorBase> p1, IEnumerable<BufCategory> p2, int p3, bool p4, BattleActorChar p5)
	{
		ActorBufTriggerHelper._0024bU(p1, p2, p3, p4: false, p5);
	}
}
