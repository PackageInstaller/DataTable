using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AppendBuffData : IResetable
{
	public Dictionary<int, BuffBase> buffInstanceDict = new Dictionary<int, BuffBase>(8);

	public List<BuffBase> buffInstanceList = new List<BuffBase>(8);

	public List<int> ExtraPropertyChangeList = new List<int>(8);

	public void Reset()
	{
		for (int i = 0; i < buffInstanceList.Count; i++)
		{
			BuffBase obj = buffInstanceList[i];
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		buffInstanceList.Clear();
		buffInstanceDict.Clear();
		ExtraPropertyChangeList.Clear();
	}
}
