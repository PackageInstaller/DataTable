using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace IQIGame.Rendering.InstancedObjects;

[BurstCompile]
internal struct RaycastBatchJob : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<InstanceRayQuery> Queries;

	[ReadOnly]
	public NativeArray<InstancePose> Poses;

	[ReadOnly]
	public NativeArray<InstanceHandle> Handles;

	[ReadOnly]
	public NativeArray<int> DefinitionIndices;

	[ReadOnly]
	public NativeArray<InstanceDefinitionData> Definitions;

	[ReadOnly]
	public NativeArray<InstanceObbColliderData> Obbs;

	[ReadOnly]
	public NativeArray<InstanceSphereColliderData> Spheres;

	[WriteOnly]
	public NativeArray<InstanceRaycastHit> Results;

	public void Execute(int index)
	{
		Results.set_Item(index, InstanceRaycastUtility.RaycastClosest(Queries.get_Item(index), Poses, Handles, DefinitionIndices, Definitions, Obbs, Spheres));
	}
}
