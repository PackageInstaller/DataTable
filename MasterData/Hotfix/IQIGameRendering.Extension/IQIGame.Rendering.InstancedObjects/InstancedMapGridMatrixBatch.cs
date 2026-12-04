using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

internal sealed class InstancedMapGridMatrixBatch
{
	internal readonly Matrix4x4[] Matrices = new Matrix4x4[1023];

	internal int Count;
}
