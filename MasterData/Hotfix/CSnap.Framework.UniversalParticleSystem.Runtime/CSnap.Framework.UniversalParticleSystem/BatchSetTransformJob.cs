using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace CSnap.Framework.UniversalParticleSystem;

[BurstCompile]
public struct BatchSetTransformJob : IJobParallelForTransform
{
	[ReadOnly]
	public NativeArray<Vector3> positions;

	[ReadOnly]
	public NativeArray<Quaternion> rotations;

	[ReadOnly]
	public NativeArray<Vector3> scales;

	public void Execute(int index, TransformAccess transform)
	{
		if (transform.isValid)
		{
			transform.SetPositionAndRotation(positions.get_Item(index), rotations.get_Item(index));
			if (scales.get_Item(index) != Vector3.one)
			{
				transform.localScale = scales.get_Item(index);
			}
		}
	}
}
