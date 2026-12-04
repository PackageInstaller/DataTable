using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

[BurstCompile]
internal struct JobGridCulling : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<InstanceAabb> CellBounds;

	[ReadOnly]
	public NativeArray<float4> FrustumPlanes;

	[WriteOnly]
	public NativeArray<byte> Visible;

	public void Execute(int index)
	{
		InstanceAabb instanceAabb = CellBounds.get_Item(index);
		float3 center = instanceAabb.Center;
		float3 extents = instanceAabb.Extents;
		for (int i = 0; i < FrustumPlanes.Length; i++)
		{
			float4 float5 = FrustumPlanes.get_Item(i);
			float3 xyz = float5.xyz;
			float num = math.dot(math.abs(xyz), extents);
			if (math.dot(xyz, center) + float5.w + num < 0f)
			{
				Visible.set_Item(index, (byte)0);
				return;
			}
		}
		Visible.set_Item(index, (byte)1);
	}
}
