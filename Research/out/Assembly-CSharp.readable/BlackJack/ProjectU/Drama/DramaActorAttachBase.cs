using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Drama;

public class DramaActorAttachBase : DramaBase
{
	public List<KeyValuePair<int, Grid2D>> m_actorPosMap = new List<KeyValuePair<int, Grid2D>>();

	public void AddPos(int p1, Grid2D p2)
	{
		m_actorPosMap.Add(new KeyValuePair<int, Grid2D>(p1, p2));
	}
}
