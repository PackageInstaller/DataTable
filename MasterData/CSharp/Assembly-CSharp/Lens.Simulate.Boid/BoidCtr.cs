using System;
using Azur.Gameplay.Core.Asset;
using Lens.RenderPipeline.Profiling;
using Lens.RenderPipeline.Splines;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Lens.Simulate.Boid;

[ExecuteInEditMode]
public class BoidCtr : MonoBehaviour
{
	[SerializeField]
	[Range(0f, 1023f)]
	public int unitCount;

	[SerializeField]
	private Transform origin;

	[SerializeField]
	private Transform area;

	[SerializeField]
	private SplinePath path;

	[SerializeField]
	private RenderSetting renderSetting;

	[SerializeField]
	private SteerSetting steerSetting;

	[Header("Debug")]
	[SerializeField]
	private bool drawGizmos;

	[SerializeField]
	private bool drawAllTargets;

	[SerializeField]
	[Min(-1f)]
	private int debugIndex;

	[SerializeField]
	private AnimState debugState;

	private const int maxUnitCount = 1023;

	private int groupID;

	private AnimJob job;

	private SplineStruct pathStruct;

	private NativeArray<AnimState> states;

	public NativeArray<AnimState> statesRead;

	private NativeArray<Matrix4x4> matrices;

	private NativeArray<Matrix4x4> matricesPrev;

	private ComputeBuffer matricesBuffer;

	private ComputeBuffer matricesBufferPrev;

	public PointOctree<AnimState> pointTree;

	private bool inited;

	private void Start()
	{
		if (area == null)
		{
			return;
		}
		if (path == null)
		{
			path = GetComponentInChildren<SplinePath>();
		}
		groupID = GetInstanceID();
		UnityEngine.Random.InitState(groupID);
		NativeArray<BakeNode> bakePoints = NativeTagFactory.CreateArray<BakeNode>(path.data.bakePoints.Count, Allocator.Persistent, "BoidCtr", NativeArrayOptions.UninitializedMemory);
		for (int i = 0; i < path.data.bakePoints.Count; i++)
		{
			bakePoints.set_Item(i, path.data.bakePoints.get_Item(i));
		}
		if (path != null)
		{
			pathStruct = new SplineStruct
			{
				bakePoints = bakePoints,
				close = path.data.close,
				pathLength = path.PathLength,
				localToWorldMatrix = path.transform.localToWorldMatrix
			};
		}
		else
		{
			pathStruct = default;
		}
		matrices = NativeTagFactory.CreateArray<Matrix4x4>(1023, Allocator.Persistent, "BoidCtr", NativeArrayOptions.UninitializedMemory);
		matricesPrev = NativeTagFactory.CreateArray<Matrix4x4>(1023, Allocator.Persistent, "BoidCtr", NativeArrayOptions.UninitializedMemory);
		states = NativeTagFactory.CreateArray<AnimState>(1023, Allocator.Persistent, "BoidCtr", NativeArrayOptions.UninitializedMemory);
		statesRead = NativeTagFactory.CreateArray<AnimState>(1023, Allocator.Persistent, "BoidCtr", NativeArrayOptions.UninitializedMemory);
		for (int j = 0; j < 1023; j++)
		{
			AnimState value = states.get_Item(j);
			value.unitIndex = j;
			value.noiseOffset = UnityEngine.Random.value * 10f;
			value.rotRandom = UnityEngine.Random.rotation;
			value.curRot = Quaternion.Slerp(area.rotation, value.rotRandom, 0.3f);
			value.curScale = renderSetting.scale * UnityEngine.Random.Range(renderSetting.randomScaleMin, 1f);
			value.velocityVariation = steerSetting.velocityVariation;
			value.followBehind = Mathf.Pow(UnityEngine.Random.value, Mathf.Max(1f, steerSetting.followBehindDistribute));
			value.followOffset = Vector3.Scale(UnityEngine.Random.insideUnitSphere, area.localScale);
			if (steerSetting.followType == FollowType.FollowTarget)
			{
				value.followBehind *= steerSetting.followBehind;
				value.dist = 0f;
				value.curPos = area.position + area.rotation * value.followOffset - area.forward * value.followBehind;
			}
			else
			{
				value.followBehind = (1f - value.followBehind) * steerSetting.followBehind;
				value.dist = value.followBehind;
				float num = Mathf.PerlinNoise(Time.time, value.noiseOffset) * 2f - 1f;
				float num2 = steerSetting.velocity * (1f + num * value.velocityVariation);
				float fadeByDis = path.GetFadeByDis(value.followBehind % path.PathLength);
				value.curPos = path.GetPosition(fadeByDis) + path.GetRotation(fadeByDis) * value.followOffset - area.forward * num2 * Time.deltaTime * 2f;
			}
			states.set_Item(j, value);
		}
		statesRead.CopyFrom(states);
		job = new AnimJob
		{
			states = states,
			statesRead = statesRead,
			matrices = matrices,
			matricesPrev = matricesPrev,
			oriAreaRot = area.rotation,
			spline = pathStruct
		};
		matricesBuffer = new ComputeBuffer(1023, 64);
		GC.SuppressFinalize(matricesBuffer);
		matricesBufferPrev = new ComputeBuffer(1023, 64);
		GC.SuppressFinalize(matricesBufferPrev);
		steerSetting.curNeighborDist = UnityEngine.Random.Range(steerSetting.neighborDist.x, steerSetting.neighborDist.y);
		inited = true;
	}

