using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class SummonedLifespanComponent : BaseComponent
{
	public Queue<SummonedSpawnInfo> WaitingSpawnEntity = new Queue<SummonedSpawnInfo>();

	public Queue<uint> WaitingDeSpawnEntity = new Queue<uint>();

	public override void OnReset()
	{
		WaitingSpawnEntity.Clear();
		WaitingDeSpawnEntity.Clear();
	}
}
