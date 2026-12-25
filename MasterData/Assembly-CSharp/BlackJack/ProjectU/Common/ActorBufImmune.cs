using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufImmune : ActorBufBase
{
	public ActorBufImmune(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public IEnumerable<BufCategory> _0024yp()
	{
		return m_confInfo.FuncParams.Cast<BufCategory>();
	}
}
