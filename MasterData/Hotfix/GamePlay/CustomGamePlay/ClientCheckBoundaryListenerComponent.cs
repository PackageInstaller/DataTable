using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class ClientCheckBoundaryListenerComponent : BaseComponent
{
	public HashSet<uint> InnerSet = new HashSet<uint>();

	public void Add(uint _entityId)
	{
		InnerSet.Add(_entityId);
	}

	public void Remove(uint _entityId)
	{
		InnerSet.Remove(_entityId);
	}

	public override void OnReset()
	{
		InnerSet.Clear();
	}
}
