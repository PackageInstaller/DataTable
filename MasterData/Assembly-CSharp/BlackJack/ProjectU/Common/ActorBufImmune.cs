using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufImmune : ActorBufBase
{
	public ActorBufImmune(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public IEnumerable<BufCategory> _0024yp()
	{
		return m_confInfo.FuncParams.Cast<BufCategory>();
	}
}
