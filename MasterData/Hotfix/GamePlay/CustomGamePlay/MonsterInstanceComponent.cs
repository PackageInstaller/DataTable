using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class MonsterInstanceComponent : BaseComponent
{
	public HashSet<uint> MonsterSet = new HashSet<uint>(100);

	public override void OnReset()
	{
		MonsterSet.Clear();
	}
}
