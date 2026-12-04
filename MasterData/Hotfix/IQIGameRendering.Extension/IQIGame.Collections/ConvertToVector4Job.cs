using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace IQIGame.Collections;

public struct ConvertToVector4Job : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<float3x3> inputArray;

	[ReadOnly]
	public int srcStartIndex;

	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<float4> outputArray1;

	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<float4> outputArray2;

	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<float4> outputArray3;

	public void Execute(int index)
	{
		int index2 = srcStartIndex + index;
		float3x3 float3x5 = inputArray.get_Item(index2);
		outputArray1.set_Item(index, new float4(float3x5.c0, 0f));
		outputArray2.set_Item(index, new float4(float3x5.c1, 0f));
		outputArray3.set_Item(index, new float4(float3x5.c2, 0f));
	}
}
