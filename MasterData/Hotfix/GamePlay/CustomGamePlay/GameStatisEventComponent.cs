using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class GameStatisEventComponent : BaseComponent
{
	public List<IGameEventHandler>[] ProcessEventList = new List<IGameEventHandler>[26];

	public override void OnReset()
	{
		int num = 26;
		for (int i = 0; i < num; i++)
		{
			CommonObjectPool.Instance().RecycleContainerAllToPool(ProcessEventList[i]);
		}
	}
}
