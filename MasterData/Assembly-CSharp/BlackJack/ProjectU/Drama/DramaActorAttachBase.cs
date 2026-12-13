using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Drama;

public class DramaActorAttachBase : DramaBase
{
	public List<KeyValuePair<int, Grid2D>> m_actorPosMap = new List<KeyValuePair<int, Grid2D>>();

	public void AddPos(int _1, Grid2D _1)
	{
		m_actorPosMap.Add(new KeyValuePair<int, Grid2D>(_1, _1));
	}
}
