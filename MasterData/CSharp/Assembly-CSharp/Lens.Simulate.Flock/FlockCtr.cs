using System;
using Azur.Gameplay.Core.Asset;
using Lens.RenderPipeline.Profiling;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Lens.Simulate.Flock;

[AddComponentMenu("Simulate/Flock/FlockCtr")]
public class FlockCtr : MonoBehaviour
{
	[SerializeField]
	[Range(0f, 1023f)]
	public int unitCount;

	[SerializeField]
	private Transform origin;

	[SerializeField]
	private Transform area;

	[SerializeField]
	private RenderSetting renderSetting;

	[SerializeField]
	public SteerSetting steerSetting;

	[Header("Debug")]
	[SerializeField]
	[Range(0f, 1023f)]
	private int debugStateIndex;

	[SerializeField]
	private bool debugOnly;

	[SerializeField]
	private AnimState debugState;

	[NonSerialized]
	public LandSetting landSetting;

	private const int maxUnitCount = 1023;

	private AnimJob job;

	private Bounds bounds;

	[NonSerialized]
	public NativeArray<AnimState> states;

	private NativeArray<Matrix4x4> matrices;

	private ComputeBuffer matricesBuffer;

	private NativeArray<uint> animStates;

	private ComputeBuffer animBuffer;

	private bool resetArea;

	private int resetArea_FrameIndex;

	private int resetArea_FrameSlice = 128;

	private bool inited;

	public void Start()
	{
		UnityEngine.Random.InitState(GetInstanceID());
		states = NativeTagFactory.CreateArray<AnimState>(1023, Allocator.Persistent, "FlockCtr", NativeArrayOptions.UninitializedMemory);
		matrices = NativeTagFactory.CreateArray<Matrix4x4>(1023, Allocator.Persistent, "FlockCtr", NativeArrayOptions.UninitializedMemory);
		animStates = NativeTagFactory.CreateArray<uint>(1023, Allocator.Persistent, "FlockCtr", NativeArrayOptions.UninitializedMemory);
		InitStates();
		job = new AnimJob
		{
			steerSetting = steerSetting,
			states = states,
			matrices = matrices,
			animStates = animStates
		};
		animBuffer = new ComputeBuffer(1023, 4);
		GC.SuppressFinalize(animBuffer);
		matricesBuffer = new ComputeBuffer(1023, 64);
		GC.SuppressFinalize(matricesBuffer);
		inited = true;
	}

	private void OnDestroy()
	{
		if (inited)
		{
			states.Dispose();
			matrices.Dispose();
			animStates.Dispose();
			animBuffer.Dispose();
			matricesBuffer.Dispose();
			if (renderSetting != null && renderSetting.mat != null)
			{
				AssetManager.Instance.DestroyInstantiatedObj(renderSetting.mat);
			}
		}
	}

	public void SetCount(int count)
	{
		unitCount = count;
	}

	private void InitStates()
	{
		for (int i = 0; i < 1023; i++)
		{
			AnimState value = new AnimState
			{
				curPos = origin.localPosition + UnityEngine.Random.onUnitSphere * area.localScale.magnitude,
				curRot = Quaternion.Euler(UnityEngine.Random.onUnitSphere),
				curScale = renderSetting.scale,
				Seed = i,
				curAnimState = AnimType.Flap
			};
			steerSetting.areaSize = area.localScale;
			steerSetting.areaPos = area.position;
			value.Init(steerSetting);
			states.set_Item(i, value);
		}
	}

	private void Update()
	{
		if (unitCount <= 0 || renderSetting.mesh == null || renderSetting.material == null)
		{
			return;
		}
		using (new ProfilingScope("Flock Update"))
		{
			if (renderSetting.mat == null)
			{
				renderSetting.mat = AssetManager.Instance.Instantiate("FlockCtr", renderSetting.material);
			}
			using (new ProfilingScope("Encapsulate Bounds"))
			{
				bounds = new Bounds(origin.position, origin.localScale * 2f);
				if (landSetting.bounds.size.magnitude > 0f)
				{
					bounds.Encapsulate(landSetting.bounds);
				}
			}
			using (new ProfilingScope("Flock Job"))
			{
				steerSetting.DeltaTime = Time.deltaTime;
				steerSetting.originPos = origin.transform.position;
				steerSetting.originSize = origin.transform.localScale;
				steerSetting.areaPos = area.transform.position;
				steerSetting.areaSize = area.transform.localScale;
				job.steerSetting = steerSetting;
				job.bounds = bounds;
				job.landSetting = landSetting;
				job.rot = renderSetting.eularAngle;
				IJobParallelForExtensions.Schedule(job, unitCount, 64).Complete();
			}
			using (new ProfilingScope("Reset Area"))
			{
				UpdateArea();
			}
			using (new ProfilingScope("Draw"))
			{
				animBuffer.SetData(animStates);
				matricesBuffer.SetData(matrices);
				renderSetting.Draw(unitCount, bounds, animBuffer, matricesBuffer);
			}
		}
	}

	private void UpdateArea()
	{
		for (int i = 0; i < resetArea_FrameSlice; i++)
		{
			resetArea_FrameIndex = (resetArea_FrameIndex + 1) % unitCount;
			if (states.get_Item(resetArea_FrameIndex).resetArea)
			{
				AnimState value = states.get_Item(resetArea_FrameIndex);
				value.resetArea = false;
				states.set_Item(resetArea_FrameIndex, value);
				resetArea = true;
			}
		}
		if (resetArea)
		{
			resetArea = false;
			SetFlockRandomPosition();
		}
	}

	private void SetFlockRandomPosition()
	{
		Vector3 position = origin.position;
		Vector3 localScale = origin.localScale;
		Vector3 zero = Vector3.zero;
		zero.x = UnityEngine.Random.Range(0f - localScale.x, localScale.x) + position.x;
		zero.y = UnityEngine.Random.Range(0f - localScale.y, localScale.y) + position.y;
		zero.z = UnityEngine.Random.Range(0f - localScale.z, localScale.z) + position.z;
		area.position = zero;
	}
}
