using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class AllConnectedPlayerIdComponent : BaseComponent
{
	public HashSet<uint> AllConnectedPlayerId;

	public override void OnReset()
	{
		AllConnectedPlayerId?.Clear();
	}
}
