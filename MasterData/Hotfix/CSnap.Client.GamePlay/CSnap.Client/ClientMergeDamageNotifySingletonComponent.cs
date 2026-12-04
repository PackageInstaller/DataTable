using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

[Game]
[DontSerialize]
[Singleton]
public class ClientMergeDamageNotifySingletonComponent : BaseComponent
{
	public Dictionary<uint, TakeDamageNotify> MergeDamageMap = new Dictionary<uint, TakeDamageNotify>();

	public override void OnReset()
	{
		CommonObjectPool.Instance().RecycleContainerAllToPool(MergeDamageMap);
	}
}
