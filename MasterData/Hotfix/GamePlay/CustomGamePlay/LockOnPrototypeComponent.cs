using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class LockOnPrototypeComponent : BaseComponent
{
	public Dictionary<ELockOnExecuteType, ILockOnBase> LockOnPrototypeDict = new Dictionary<ELockOnExecuteType, ILockOnBase>();

	public override void OnReset()
	{
		ResetDict(LockOnPrototypeDict);
		LockOnPrototypeDict.Clear();
	}

	private void ResetDict(Dictionary<ELockOnExecuteType, ILockOnBase> dict)
	{
		foreach (var (key, _) in dict)
		{
			IResetable obj = dict[key] as IResetable;
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		dict.Clear();
	}
}
