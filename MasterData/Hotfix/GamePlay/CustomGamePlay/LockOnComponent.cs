using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class LockOnComponent : BaseComponent
{
	public List<LockOnData> LockOnDataList = new List<LockOnData>();

	public override void OnReset()
	{
		CommonObjectPool.Instance().RecycleContainerAllToPool(LockOnDataList);
	}
}
