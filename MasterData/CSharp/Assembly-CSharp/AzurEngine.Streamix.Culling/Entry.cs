using UnityEngine;

namespace AzurEngine.Streamix.Culling;

public struct Entry(int id, in Bounds bounds)
{
	public int id = id;

	public Bounds bounds = bounds;
}
