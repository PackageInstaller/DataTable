using System;
using System.Collections.Generic;
using Pathfinding.WindowsStore;

namespace Pathfinding.Serialization;

public class GraphMeta
{
	public Version version;

	public int graphs;

	public List<string> guids;

	public List<string> typeNames;

	public Type GetGraphType(int i)
	{
		if (string.IsNullOrEmpty(typeNames.get_Item(i)))
		{
			return null;
		}
		Type type = WindowsStoreCompatibility.GetTypeInfo(typeof(AstarPath)).Assembly.GetType(typeNames.get_Item(i));
		if (!object.Equals(type, null))
		{
			return type;
		}
		throw new Exception("No graph of type '" + typeNames.get_Item(i) + "' could be created, type does not exist");
	}
}
