using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace IQIGame.Collections;

[BurstCompile]
public struct ConvertToMatrix4x4Job : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<float3x3> inputArray;

	[ReadOnly]
	public int srcStartIndex;

	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<float4x4> outputArray;

	public void Execute(int index)
	{
		int index2 = srcStartIndex + index;
		float3x3 float3x5 = inputArray.get_Item(index2);
		float4x4 value = new float4x4(new float4(float3x5.c0, 0f), new float4(float3x5.c1, 0f), new float4(float3x5.c2, 0f), new float4(0f, 0f, 0f, 1f));
		outputArray.set_Item(index, value);
	}
}
