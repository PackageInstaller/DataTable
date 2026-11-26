using AzurEngine.Streamix.Core;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public struct DiagnosticInstanceEntry
{
	public InstanceHandle Handle;

	public int ArchetypeId;

	public int LodIndex;

	public bool IsVisibleInViewport;

	public float DistanceToCamera;

	public Bounds WorldBounds;

	public string Name;

	public string PrefabName;
}
