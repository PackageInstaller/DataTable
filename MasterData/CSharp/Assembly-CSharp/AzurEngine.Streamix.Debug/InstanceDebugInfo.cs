using System;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

[Serializable]
public struct InstanceDebugInfo
{
	public int InstanceId;

	public int Generation;

	public int ArchetypeId;

	public int ProxyId;

	public string PrefabName;

	public string PrefabHash;

	public string Name;

	public int LodIndex;

	public bool ShouldDraw;

	public bool IsVisibleInViewport;

	public bool IsVisibleInShadow;

	public Vector3 Position;

	public Quaternion Rotation;

	public Vector3 Scale;

	public Bounds WorldBounds;

	public int ShaderOverrideIndex;

	public int ShaderOverrideGeneration;

	public string ShaderOverrideSummary;

	public string KeywordSummary;
}
