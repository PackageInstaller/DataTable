using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Rendering.InstancedObjects;

internal readonly struct InstanceRenderBatchKey(in InstanceRenderPartData renderPart) : IEquatable<InstanceRenderBatchKey>
{
	public readonly Mesh Mesh = renderPart.Mesh;

	public readonly Material Material = renderPart.Material;

	public readonly int SubMeshIndex = renderPart.SubMeshIndex;

	public readonly ShadowCastingMode ShadowCastingMode = renderPart.ShadowCastingMode;

	public readonly bool ReceiveShadows = renderPart.ReceiveShadows;

	public readonly int Layer = renderPart.Layer;

	public bool Equals(InstanceRenderBatchKey other)
	{
		if ((object)Mesh == other.Mesh && (object)Material == other.Material && SubMeshIndex == other.SubMeshIndex && ShadowCastingMode == other.ShadowCastingMode && ReceiveShadows == other.ReceiveShadows)
		{
			return Layer == other.Layer;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is InstanceRenderBatchKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)(((((uint)(((((((!(Mesh == null)) ? RuntimeHelpers.GetHashCode(Mesh) : 0) * 397) ^ ((!(Material == null)) ? RuntimeHelpers.GetHashCode(Material) : 0)) * 397) ^ SubMeshIndex) * 397) ^ (uint)ShadowCastingMode) * 397) ^ (uint)(ReceiveShadows ? 1 : 0)) * 397) ^ Layer;
	}
}
