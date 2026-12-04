using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

[BurstCompile]
internal struct JobBuildDirectInstanceData : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<InstancePose> Poses;

	[ReadOnly]
	public NativeArray<float> SelectionIntensities;

	[ReadOnly]
	public NativeArray<byte> InvalidFlags;

	[ReadOnly]
	public NativeArray<float4x4> RenderPartLocalToRoot;

	[ReadOnly]
	public NativeArray<InstanceRenderItem> Items;

	[WriteOnly]
	public NativeArray<DirectInstanceData> Output;

	public void Execute(int index)
	{
		InstanceRenderItem instanceRenderItem = Items.get_Item(index);
		Output.set_Item(index, new DirectInstanceData
		{
			ObjectToWorld = math.mul(InstanceGridUtility.ToMatrix(Poses.get_Item(instanceRenderItem.DenseIndex)), RenderPartLocalToRoot.get_Item(instanceRenderItem.RenderPartIndex)),
			SelectionIntensity = SelectionIntensities.get_Item(instanceRenderItem.DenseIndex),
			InvalidIntensity = (int)InvalidFlags.get_Item(instanceRenderItem.DenseIndex)
		});
	}
}
