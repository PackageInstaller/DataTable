using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.OperatorLog;

public class GetDelegateMissionDetail
{
	public int queue;

	public int times;

	public List<DelegateMissionActorInfo> heros = new List<DelegateMissionActorInfo>();

	public GetDelegateMissionDetail(int _1, int _1, IEnumerable<int> _1, IGamePlayerCompCharacterBase _1)
	{
		queue = _1;
		times = _1;
		foreach (int item in _1)
		{
			IStaticActor staticActor = _1._0024ahD(item);
			if (staticActor != null)
			{
				heros.Add(new DelegateMissionActorInfo(item, staticActor._0024fbC(), staticActor._0024GfC()));
			}
		}
	}
}
