using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.OperatorLog;

public class GetDelegateMissionDetail
{
	public int queue;

	public int times;

	public List<DelegateMissionActorInfo> heros = new List<DelegateMissionActorInfo>();

	public GetDelegateMissionDetail(int p1, int p2, IEnumerable<int> p3, IGamePlayerCompCharacterBase p4)
	{
		queue = p1;
		times = p2;
		foreach (int item in p3)
		{
			IStaticActor staticActor = p4._0024snD(item);
			if (staticActor != null)
			{
				heros.Add(new DelegateMissionActorInfo(item, staticActor._0024WgC(), staticActor._0024AKC()));
			}
		}
	}
}