	private void OnDestroy()
	{
		if (inited)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref states);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref statesRead);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref matrices);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref matricesPrev);
			matricesBuffer.Dispose();
			pathStruct.Destroy();
			if (renderSetting != null)
			{
				AssetManager.Instance.DestroyInstantiatedObj(renderSetting.mat);
			}
			pointTree = null;
		}
	}

	private void OnEnable()
	{
		renderSetting.mat = AssetManager.Instance.Instantiate("BoidCtr", renderSetting.material);
	}

	private void Update()
	{
		if (area == null || path == null || unitCount <= 0 || renderSetting.mesh == null || renderSetting.material == null)
		{
			return;
		}
		if (renderSetting.mat == null)
		{
			renderSetting.mat = AssetManager.Instance.Instantiate("BoidCtr", renderSetting.material);
		}
		Bounds bounds = new Bounds(origin.position, origin.lossyScale * 2f);
		using (new ProfilingScope("Copy"))
		{
			job.statesRead.CopyFrom(states);
		}
		using (new ProfilingScope("OCTree Fresh"))
		{
			float num = Mathf.Max(Mathf.Max(bounds.size.x, bounds.size.y), bounds.size.z);
			Vector3 center = bounds.center;
			float minNodeSize = num / (float)renderSetting.oCTreeNodeSize;
			if (pointTree == null)
			{
				pointTree = new PointOctree<AnimState>(num, center, minNodeSize);
				PointOCTreeManager<AnimState>.Inst.AddTree(groupID, pointTree);
			}
			else
			{
				pointTree.Reset(num, minNodeSize, center);
			}
			using (new ProfilingScope("OCTree Add"))
			{
				for (int i = 0; i < unitCount; i++)
				{
					pointTree.Add(states.get_Item(i), states.get_Item(i).curPos);
				}
			}
		}
		using (new ProfilingScope("Job"))
		{
			float deltaTime = Time.deltaTime;
			float value = steerSetting.curNeighborDist + UnityEngine.Random.value * deltaTime;
			value = Mathf.Clamp(value, steerSetting.neighborDist.x, steerSetting.neighborDist.y);
			steerSetting.time = Time.time;
			steerSetting.deltaTime = deltaTime;
			steerSetting.curNeighborDist = value;
			steerSetting.pivortDir = area.forward;
			steerSetting.pivortPos = area.position;
			job.steer = steerSetting;
			job.groupID = groupID;
			job.unitCount = unitCount;
			job.bounds = bounds;
			job.rot = Quaternion.Euler(renderSetting.eularAngle);
			job.curAreaRot = area.rotation;
			IJobParallelForExtensions.Schedule(job, unitCount, 64).Complete();
		}
		using (new ProfilingScope("Draw"))
		{
			matricesBuffer.SetData(matrices);
			matricesBufferPrev.SetData(matricesPrev);
			renderSetting.Draw(unitCount, bounds, matricesBuffer, matricesBufferPrev);
		}
		using (new ProfilingScope("Debug"))
		{
			if (debugIndex > 0)
			{
				debugState = states.get_Item(debugIndex);
			}
			else
			{
				debugState = default;
			}
		}
	}

	public float GetBoidsLength()
	{
		if (path != null)
		{
			return path.GetFadeByDis(Mathf.Clamp(steerSetting.followBehind, 0f, path.PathLength));
		}
		return 0f;
	}

	public float GetBoidsSpeed()
	{
		if (path != null)
		{
			float num = Mathf.PerlinNoise(Time.time, 5f);
			return steerSetting.velocity * (1f + (num * 2f - 1f) * steerSetting.velocityVariation) / path.PathLength;
		}
		return 0f;
	}
}
