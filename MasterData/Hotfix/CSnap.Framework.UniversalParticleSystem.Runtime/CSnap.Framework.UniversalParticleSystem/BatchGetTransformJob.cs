using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace CSnap.Framework.UniversalParticleSystem;

[BurstCompile]
public struct BatchGetTransformJob : IJobParallelForTransform
{
	[WriteOnly]
	public NativeArray<Vector3> positions;

	[WriteOnly]
	public NativeArray<Quaternion> rotations;

	[WriteOnly]
	public NativeArray<Vector3> scales;

	public void Execute(int index, TransformAccess transform)
	{
		if (transform.isValid)
		{
			positions.set_Item(index, transform.position);
			rotations.set_Item(index, transform.rotation);
			scales.set_Item(index, transform.localScale);
		}
	}
}
