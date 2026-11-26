using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantDrawer : IDisposable
{
	public class ShaderConstants
	{
		public static readonly int HizTex = Shader.PropertyToID("_HizTex");

		public static readonly int CameraFrustumPlanes = Shader.PropertyToID("_CameraFrustumPlanes");

		public static readonly int BufLocal2WorldMats = Shader.PropertyToID("_BufLocal2WorldMats");

		public static readonly int BufLocal2WorldRefs = Shader.PropertyToID("_BufLocal2WorldRefs");

		public static readonly int CullInputMatrixs = Shader.PropertyToID("_CullInputMatrixs");

		public static readonly int CullOutputCut = Shader.PropertyToID("_CullOutputCut");

		public static readonly int[] CullOutputLods = InitCullOutputLods();

		public static readonly int LodCount = Shader.PropertyToID("_LodCount");

		public static readonly int LodDistances = Shader.PropertyToID("_LodDistances");

		public static readonly int DebugForceLod = Shader.PropertyToID("_DebugForceLod");

		public static readonly int PlantStates = Shader.PropertyToID("_PlantStates");

		public static readonly int EnableCutGrass = Shader.PropertyToID("_EnableCutGrass");

		public static readonly int CullInputCount = Shader.PropertyToID("_CullInputCount");

		public static readonly int MaxVegetationDistance = Shader.PropertyToID("_MaxVegetationDistance");

		public static readonly int CenterPos = Shader.PropertyToID("_CenterPos");

		public static readonly int CullBoundsCount = Shader.PropertyToID("_CullBoundsCount");

		public static readonly int CullBounds = Shader.PropertyToID("_CullBounds");

		public static readonly int CullValidIndices = Shader.PropertyToID("_CullValidIndices");

		public static readonly int TotalInputCount = Shader.PropertyToID("_TotalInputCount");

		public static readonly int PlantMeshSize = Shader.PropertyToID("_PlantMeshSize");

		public static readonly int Stride = Shader.PropertyToID("_Stride");

		public static readonly int CullInputFloats = Shader.PropertyToID("_CullInputFloats");

		public static readonly int BufLocal2WorldIndices = Shader.PropertyToID("_BufLocal2WorldIndices");

		public static readonly int Feedback = Shader.PropertyToID("_Feedbacks");

		public static readonly int GlobalDensityCulling = Shader.PropertyToID("_GlobalDensityCulling");

		private static int[] InitCullOutputLods()
		{
			int[] array = new int[4];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Shader.PropertyToID("_CullOutputLod" + i);
			}
			return array;
		}
	}

	private class Markers
	{
		public static readonly ProfilerMarker CellDirty = new ProfilerMarker("[Plant] - Cell Dirty");

		public static readonly ProfilerMarker Frustum = new ProfilerMarker("[Plant] - Frustum");

		public static readonly ProfilerMarker CullingDirty = new ProfilerMarker("[Plant] - Culling Dirty");

		public static readonly ProfilerMarker InitBuffers = new ProfilerMarker("[Plant] - Init Buffers");

		public static readonly ProfilerMarker CreateContinuouseBuffer = new ProfilerMarker("[Plant] - Continuouse Buffer");

		public static readonly ProfilerMarker ReleaseBuffers = new ProfilerMarker("[Plant] - Release Buffers");

		public static readonly ProfilerMarker CopyMatrix = new ProfilerMarker("[Plant] - Copy Matrix");

		public static readonly ProfilerMarker CopyIndex = new ProfilerMarker("[Plant] - Copy Index");

		public static readonly ProfilerMarker DirtyOnly = new ProfilerMarker("[Plant] - Update Dirty Only");

		public static readonly ProfilerMarker SetData = new ProfilerMarker("[Plant] - Set Data");

		public static readonly ProfilerMarker Fetch = new ProfilerMarker("[Plant] - Fetch");

		public static readonly ProfilerMarker FetchAll = new ProfilerMarker("[Plant] - Fetch All");

		public static readonly ProfilerMarker UpdateFetched = new ProfilerMarker("[Plant] - Update Fetched");

		public static readonly ProfilerMarker UpdateFetchedAll = new ProfilerMarker("[Plant] - Update Fetched All");

		public static readonly ProfilerMarker PrepareWithIndices = new ProfilerMarker("[Plant] - Prepare With Indices");

		public static readonly ProfilerMarker CheckDoubleBuffer = new ProfilerMarker("[Plant] - Check Double Buffer");

		public static readonly ProfilerMarker NormalCheck = new ProfilerMarker("[Plant] - Normal Check");

		public static readonly ProfilerMarker UpdateStateBuffer = new ProfilerMarker("[Plant] - Update State Buffer");

		public static readonly ProfilerMarker StateClear = new ProfilerMarker("[Plant] - State Clear");

		public static readonly ProfilerMarker StateCollect = new ProfilerMarker("[Plant] - State Collect");

		public static readonly ProfilerMarker StateSetData = new ProfilerMarker("[Plant] - State SetData");

		public static readonly ProfilerMarker<int, int> DoubleBufferDirty = new ProfilerMarker<int, int>("[Plant] - Double Buffer Dirty", "DirtyReason", "InstanceCount");

		public static readonly ProfilerMarker UpdateAllAlloc = new ProfilerMarker("[Plant] - UpdateAll Alloc");

		public static readonly ProfilerMarker UpdateAllCopyToTemp = new ProfilerMarker("[Plant] - UpdateAll Copy To Temp");

		public static readonly ProfilerMarker UpdateAllSetData = new ProfilerMarker("[Plant] - UpdateAll SetData");

		public static readonly ProfilerMarker UpdateAllDispose = new ProfilerMarker("[Plant] - UpdateAll Dispose");

		public static readonly ProfilerMarker UpdateAllCopyToBuffer = new ProfilerMarker("[Plant] - UpdateAll Copy To Buffer");

		public static readonly ProfilerMarker UpdateAllEndWrite = new ProfilerMarker("[Plant] - UpdateAll EndWrite");

		public static readonly ProfilerMarker<int, int, int> UpdateAllBeginWrite = new ProfilerMarker<int, int, int>("[Plant] - UpdateAll BeginWrite", "FloatsPerInstance", "WriteFloatCount", "BufferFloatCapacity");

		public static readonly ProfilerMarker<int, int, int> PrepareMatrixBuffer = new ProfilerMarker<int, int, int>("[Plant] - Prepare Matrix Buffer", "Action", "OldFloatCapacity", "RequiredFloatCapacity");

		public static readonly ProfilerMarker UpdateAllBuildCopyBlocks = new ProfilerMarker("[Plant] - UpdateAll Build Copy Blocks");

		public static readonly ProfilerMarker<int, int> UpdateAllCopySchedule = new ProfilerMarker<int, int>("[Plant] - UpdateAll Copy Schedule", "WriteFloatCount", "BlockCount");

		public static readonly ProfilerMarker UpdateAllCopyComplete = new ProfilerMarker("[Plant] - UpdateAll Copy Complete");

		public static readonly ProfilerMarker<int, int, int> IndexSwapBuffer = new ProfilerMarker<int, int, int>("[Plant] - Index Swap Buffer", "RequiredIndexCapacity", "UseSetData", "ForceNew");

		public static readonly ProfilerMarker<int, int> IndexCopy = new ProfilerMarker<int, int>("[Plant] - Index Copy", "IndexCount", "CellCount");

		public static readonly ProfilerMarker<int, int, int> IndexBeginWrite = new ProfilerMarker<int, int, int>("[Plant] - Index BeginWrite", "Drawer", "IndexCount", "BufferCapacity");

		public static readonly ProfilerMarker<int, int> IndexSubmit = new ProfilerMarker<int, int>("[Plant] - Index Submit", "WrittenIndexCount", "UseSetData");
	}

	[Flags]
	private enum BufferDirtyReason
	{
		None = 0,
		RegenBuffers = 1,
		CellsAdded = 2,
		CellsRemoved = 4
	}

	private enum MatrixBufferAction
	{
		Reuse,
		Create,
		Grow
	}

	public class Configs
	{
		public static int MatrixNumScale = 1;

		public static float ResizeRatio = 0.5f;

		public static int UpdateCellNumPerFrame = 1;

		public static bool UpdateAllWhenPoolIsInvalid = true;

		public static bool OpenDebugLog = false;

		public static bool UseSetData = false;

		public static int BufferNum = 3;

		public static bool EnableParallelMatrixCopy = true;

		public static int ParallelMatrixCopyMinBytes = 1048576;

		public static int ParallelMatrixCopyBlockBytes = 262144;

		public static bool OpenBufferForceDebug = false;

		public static bool OpenBufferDebug = false;

		public static bool ForceNew = false;

		public static bool IgnoreCpuCulling = false;

		public static bool StopUnload = false;

		public static bool StopUpdate = false;

		public static bool EnableCutGrass = true;

		public static bool UseCutGrassV2 = true;

		public static bool EnablePerfMonitor = false;

		public static PlantDebugLodMode DebugLodMode = PlantDebugLodMode.Normal;

		public static int DebugLodIndex = 0;

		public static bool DebugDisableHizCulling = false;

		public static bool ForceDisableLod = IsOpenHarmony();

		public static int OverLimitLod = 2;
	}

	public int CullingBoundsLimit = 64;

	private Dictionary<int2, PlantCell> m_cellsMap = new Dictionary<int2, PlantCell>(64);

	private PlantGroupData m_groupData;

	private ComputeShader m_cullingCs;

	private ComputeBuffer m_matrixBuffer;

	private ComputeBuffer[] m_lodIndexBuffers = new ComputeBuffer[4];

	private ComputeBuffer m_dummyLodIndexBuffer;

	private ComputeBuffer m_indexBufferCut;

	private MultiComputeBuffer m_stateBufferMulti;

	private ComputeBuffer m_dummyCutIndexBuffer;

	private ComputeBuffer m_dummyStateBuffer;

	private NativeArray<uint> m_stateArray;

	private bool m_boundsDirty = true;

	private ComputeBuffer m_cullingBoundsBuffer;

	private NativeArray<float> m_cullingBoundsArray;

	private int m_boundsNum;

	private int m_matrixNum;

	private bool m_cellDataDirty;

	private int m_inputCount = -1;

	private bool m_hideNormalCells;

	private bool m_hideNormalDirty;

	private Camera m_camera;

	private Plane[] m_frustumPlanes;

	private Vector4[] m_frustumPlanesV4;

	private PlantDrawerProxy[][] m_lodDrawers;

	private int m_lodCount;

	private Vector4 m_lodRates;

	private PlantDrawerProxy[] m_cutPlantDrawers;

	private bool m_hasCutModel;

	private LocalKeyword m_hizCullKeyword;

	private LocalKeyword m_densityCullKeyword;

	private LocalKeyword m_lodCullKeyword;

	private float m_plantMeshSize = 1f;

	private bool m_isCSParamDirty;

	private bool m_stateDirty;

	private bool m_uavOverLimit;

	private static bool s_uavLimitLogged;

	private static int s_idx = 0;

	private int _idx;

	public static int OutputFrame = -1;

	private CachePool MatrixPool = new CachePool();

	private bool needUpdateAll;

	private int addCount;

	private Interval updateInterval;

	private NativeList<PlantMatrixCopyBlock> m_matrixCopyBlocks;

	private JobHandle m_pendingMatrixCopyHandle;

	private ComputeBuffer m_pendingMatrixCopyBuffer;

	private int m_pendingMatrixCopyFloatCount;

	private bool m_hasPendingMatrixCopy;

	private static NativeArray<int> continuouseBuffer;

	private const int CMaxCallbackFrame = 3;

	private const int CBufferCoolDownStartFrame = 2;

	private bool lastIndicesValid = true;

	private int bufferCoolDownFrame = 2;

	private int bufferCoolDownCounter;

	private int callbackCounter;

	private bool regenBuffers;

	private ComputeBuffer matrixIndicesBuffer;

	private List<PlantCell> validCells = new List<PlantCell>();

	private int requiredMatrixCount;

	private int matrixCount;

	private List<PlantCell> newlyAdded = new List<PlantCell>(64);

	private List<PlantCell> newlyRemoved = new List<PlantCell>(16);

	private bool m_doubleBuffer;

	private int m_bufferIndex = -1;

	private int m_bufferNum = 2;

	private ComputeBuffer[] m_matrixBuffers;

	private MultiComputeBuffer m_matrixIndicesBufferMulti;

	private NativeArray<uint> m_indexSetDataArray;

	private ComputeBuffer m_lastStateSetDataBuf;

	private int m_lastStateSetDataFrame = -1;

	public int CellCount => m_cellsMap.Count;

	public int InputCount => m_inputCount;

	public int MeshFaceCount
	{
		get
		{
			if (m_groupData == null || m_groupData.lodUnits == null || m_groupData.lodUnits.Length == 0 || m_groupData.lodUnits[0].mesh == null)
			{
				return 0;
			}
			return (int)m_groupData.lodUnits[0].mesh.GetIndexCount(0) / 3;
		}
	}

	public int LodCount => m_lodCount;

	public bool EnableLod
	{
		get
		{
			if (m_groupData.HasLod)
			{
				return QualityEnableLod();
			}
			return false;
		}
	}

	public void SetHideNormalCells(bool hide)
	{
		if (m_hideNormalCells != hide)
		{
			m_hideNormalCells = hide;
			m_hideNormalDirty = true;
		}
	}

	public void Init(PlantGroupData groupData, Camera mainCamera)
	{
		_idx = s_idx++;
		m_camera = mainCamera;
		m_groupData = groupData;
		m_hasCutModel = m_groupData.HasCutModel;
		AzurRendererData azurRendererData = UniversalRenderPipeline.asset.sceneRendererData as AzurRendererData;
		m_lodCount = ((!groupData.HasLod) ? 1 : Mathf.Min(groupData.lodUnits.Length, 4));
		m_uavOverLimit = IsUavOverLimit() || IsOpenHarmony();
		if (m_uavOverLimit && !s_uavLimitLogged)
		{
			s_uavLimitLogged = true;
			Mathf.Clamp(Configs.OverLimitLod, 0, m_lodCount - 1);
		}
		m_lodRates = new Vector4((m_lodCount > 0 && groupData.lodUnits.Length != 0) ? groupData.lodUnits[0].rate : 0f, (m_lodCount > 1 && 1 < groupData.lodUnits.Length) ? groupData.lodUnits[1].rate : 0f, (m_lodCount > 2 && 2 < groupData.lodUnits.Length) ? groupData.lodUnits[2].rate : 0f, (m_lodCount > 3 && 3 < groupData.lodUnits.Length) ? groupData.lodUnits[3].rate : 0f);
		m_lodDrawers = new PlantDrawerProxy[m_lodCount][];
		for (int i = 0; i < m_lodCount; i++)
		{
			m_lodDrawers[i] = new PlantDrawerProxy[groupData.lodUnits[i].materials.Length];
			for (int j = 0; j < m_lodDrawers[i].Length; j++)
			{
				m_lodDrawers[i][j] = new PlantDrawerProxy(groupData, i, j);
			}
		}
		if (m_hasCutModel)
		{
			m_cutPlantDrawers = new PlantDrawerProxy[m_groupData.cutLodUnits[0].materials.Length];
			for (int k = 0; k < m_cutPlantDrawers.Length; k++)
			{
				m_cutPlantDrawers[k] = new PlantDrawerProxy(m_groupData, 0, k, useCutLod: true);
			}
		}
		m_cullingCs = azurRendererData.shaders.plantCulling;
		m_cullingCs.hideFlags = HideFlags.HideAndDontSave;
		m_hizCullKeyword = new LocalKeyword(m_cullingCs, "_HIZ_CULLING");
		m_densityCullKeyword = new LocalKeyword(m_cullingCs, "_DENSITY_CULLING");
		m_lodCullKeyword = new LocalKeyword(m_cullingCs, "_LOD_CULLING");
		m_cullingBoundsBuffer = new ComputeBuffer(CullingBoundsLimit, 24, ComputeBufferType.Structured);
		m_cullingBoundsArray = NativeTagFactory.CreateArray<float>(CullingBoundsLimit * 6, Allocator.Persistent, "PlantDrawer");
		Vector3 size = groupData.lodUnits[0].mesh.bounds.size;
		m_plantMeshSize = Mathf.Max(size.x, size.y, size.z);
		InitExtraBuffers();
	}

	private static int UavBindingCount()
	{
		return 10;
	}

	private static bool IsUavOverLimit()
	{
		int maxComputeBufferInputsCompute = SystemInfo.maxComputeBufferInputsCompute;
		if (maxComputeBufferInputsCompute > 0)
		{
			return UavBindingCount() > maxComputeBufferInputsCompute;
		}
		return false;
	}

	private static bool IsOpenHarmony()
	{
		return false;
	}

	public void Dispose()
	{
		CompletePendingMatrixCopy();
		m_cellsMap.Clear();
		m_cullingCs = null;
		if (m_lodDrawers != null)
		{
			for (int i = 0; i < m_lodDrawers.Length; i++)
			{
				if (m_lodDrawers[i] != null)
				{
					for (int j = 0; j < m_lodDrawers[i].Length; j++)
					{
						m_lodDrawers[i][j]?.Dispose();
					}
				}
			}
			m_lodDrawers = null;
		}
		if (m_cutPlantDrawers != null)
		{
			for (int k = 0; k < m_cutPlantDrawers.Length; k++)
			{
				m_cutPlantDrawers[k].Dispose();
			}
			m_cutPlantDrawers = null;
		}
		if (m_cullingBoundsBuffer != null)
		{
			m_cullingBoundsBuffer.Dispose();
			m_cullingBoundsBuffer = null;
		}
		if (m_cullingBoundsArray.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_cullingBoundsArray);
			m_cullingBoundsArray = default;
		}
		if (m_dummyCutIndexBuffer != null)
		{
			m_dummyCutIndexBuffer.Dispose();
			m_dummyCutIndexBuffer = null;
		}
		if (m_dummyStateBuffer != null)
		{
			m_dummyStateBuffer.Dispose();
			m_dummyStateBuffer = null;
		}
		ReleaseBuffers();
	}

	private void RecreateBoundsBuffer()
	{
		if (m_cullingBoundsBuffer != null)
		{
			m_cullingBoundsBuffer.Dispose();
			m_cullingBoundsBuffer = null;
		}
		NativeTaggedDisposeExtensions.DisposeWithStat(ref m_cullingBoundsArray);
		m_cullingBoundsBuffer = new ComputeBuffer(CullingBoundsLimit, 24, ComputeBufferType.Structured);
		m_cullingBoundsArray = NativeTagFactory.CreateArray<float>(CullingBoundsLimit * 6, Allocator.Persistent, "PlantDrawer");
	}

	public void AddCell(PlantCell cell, bool forceUpdate = false)
	{
		if (m_cellsMap.TryAdd(cell.CullingPos, cell))
		{
			newlyAdded.Add(cell);
			newlyRemoved.Remove(cell);
			m_cellDataDirty = true;
			MarkStateDirty();
			requiredMatrixCount += cell.Length;
			if (forceUpdate)
			{
				needUpdateAll = true;
			}
		}
	}

	public void RemoveCell(PlantCell cell)
	{
		CompletePendingMatrixCopy();
		if (m_cellsMap.Remove(cell.CullingPos))
		{
			newlyRemoved.Add(cell);
			newlyAdded.Remove(cell);
			m_cellDataDirty = true;
			MarkStateDirty();
			requiredMatrixCount -= cell.Length;
		}
	}

	public void MarkStateDirty()
	{
		m_stateDirty = true;
		m_isCSParamDirty = true;
	}

	public void MarkStateDirty(PlantCell cell)
	{
		MarkStateDirty();
	}

	public void RemoveAll()
	{
		CompletePendingMatrixCopy();
		newlyAdded.Clear();
		newlyRemoved.Clear();
		m_cellsMap.Clear();
		m_cellDataDirty = true;
		requiredMatrixCount = 0;
		ReleaseBuffers();
	}

	public void PrePareData(Plane[] frustumPlanes, Vector4[] frustumPlanesV4)
	{
		m_isCSParamDirty = true;
		PrePareDataWithIndices(frustumPlanes, frustumPlanesV4);
	}

	private void EnsureCutGrassDummyBuffers()
	{
		if (m_dummyCutIndexBuffer == null)
		{
			m_dummyCutIndexBuffer = new ComputeBuffer(1, 4, ComputeBufferType.Append);
		}
		if (m_dummyStateBuffer == null)
		{
			m_dummyStateBuffer = new ComputeBuffer(1, 4, ComputeBufferType.Structured);
		}
		if (m_dummyLodIndexBuffer == null)
		{
			m_dummyLodIndexBuffer = new ComputeBuffer(1, 4, ComputeBufferType.Append);
		}
	}

	public void ClearCount(CommandBuffer cmd)
	{
		if (m_inputCount <= 0)
		{
			return;
		}
		for (int i = 0; i < m_lodCount; i++)
		{
			if (m_lodIndexBuffers[i] != null)
			{
				cmd.SetBufferCounterValue(m_lodIndexBuffers[i], 0u);
			}
		}
		if (m_hasCutModel && m_indexBufferCut != null)
		{
			cmd.SetBufferCounterValue(m_indexBufferCut, 0u);
		}
	}

	public void Cull(CommandBuffer cmd, NativeParallelHashMap<int, Bounds> cullingBounds, bool boundsDirty)
	{
		CompletePendingMatrixCopy();
		if (m_inputCount <= 0)
		{
			return;
		}
		if (boundsDirty || m_boundsNum != cullingBounds.Count())
		{
			if (cullingBounds.Count() > CullingBoundsLimit)
			{
				CullingBoundsLimit = cullingBounds.Capacity;
				RecreateBoundsBuffer();
			}
			m_boundsNum = 0;
			foreach (KeyValue<int, Bounds> item in cullingBounds)
			{
				int num = m_boundsNum * 6;
				m_cullingBoundsArray.set_Item(num, item.Value.min.x);
				m_cullingBoundsArray.set_Item(num + 1, item.Value.min.y);
				m_cullingBoundsArray.set_Item(num + 2, item.Value.min.z);
				m_cullingBoundsArray.set_Item(num + 3, item.Value.max.x);
				m_cullingBoundsArray.set_Item(num + 4, item.Value.max.y);
				m_cullingBoundsArray.set_Item(num + 5, item.Value.max.z);
				m_boundsNum++;
			}
			m_cullingBoundsBuffer.SetData(m_cullingBoundsArray);
		}
		cmd.SetComputeBufferParam(m_cullingCs, 0, ShaderConstants.CullBounds, m_cullingBoundsBuffer);
		cmd.SetComputeIntParam(m_cullingCs, ShaderConstants.CullBoundsCount, m_boundsNum);
		if (AzurPlantManager.Instance.AzurRendererData.gpuPlantSettings.enableHizCulling && HizFeature.Enable && !Configs.DebugDisableHizCulling)
		{
			cmd.EnableKeyword(m_cullingCs, in m_hizCullKeyword);
		}
		else
		{
			cmd.DisableKeyword(m_cullingCs, in m_hizCullKeyword);
		}
		if (AzurPlantManager.Instance.AzurRendererData.gpuPlantSettings.enableDensityCulling)
		{
			cmd.EnableKeyword(m_cullingCs, in m_densityCullKeyword);
		}
		else
		{
			cmd.DisableKeyword(m_cullingCs, in m_densityCullKeyword);
		}
		int num2 = ((Configs.ForceDisableLod || m_uavOverLimit || (Configs.DebugLodMode == PlantDebugLodMode.Normal && (!m_groupData.HasLod || !QualityEnableLod()))) ? Mathf.Clamp(Configs.OverLimitLod, 0, m_lodCount - 1) : (-1));
		int num3;
		if (num2 < 0)
		{
			num3 = ((Configs.DebugLodMode != PlantDebugLodMode.Disable) ? 1 : 0);
			if (num3 != 0)
			{
				cmd.EnableKeyword(m_cullingCs, in m_lodCullKeyword);
				goto IL_029c;
			}
		}
		else
		{
			num3 = 0;
		}
		cmd.DisableKeyword(m_cullingCs, in m_lodCullKeyword);
		goto IL_029c;
		IL_029c:
		cmd.SetComputeVectorArrayParam(m_cullingCs, ShaderConstants.CameraFrustumPlanes, m_frustumPlanesV4);
		cmd.SetComputeBufferParam(m_cullingCs, 0, ShaderConstants.CullInputFloats, m_matrixBuffer);
		cmd.SetComputeBufferParam(m_cullingCs, 0, ShaderConstants.CullOutputLods[0], (num2 >= 0) ? m_lodIndexBuffers[num2] : m_lodIndexBuffers[0]);
		if (num3 != 0)
		{
			for (int i = 1; i < m_lodCount; i++)
			{
				cmd.SetComputeBufferParam(m_cullingCs, 0, ShaderConstants.CullOutputLods[i], m_lodIndexBuffers[i]);
			}
			EnsureCutGrassDummyBuffers();
			for (int j = m_lodCount; j < 4; j++)
			{
				cmd.SetComputeBufferParam(m_cullingCs, 0, ShaderConstants.CullOutputLods[j], m_dummyLodIndexBuffer);
			}
			cmd.SetComputeIntParam(m_cullingCs, ShaderConstants.LodCount, m_lodCount);
			float num4 = 1f / (2f * Mathf.Tan(m_camera.fieldOfView * 0.5f * (MathF.PI / 180f)));
			Vector4 val = new Vector4(-1f, -1f, -1f, -1f);
			for (int k = 0; k < 4; k++)
			{
				if (k < m_lodCount)
				{
					val.set_Item(k, m_groupData.lodSize * num4 / Mathf.Max(m_lodRates.get_Item(k), 0.001f));
				}
			}
			cmd.SetComputeVectorParam(m_cullingCs, ShaderConstants.LodDistances, val);
			int val2 = ((Configs.DebugLodMode == PlantDebugLodMode.Force) ? Mathf.Clamp(Configs.DebugLodIndex, 0, m_lodCount - 1) : (-1));
			cmd.SetComputeIntParam(m_cullingCs, ShaderConstants.DebugForceLod, val2);
		}
		if (m_hasCutModel && m_indexBufferCut != null && m_stateBufferMulti != null && m_stateBufferMulti.Current != null)
		{
			cmd.SetComputeBufferParam(m_cullingCs, 0, ShaderConstants.CullOutputCut, m_indexBufferCut);
			cmd.SetComputeBufferParam(m_cullingCs, 0, ShaderConstants.PlantStates, m_stateBufferMulti.Current);
			cmd.SetComputeIntParam(m_cullingCs, ShaderConstants.EnableCutGrass, 1);
		}
		else
		{
			EnsureCutGrassDummyBuffers();
			cmd.SetComputeBufferParam(m_cullingCs, 0, ShaderConstants.CullOutputCut, m_dummyCutIndexBuffer);
			cmd.SetComputeBufferParam(m_cullingCs, 0, ShaderConstants.PlantStates, m_dummyStateBuffer);
			cmd.SetComputeIntParam(m_cullingCs, ShaderConstants.EnableCutGrass, 0);
		}
		cmd.SetComputeIntParam(m_cullingCs, ShaderConstants.Stride, PlantConstants.STRIDE);
		cmd.SetComputeFloatParam(m_cullingCs, ShaderConstants.CullInputCount, m_inputCount);
		cmd.SetComputeFloatParam(m_cullingCs, ShaderConstants.MaxVegetationDistance, AzurPlantManager.Instance.AzurRendererData.gpuPlantSettings.cullingDistance);
		cmd.SetComputeFloatParam(m_cullingCs, ShaderConstants.TotalInputCount, matrixCount);
		cmd.SetComputeBufferParam(m_cullingCs, 0, ShaderConstants.CullValidIndices, matrixIndicesBuffer);
		cmd.SetComputeFloatParam(m_cullingCs, ShaderConstants.PlantMeshSize, m_plantMeshSize);
		cmd.SetComputeFloatParam(m_cullingCs, ShaderConstants.GlobalDensityCulling, AzurPlantManager.Instance.AzurRendererData.gpuPlantSettings.extraDensityCulling);
		cmd.SetComputeVectorParam(m_cullingCs, ShaderConstants.CenterPos, m_camera.transform.position);
		cmd.DispatchCompute(m_cullingCs, 0, m_inputCount / 64 + ((m_inputCount % 64 > 0) ? 1 : 0), 1, 1);
		if (!Configs.ForceNew && !Configs.UseSetData)
		{
			m_matrixIndicesBufferMulti.RequestCmdReadback(cmd, force: true);
		}
		m_isCSParamDirty = false;
		for (int l = 0; l < m_lodCount; l++)
		{
			if (m_lodDrawers[l] != null)
			{
				for (int m = 0; m < m_lodDrawers[l].Length; m++)
				{
					m_lodDrawers[l][m].SetCounterValue(cmd, m_lodIndexBuffers[l]);
				}
			}
		}
		if (m_hasCutModel && m_indexBufferCut != null && m_cutPlantDrawers != null)
		{
			for (int n = 0; n < m_cutPlantDrawers.Length; n++)
			{
				m_cutPlantDrawers[n].SetCounterValue(cmd, m_indexBufferCut);
			}
		}
	}

	public void DrawPreZ(CommandBuffer cmd)
	{
		CompletePendingMatrixCopy();
		if (m_inputCount <= 0)
		{
			return;
		}
		GetDebugDrawLodRange(out var lodStart, out var lodEnd);
		for (int i = lodStart; i < lodEnd; i++)
		{
			if (m_lodDrawers[i] != null)
			{
				for (int j = 0; j < m_lodDrawers[i].Length; j++)
				{
					m_lodDrawers[i][j].DrawPreZ(cmd);
				}
			}
		}
		if (m_hasCutModel && m_cutPlantDrawers != null)
		{
			for (int k = 0; k < m_cutPlantDrawers.Length; k++)
			{
				m_cutPlantDrawers[k].DrawPreZ(cmd);
			}
		}
	}

	public void DrawGBuffer(CommandBuffer cmd)
	{
		CompletePendingMatrixCopy();
		if (m_inputCount <= 0)
		{
			return;
		}
		GetDebugDrawLodRange(out var lodStart, out var lodEnd);
		for (int i = lodStart; i < lodEnd; i++)
		{
			if (m_lodDrawers[i] != null)
			{
				for (int j = 0; j < m_lodDrawers[i].Length; j++)
				{
					m_lodDrawers[i][j].DrawGbuffer(cmd);
				}
			}
		}
		if (m_hasCutModel && m_cutPlantDrawers != null)
		{
			for (int k = 0; k < m_cutPlantDrawers.Length; k++)
			{
				m_cutPlantDrawers[k].DrawGbuffer(cmd);
			}
		}
	}

	private void GetDebugDrawLodRange(out int lodStart, out int lodEnd)
	{
		if (Configs.DebugLodMode == PlantDebugLodMode.Normal)
		{
			lodStart = 0;
			lodEnd = m_lodCount;
		}
		else if (Configs.DebugLodMode == PlantDebugLodMode.Disable)
		{
			lodStart = 0;
			lodEnd = 1;
		}
		else
		{
			lodEnd = (lodStart = Mathf.Clamp(Configs.DebugLodIndex, 0, m_lodCount - 1)) + 1;
		}
	}

	public void SetCamera(Camera cam)
	{
		m_camera = cam;
	}

	public uint ReadVisibleInstanceCount()
	{
		if (m_lodDrawers == null || m_lodCount == 0 || m_lodDrawers[0] == null || m_lodDrawers[0].Length == 0)
		{
			return 0u;
		}
		uint num = 0u;
		for (int i = 0; i < m_lodCount; i++)
		{
			if (m_lodDrawers[i] != null && m_lodDrawers[i].Length != 0)
			{
				num += m_lodDrawers[i][0].ReadInstanceCount();
			}
		}
		return num;
	}

	private static bool QualityEnableLod()
	{
		return ((AzurPipelineQualityIDs.GpuPlant != null) ? AzurPipelineQualityIDs.GpuPlant.Data : AzurPlantManager.Instance.AzurRendererData?.gpuPlantSettings)?.enableLod ?? true;
	}

	public uint GetLodVisibleCount(int lod)
	{
		if (m_lodDrawers == null || lod < 0 || lod >= m_lodCount || m_lodDrawers[lod] == null || m_lodDrawers[lod].Length == 0)
		{
			return 0u;
		}
		return m_lodDrawers[lod][0].ReadInstanceCount();
	}

	public int GetLodFaceCount(int lod)
	{
		if (m_groupData == null || m_groupData.lodUnits == null || lod < 0 || lod >= m_groupData.lodUnits.Length || m_groupData.lodUnits[lod].mesh == null)
		{
			return 0;
		}
		return (int)m_groupData.lodUnits[lod].mesh.GetIndexCount(0) / 3;
	}

	private void InitBuffers()
	{
		using (Markers.InitBuffers.Auto())
		{
			int num = 0;
			foreach (KeyValuePair<int2, PlantCell> item in m_cellsMap)
			{
				num += item.Value.Length;
			}
			if (num != 0)
			{
				SwapBuffers(num);
				validCells.Clear();
				if (matrixCount > continuouseBuffer.Length)
				{
					NativeTaggedDisposeExtensions.DisposeWithStat(ref continuouseBuffer);
					continuouseBuffer = NativeTagFactory.CreateArray<int>(matrixCount, Allocator.Persistent, "PlantDrawer");
					IJobParallelForExtensions.Schedule(new GenerateContinuousJob
					{
						buffer = continuouseBuffer
					}, continuouseBuffer.Length, 10000).Complete();
				}
				InitPool();
			}
		}
	}

	private void ReleaseBuffers()
	{
		using (Markers.ReleaseBuffers.Auto())
		{
			DisposeBuffers();
			validCells.Clear();
			matrixCount = 0;
			m_inputCount = 0;
		}
	}

	private void UpdateMaterialBuffers()
	{
		for (int i = 0; i < m_lodCount; i++)
		{
			if (m_lodDrawers[i] == null)
			{
				continue;
			}
			for (int j = 0; j < m_lodDrawers[i].Length; j++)
			{
				if (!(m_lodDrawers[i][j].material == null))
				{
					m_lodDrawers[i][j].material.SetInt(ShaderConstants.Stride, PlantConstants.STRIDE);
					m_lodDrawers[i][j].material.SetBuffer(ShaderConstants.CullInputFloats, m_matrixBuffer);
					m_lodDrawers[i][j].material.SetBuffer(ShaderConstants.BufLocal2WorldIndices, m_lodIndexBuffers[i]);
				}
			}
		}
		if (!m_hasCutModel || m_cutPlantDrawers == null || m_indexBufferCut == null)
		{
			return;
		}
		for (int k = 0; k < m_cutPlantDrawers.Length; k++)
		{
			if (!(m_cutPlantDrawers[k].material == null))
			{
				m_cutPlantDrawers[k].material.SetInt(ShaderConstants.Stride, PlantConstants.STRIDE);
				m_cutPlantDrawers[k].material.SetBuffer(ShaderConstants.CullInputFloats, m_matrixBuffer);
				m_cutPlantDrawers[k].material.SetBuffer(ShaderConstants.BufLocal2WorldIndices, m_indexBufferCut);
			}
		}
	}

	private void InitPool()
	{
		MatrixPool.Init(matrixCount);
	}

	private void TryUpdateAll()
	{
		MatrixPool.Init(matrixCount);
		if (FetchAll())
		{
			MarkStateDirty();
			if (Configs.UpdateAllWhenPoolIsInvalid || Configs.UpdateCellNumPerFrame <= 0)
			{
				UpdateAll();
			}
			else
			{
				UpdateData();
			}
		}
		else
		{
			needUpdateAll = true;
		}
	}

	private void TryUpdateDirtyOnly()
	{
		using (Markers.DirtyOnly.Auto())
		{
			if (needUpdateAll)
			{
				needUpdateAll = false;
				TryUpdateAll();
			}
			else if (FetchPool())
			{
				if (updateInterval.Start >= 0)
				{
					MarkStateDirty();
				}
				UpdateData();
			}
			else
			{
				TryUpdateAll();
			}
		}
	}

	private bool FetchAll()
	{
		using (Markers.FetchAll.Auto())
		{
			for (int i = 0; i < newlyRemoved.Count; i++)
			{
				newlyRemoved.get_Item(i).interval.Start = -1;
			}
			newlyRemoved.Clear();
			newlyAdded.Clear();
			updateInterval.Start = -1;
			updateInterval.Count = 0;
			if (Configs.UpdateAllWhenPoolIsInvalid || Configs.UpdateCellNumPerFrame <= 0)
			{
				foreach (KeyValuePair<int2, PlantCell> item in m_cellsMap)
				{
					PlantCell value = item.Value;
					value.interval = MatrixPool.Fetch(value.Length);
					if (value.interval.Start < 0)
					{
						return false;
					}
					updateInterval.Append(value.interval);
				}
			}
			else
			{
				addCount = Configs.UpdateCellNumPerFrame * 2;
				if (Configs.UseSetData)
				{
					addCount = 1;
				}
				int num = 0;
				foreach (KeyValuePair<int2, PlantCell> item2 in m_cellsMap)
				{
					newlyAdded.Add(item2.Value);
					num++;
					if (num <= addCount)
					{
						PlantCell value2 = item2.Value;
						value2.interval = MatrixPool.Fetch(value2.Length);
						if (value2.interval.Start < 0)
						{
							return false;
						}
						updateInterval.Append(value2.interval);
					}
				}
			}
			return updateInterval.Start + updateInterval.Count <= matrixCount;
		}
	}

	private unsafe void BuildMatrixCopyBlocks(int stride, int blockBytes, int writeFloatCount)
	{
		using (Markers.UpdateAllBuildCopyBlocks.Auto())
		{
			int num = checked(stride * 4);
			int num2 = Mathf.Max(1, blockBytes / num);
			long num3 = 0L;
			foreach (KeyValuePair<int2, PlantCell> item in m_cellsMap)
			{
				int count = item.Value.interval.Count;
				if (count > 0)
				{
					num3 += 1 + (count - 1) / num2;
				}
			}
			int num4 = checked((int)num3);
			if (!m_matrixCopyBlocks.IsCreated)
			{
				m_matrixCopyBlocks = NativeTagFactory.CreateList<PlantMatrixCopyBlock>(Mathf.Max(16, num4), Allocator.Persistent, "PlantMatrixCopyBlocks");
			}
			else
			{
				m_matrixCopyBlocks.Clear();
				if (m_matrixCopyBlocks.Capacity < num4)
				{
					m_matrixCopyBlocks.Capacity = num4;
				}
			}
			foreach (KeyValuePair<int2, PlantCell> item2 in m_cellsMap)
			{
				PlantCell value = item2.Value;
				int count2 = value.interval.Count;
				if (count2 > 0)
				{
					byte* unsafeReadOnlyPtr = (byte*)value.GetUnsafeReadOnlyPtr();
					int num5;
					for (int i = 0; i < count2; i += num5)
					{
						num5 = Mathf.Min(num2, count2 - i);
						checked
						{
							int num6 = i * num;
							int destinationByteOffset = (value.interval.Start + i) * num;
							m_matrixCopyBlocks.Add(new PlantMatrixCopyBlock
							{
								Source = unsafeReadOnlyPtr + num6,
								DestinationByteOffset = destinationByteOffset,
								ByteCount = num5 * num
							});
						}
					}
				}
			}
		}
	}

	private void ReleaseMatrixCopyBlocks()
	{
		CompletePendingMatrixCopy();
		if (m_matrixCopyBlocks.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_matrixCopyBlocks);
			m_matrixCopyBlocks = default;
		}
	}

	private void EndMatrixWrite(ComputeBuffer buffer, int writeFloatCount, bool copySucceeded)
	{
		bool flag = false;
		try
		{
			using (Markers.UpdateAllEndWrite.Auto())
			{
				buffer.EndWrite<float>(copySucceeded ? writeFloatCount : 0);
			}
			flag = copySucceeded;
		}
		finally
		{
			if (!flag)
			{
				MJLog.LogError("[Plant][PlantDrawer] CopyFailed frame={0}, drawer={1}, floats={2}", Time.frameCount, _idx, writeFloatCount);
				regenBuffers = true;
			}
			if (m_matrixCopyBlocks.IsCreated)
			{
				m_matrixCopyBlocks.Clear();
			}
		}
	}

	private unsafe void UpdateAll()
	{
		using (Markers.UpdateFetchedAll.Auto())
		{
			CompletePendingMatrixCopy();
			int sTRIDE = PlantConstants.STRIDE;
			if (Configs.UseSetData)
			{
				int num = UnsafeUtility.SizeOf<float>();
				NativeArray<float> arr;
				using (Markers.UpdateAllAlloc.Auto())
				{
					arr = NativeTagFactory.CreateArray<float>(m_matrixBuffer.count, Allocator.Temp, "[Plant] UpdateAll");
				}
				int num2 = 0;
				using (Markers.UpdateAllCopyToTemp.Auto())
				{
					float* unsafePtr = (float*)arr.GetUnsafePtr();
					foreach (KeyValuePair<int2, PlantCell> item in m_cellsMap)
					{
						PlantCell value = item.Value;
						UnsafeUtility.MemCpy(unsafePtr + value.interval.Start * sTRIDE, value.GetUnsafeReadOnlyPtr(), sTRIDE * num * value.interval.Count);
						num2 += value.interval.Count;
					}
				}
				using (Markers.UpdateAllSetData.Auto())
				{
					m_matrixBuffer.SetData(arr, 0, 0, sTRIDE * num2);
				}
				using (Markers.UpdateAllDispose.Auto())
				{
					NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
					return;
				}
			}
			int num3 = checked(updateInterval.Count * sTRIDE);
			int count = m_matrixBuffer.count;
			long num4 = (long)num3 * 4L;
			bool enableParallelMatrixCopy = Configs.EnableParallelMatrixCopy;
			int num5 = Math.Max(0, Configs.ParallelMatrixCopyMinBytes);
			int blockBytes = Math.Max(sTRIDE * 4, Configs.ParallelMatrixCopyBlockBytes);
			bool flag = enableParallelMatrixCopy && num3 > 0 && num4 >= num5;
			if (flag)
			{
				BuildMatrixCopyBlocks(sTRIDE, blockBytes, num3);
				flag = m_matrixCopyBlocks.Length > 1;
			}
			ComputeBuffer matrixBuffer = m_matrixBuffer;
			NativeArray<float> nativeArray;
			using (Markers.UpdateAllBeginWrite.Auto(sTRIDE, num3, count))
			{
				nativeArray = m_matrixBuffer.BeginWrite<float>(0, num3);
			}
			bool copySucceeded = false;
			bool flag2 = false;
			try
			{
				using (Markers.UpdateAllCopyToBuffer.Auto())
				{
					if (flag)
					{
						PlantMatrixCopyJob jobData = new PlantMatrixCopyJob
						{
							Blocks = m_matrixCopyBlocks.AsArray(),
							Destination = (byte*)nativeArray.GetUnsafePtr()
						};
						using (Markers.UpdateAllCopySchedule.Auto(num3, m_matrixCopyBlocks.Length))
						{
							m_pendingMatrixCopyHandle = IJobParallelForExtensions.Schedule(jobData, m_matrixCopyBlocks.Length, 1);
							m_pendingMatrixCopyBuffer = matrixBuffer;
							m_pendingMatrixCopyFloatCount = num3;
							m_hasPendingMatrixCopy = true;
							flag2 = true;
						}
						JobHandle.ScheduleBatchedJobs();
					}
					else
					{
						float* unsafePtr2 = (float*)nativeArray.GetUnsafePtr();
						foreach (KeyValuePair<int2, PlantCell> item2 in m_cellsMap)
						{
							PlantCell value2 = item2.Value;
							UnsafeUtility.MemCpy(unsafePtr2 + value2.interval.Start * sTRIDE, value2.GetUnsafeReadOnlyPtr(), (long)sTRIDE * 4L * value2.interval.Count);
						}
					}
				}
				copySucceeded = true;
			}
			catch (Exception arg)
			{
				if (flag2)
				{
					CompletePendingMatrixCopy();
					MJLog.LogError("[Plant][PlantDrawer] PostScheduleError frame={0}, drawer={1}, floats={2}, ex={3}", Time.frameCount, _idx, num3, arg);
				}
				throw;
			}
			finally
			{
				if (!flag2)
				{
					EndMatrixWrite(matrixBuffer, num3, copySucceeded);
				}
			}
		}
	}

	private bool FetchPool()
	{
		using (Markers.Fetch.Auto())
		{
			for (int i = 0; i < newlyRemoved.Count; i++)
			{
				PlantCell plantCell = newlyRemoved.get_Item(i);
				MatrixPool.Remove(plantCell.interval);
				plantCell.interval.Start = -1;
			}
			updateInterval.Start = -1;
			updateInterval.Count = 0;
			if (m_matrixBuffer == null || newlyAdded.Count <= 0)
			{
				return true;
			}
			addCount = ((Configs.UpdateCellNumPerFrame <= 0) ? newlyAdded.Count : Configs.UpdateCellNumPerFrame);
			if (Configs.UseSetData)
			{
				addCount = 1;
			}
			for (int j = 0; j < newlyAdded.Count && j < addCount; j++)
			{
				PlantCell plantCell2 = newlyAdded.get_Item(j);
				plantCell2.interval = MatrixPool.Fetch(plantCell2.Length);
				if (plantCell2.interval.Start < 0)
				{
					return false;
				}
				updateInterval.Append(plantCell2.interval);
			}
			return updateInterval.Start + updateInterval.Count <= matrixCount;
		}
	}

	private unsafe void UpdateData()
	{
		using (Markers.UpdateFetched.Auto())
		{
			CompletePendingMatrixCopy();
			if (!lastIndicesValid || updateInterval.Start < 0)
			{
				return;
			}
			if (updateInterval.Start + updateInterval.Count > matrixCount)
			{
				MJLog.LogError("Wtf? Plant pool {0} out of range: {1}", updateInterval.Start + updateInterval.Count, matrixCount);
				needUpdateAll = true;
				return;
			}
			if (Configs.UseSetData)
			{
				UnsafeUtility.SizeOf<float>();
				int sTRIDE = PlantConstants.STRIDE;
				int num = addCount - 1;
				if (num >= 0 && num < newlyAdded.Count)
				{
					PlantCell plantCell = newlyAdded.get_Item(num);
					newlyAdded.RemoveAt(num);
					m_matrixBuffer.SetData(plantCell.GetArray(), plantCell.Offset, plantCell.interval.Start * sTRIDE, sTRIDE * plantCell.interval.Count);
				}
				return;
			}
			int num2 = UnsafeUtility.SizeOf<float>();
			int sTRIDE2 = PlantConstants.STRIDE;
			float* unsafePtr = (float*)m_matrixBuffer.BeginWrite<float>(updateInterval.Start * sTRIDE2, updateInterval.Count * sTRIDE2).GetUnsafePtr();
			int num3 = addCount - 1;
			while (num3 >= 0 && num3 < newlyAdded.Count)
			{
				PlantCell plantCell2 = newlyAdded.get_Item(num3);
				newlyAdded.RemoveAt(num3);
				UnsafeUtility.MemCpy(unsafePtr + (plantCell2.interval.Start - updateInterval.Start) * sTRIDE2, plantCell2.GetUnsafeReadOnlyPtr(), num2 * sTRIDE2 * plantCell2.interval.Count);
				num3--;
			}
			m_matrixBuffer.EndWrite<float>(updateInterval.Count * sTRIDE2);
		}
	}

	public void CompletePendingMatrixCopy()
	{
		if (!m_hasPendingMatrixCopy)
		{
			return;
		}
		ComputeBuffer pendingMatrixCopyBuffer = m_pendingMatrixCopyBuffer;
		int pendingMatrixCopyFloatCount = m_pendingMatrixCopyFloatCount;
		bool copySucceeded = false;
		try
		{
			using (Markers.UpdateAllCopyComplete.Auto())
			{
				m_pendingMatrixCopyHandle.Complete();
			}
			copySucceeded = true;
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
		finally
		{
			try
			{
				EndMatrixWrite(pendingMatrixCopyBuffer, pendingMatrixCopyFloatCount, copySucceeded);
			}
			finally
			{
				m_pendingMatrixCopyHandle = default;
				m_pendingMatrixCopyBuffer = null;
				m_pendingMatrixCopyFloatCount = 0;
				m_hasPendingMatrixCopy = false;
			}
		}
	}

	private void ReleaseCutBuffers()
	{
		if (m_indexBufferCut != null)
		{
			m_indexBufferCut.Dispose();
			m_indexBufferCut = null;
		}
		if (m_stateBufferMulti != null)
		{
			m_stateBufferMulti.Release();
			m_stateBufferMulti = null;
		}
		if (m_stateArray.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_stateArray);
			m_stateArray = default;
		}
		m_stateDirty = false;
		m_lastStateSetDataFrame = -1;
		m_lastStateSetDataBuf = null;
	}

	private void ReleaseLodBuffers()
	{
		for (int i = 0; i < m_lodIndexBuffers.Length; i++)
		{
			if (m_lodIndexBuffers[i] != null)
			{
				m_lodIndexBuffers[i].Dispose();
				m_lodIndexBuffers[i] = null;
			}
		}
		if (m_dummyLodIndexBuffer != null)
		{
			m_dummyLodIndexBuffer.Dispose();
			m_dummyLodIndexBuffer = null;
		}
	}

	private void TryGenCutBuffers(int num)
	{
		if (!m_hasCutModel)
		{
			return;
		}
		TryGenBuffer(ref m_indexBufferCut, num, 4, ComputeBufferType.Append);
		if (m_stateBufferMulti == null)
		{
			m_stateBufferMulti = new MultiComputeBuffer();
			m_stateBufferMulti.Init(5);
			m_stateBufferMulti.TryNext(num, 4, ComputeBufferType.Structured, ComputeBufferMode.Dynamic);
		}
		if (!m_stateArray.IsCreated || m_stateArray.Length < num)
		{
			if (m_stateArray.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref m_stateArray);
			}
			m_stateArray = NativeTagFactory.CreateArray<uint>(num, Allocator.Persistent, "PlantStateArray");
		}
		m_stateDirty = true;
	}

	private void TryGenLodBuffers(int num)
	{
		for (int i = 0; i < m_lodCount; i++)
		{
			TryGenBuffer(ref m_lodIndexBuffers[i], num, 4, ComputeBufferType.Append);
		}
	}

	private unsafe void UpdateStateBuffer()
	{
		if (!m_hasCutModel || !m_stateDirty || m_stateBufferMulti == null || !m_stateArray.IsCreated)
		{
			return;
		}
		m_stateDirty = false;
		ComputeBuffer computeBuffer = m_stateBufferMulti.TryNext(matrixCount, 4, ComputeBufferType.Structured, ComputeBufferMode.Dynamic);
		if (computeBuffer == null)
		{
			return;
		}
		if (m_lastStateSetDataBuf == computeBuffer && m_lastStateSetDataFrame == Time.frameCount)
		{
			MJLog.LogError("[Plant]{0} state buffer SetData more than once on the same slot in frame {1}", _idx, Time.frameCount);
		}
		m_lastStateSetDataBuf = computeBuffer;
		m_lastStateSetDataFrame = Time.frameCount;
		UnsafeUtility.MemClear(m_stateArray.GetUnsafePtr(), m_stateArray.Length * UnsafeUtility.SizeOf<uint>());
		foreach (KeyValuePair<int2, PlantCell> item in m_cellsMap)
		{
			WriteCellStateToArray(item.Value);
		}
		computeBuffer.SetData(m_stateArray, 0, 0, matrixCount);
	}

	private unsafe void WriteCellStateToArray(PlantCell cell)
	{
		if (cell != null && cell.interval.Start >= 0 && cell.States.IsCreated)
		{
			int start = cell.interval.Start;
			int num = Mathf.Min(cell.Length, m_stateArray.Length - start);
			if (num > 0)
			{
				byte* destination = (byte*)m_stateArray.GetUnsafePtr() + (nint)start * (nint)4;
				uint* unsafeReadOnlyPtr = (uint*)cell.States.GetUnsafeReadOnlyPtr();
				UnsafeUtility.MemCpy(destination, unsafeReadOnlyPtr, num * UnsafeUtility.SizeOf<uint>());
			}
		}
	}

	private void InitExtraBuffers()
	{
		if (!continuouseBuffer.IsCreated)
		{
			continuouseBuffer = NativeTagFactory.CreateArray<int>(PlantConstants.USE_SIMPLE ? 100000 : 500000, Allocator.Persistent, NativeTagId.PlantDrawer_UpdateBuffer);
			IJobParallelForExtensions.Schedule(new GenerateContinuousJob
			{
				buffer = continuouseBuffer
			}, continuouseBuffer.Length, 10000).Complete();
		}
		m_doubleBuffer = Configs.BufferNum >= 2;
		if (m_doubleBuffer)
		{
			m_bufferNum = Configs.BufferNum;
			if (m_matrixIndicesBufferMulti == null)
			{
				m_matrixIndicesBufferMulti = new MultiComputeBuffer();
			}
			m_matrixIndicesBufferMulti.Init(5);
			if (m_matrixBuffers == null)
			{
				m_matrixBuffers = new ComputeBuffer[m_bufferNum];
			}
		}
	}

	private void TryUpdateContinuouseBuffer()
	{
		if (matrixCount > continuouseBuffer.Length)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref continuouseBuffer);
			continuouseBuffer = NativeTagFactory.CreateArray<int>(matrixCount, Allocator.Persistent, "PlantDrawer");
			IJobParallelForExtensions.Schedule(new GenerateContinuousJob
			{
				buffer = continuouseBuffer
			}, continuouseBuffer.Length, 10000).Complete();
		}
	}

	private void EnsureIndexSetDataArray(int capacity)
	{
		if (capacity > 0 && (!m_indexSetDataArray.IsCreated || m_indexSetDataArray.Length < capacity))
		{
			if (m_indexSetDataArray.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref m_indexSetDataArray);
			}
			m_indexSetDataArray = NativeTagFactory.CreateArray<uint>(capacity, Allocator.Persistent, "Plant SetData");
		}
	}

	private void ReleaseIndexSetDataArray()
	{
		if (m_indexSetDataArray.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_indexSetDataArray);
			m_indexSetDataArray = default;
		}
	}

	private void DisposeExtraBuffers()
	{
		if (m_matrixBuffers != null)
		{
			for (int i = 0; i < m_bufferNum; i++)
			{
				if (m_matrixBuffers[i] != null)
				{
					m_matrixBuffers[i].Dispose();
					m_matrixBuffers[i] = null;
				}
			}
		}
		m_matrixIndicesBufferMulti.Release();
		m_matrixBuffer = null;
		matrixIndicesBuffer = null;
	}

	private void DisposeBuffers()
	{
		CompletePendingMatrixCopy();
		if (m_doubleBuffer)
		{
			DisposeExtraBuffers();
		}
		else
		{
			if (m_matrixBuffer != null)
			{
				m_matrixBuffer.Dispose();
				m_matrixBuffer = null;
			}
			if (matrixIndicesBuffer != null)
			{
				matrixIndicesBuffer.Dispose();
				matrixIndicesBuffer = null;
			}
		}
		ReleaseLodBuffers();
		ReleaseCutBuffers();
		ReleaseIndexSetDataArray();
		ReleaseMatrixCopyBlocks();
	}

	private void SwapBuffers(int num)
	{
		CompletePendingMatrixCopy();
		int matrixNumScale = Configs.MatrixNumScale;
		matrixCount = num * matrixNumScale;
		requiredMatrixCount = num;
		if (m_doubleBuffer)
		{
			m_bufferIndex = (m_bufferIndex + 1) % m_bufferNum;
			TryGenMatrixBuffer(matrixCount, ref m_matrixBuffers[m_bufferIndex]);
			TryGenLodBuffers(matrixCount);
			TryGenCutBuffers(matrixCount);
			m_matrixBuffer = m_matrixBuffers[m_bufferIndex];
		}
		else
		{
			TryGenMatrixBuffer(matrixCount, ref m_matrixBuffer);
			TryGenLodBuffers(matrixCount);
			TryGenCutBuffers(matrixCount);
		}
	}

	private static void TryGenMatrixBuffer(int num, ref ComputeBuffer mat)
	{
		int num2 = num * PlantConstants.STRIDE;
		int num3 = ((mat != null) ? mat.count : 0);
		MatrixBufferAction p = ((mat == null) ? MatrixBufferAction.Create : ((num3 < num2) ? MatrixBufferAction.Grow : MatrixBufferAction.Reuse));
		using (Markers.PrepareMatrixBuffer.Auto((int)p, num3, num2))
		{
			TryGenBuffer(ref mat, num2, 4, ComputeBufferType.Structured, Configs.UseSetData ? ComputeBufferMode.Dynamic : ComputeBufferMode.SubUpdates);
		}
	}

	private static void TryGenBuffer(ref ComputeBuffer buffer, int num, int stride, ComputeBufferType t, ComputeBufferMode m = ComputeBufferMode.Immutable)
	{
		if (buffer != null && buffer.count < num)
		{
			buffer.Dispose();
			buffer = null;
		}
		if (buffer == null)
		{
			buffer = new ComputeBuffer(num, stride, t, m);
		}
	}

	private void SwapIndicesBuffer(int num)
	{
		int matrixNumScale = Configs.MatrixNumScale;
		num *= matrixNumScale;
		using (Markers.IndexSwapBuffer.Auto(num, Configs.UseSetData ? 1 : 0, Configs.ForceNew ? 1 : 0))
		{
			matrixIndicesBuffer = m_matrixIndicesBufferMulti.TryNext(num, 4, ComputeBufferType.Structured, Configs.UseSetData ? ComputeBufferMode.Dynamic : ComputeBufferMode.SubUpdates, !Configs.UseSetData, Configs.ForceNew);
		}
	}

	private void OnBufferError()
	{
		if (!m_doubleBuffer)
		{
			bufferCoolDownFrame++;
			bufferCoolDownCounter = bufferCoolDownFrame;
			callbackCounter = 0;
		}
	}

	private unsafe bool UpdateIndexBufferBySubUpdate(int inputCount)
	{
		try
		{
			if (matrixIndicesBuffer == null)
			{
				return false;
			}
			if (inputCount > matrixIndicesBuffer.count)
			{
				regenBuffers = true;
				return false;
			}
			if (!m_doubleBuffer && ++callbackCounter > 3)
			{
				OnBufferError();
				return false;
			}
			if (Configs.UseSetData)
			{
				EnsureIndexSetDataArray(inputCount);
				using (Markers.IndexCopy.Auto(inputCount, validCells.Count))
				{
					inputCount = 0;
					uint* unsafePtr = (uint*)m_indexSetDataArray.GetUnsafePtr();
					uint* unsafePtr2 = (uint*)continuouseBuffer.GetUnsafePtr();
					int num = UnsafeUtility.SizeOf<uint>();
					for (int i = 0; i < validCells.Count; i++)
					{
						PlantCell plantCell = validCells.get_Item(i);
						int start = plantCell.interval.Start;
						if (start < 0)
						{
							Debug.LogError($"[Plant] invalid start location {start}");
							continue;
						}
						int length = plantCell.Length;
						if (start + length > continuouseBuffer.Length)
						{
							regenBuffers = true;
							return false;
						}
						UnsafeUtility.MemCpy(unsafePtr + inputCount, unsafePtr2 + start, length * num);
						inputCount += length;
					}
				}
				using (Markers.IndexSubmit.Auto(inputCount, 1))
				{
					matrixIndicesBuffer.SetData(m_indexSetDataArray, 0, 0, inputCount);
				}
			}
			else
			{
				NativeArray<uint> nativeArray;
				using (Markers.IndexBeginWrite.Auto(_idx, inputCount, matrixIndicesBuffer.count))
				{
					nativeArray = matrixIndicesBuffer.BeginWrite<uint>(0, inputCount);
				}
				using (Markers.IndexCopy.Auto(inputCount, validCells.Count))
				{
					uint* unsafePtr3 = (uint*)nativeArray.GetUnsafePtr();
					uint* unsafePtr4 = (uint*)continuouseBuffer.GetUnsafePtr();
					int num2 = UnsafeUtility.SizeOf<uint>();
					inputCount = 0;
					for (int j = 0; j < validCells.Count; j++)
					{
						PlantCell plantCell2 = validCells.get_Item(j);
						int start2 = plantCell2.interval.Start;
						if (start2 < 0)
						{
							Debug.LogError($"[Plant] invalid start location {start2}");
							continue;
						}
						int length2 = plantCell2.Length;
						if (start2 + length2 > continuouseBuffer.Length)
						{
							regenBuffers = true;
							matrixIndicesBuffer.EndWrite<uint>(inputCount);
							return false;
						}
						UnsafeUtility.MemCpy(unsafePtr3 + inputCount, unsafePtr4 + start2, length2 * num2);
						inputCount += length2;
					}
				}
				using (Markers.IndexSubmit.Auto(inputCount, 0))
				{
					matrixIndicesBuffer.EndWrite<uint>(inputCount);
				}
			}
			m_matrixIndicesBufferMulti.MarkDirty();
			if (!m_doubleBuffer)
			{
				AsyncGPUReadback.Request(matrixIndicesBuffer, 1, 0, OnIndicesBufferDone);
			}
			return true;
		}
		catch (Exception exception)
		{
			OnBufferError();
			Debug.LogException(exception);
			return false;
		}
	}

	private void OnIndicesBufferDone(AsyncGPUReadbackRequest request)
	{
		if (!request.hasError)
		{
			callbackCounter = 0;
			bufferCoolDownFrame = 2;
		}
	}

	private bool CheckDoubleBuffer()
	{
		BufferDirtyReason bufferDirtyReason = BufferDirtyReason.None;
		if (regenBuffers)
		{
			bufferDirtyReason |= BufferDirtyReason.RegenBuffers;
		}
		if (newlyAdded.Count > 0)
		{
			bufferDirtyReason |= BufferDirtyReason.CellsAdded;
		}
		if (newlyRemoved.Count > 0)
		{
			bufferDirtyReason |= BufferDirtyReason.CellsRemoved;
		}
		if (bufferDirtyReason == BufferDirtyReason.None)
		{
			return false;
		}
		int num = 0;
		foreach (KeyValuePair<int2, PlantCell> item in m_cellsMap)
		{
			num += item.Value.Length;
		}
		using (Markers.DoubleBufferDirty.Auto((int)bufferDirtyReason, num))
		{
			if (num <= 0)
			{
				matrixCount = 0;
				m_inputCount = 0;
				return true;
			}
			regenBuffers = false;
			SwapBuffers(num);
			MarkStateDirty();
			UpdateMaterialBuffers();
			TryUpdateContinuouseBuffer();
			InitPool();
			TryUpdateAll();
			return true;
		}
	}

	private bool NormalCheck()
	{
		bool result = false;
		if (m_cellDataDirty || regenBuffers)
		{
			m_cellDataDirty = false;
			if (regenBuffers || requiredMatrixCount > matrixCount || (requiredMatrixCount > 0 && (float)matrixCount * Configs.ResizeRatio > (float)requiredMatrixCount))
			{
				ReleaseBuffers();
				InitBuffers();
				MarkStateDirty();
				UpdateMaterialBuffers();
				regenBuffers = false;
				needUpdateAll = true;
			}
			result = true;
			TryUpdateDirtyOnly();
		}
		else if (m_matrixBuffer != null)
		{
			TryUpdateDirtyOnly();
		}
		return result;
	}

	private void PrePareDataWithIndices(Plane[] frustumPlanes, Vector4[] frustumPlanesV4)
	{
		using (Markers.PrepareWithIndices.Auto())
		{
			CompletePendingMatrixCopy();
			if (requiredMatrixCount <= 0)
			{
				m_inputCount = 0;
				return;
			}
			m_isCSParamDirty = true;
			m_frustumPlanes = frustumPlanes;
			m_frustumPlanesV4 = frustumPlanesV4;
			if (bufferCoolDownCounter > 0)
			{
				bufferCoolDownCounter--;
				return;
			}
			bool flag = false;
			flag = ((!m_doubleBuffer) ? NormalCheck() : CheckDoubleBuffer());
			int num = 0;
			bool flag2 = flag || m_hideNormalDirty;
			m_hideNormalDirty = false;
			if (validCells.Capacity < m_cellsMap.Count)
			{
				validCells.Capacity = m_cellsMap.Count;
			}
			validCells.Clear();
			foreach (KeyValuePair<int2, PlantCell> item in m_cellsMap)
			{
				PlantCell value = item.Value;
				if (value.interval.Start >= 0 && (!m_hideNormalCells || (value.Source == PlantCellSource.Additional && value.AdditionalSource == PlantAdditionalSource.UI)))
				{
					bool flag3 = Configs.IgnoreCpuCulling || GeometryUtility.TestPlanesAABB(m_frustumPlanes, value.Bounds);
					if (value.visible != flag3)
					{
						value.visible = flag3;
						flag2 = true;
					}
					if (flag3)
					{
						validCells.Add(value);
						num += value.Length;
					}
				}
			}
			m_inputCount = num;
			UpdateStateBuffer();
			if (num == 0 || (!flag2 && lastIndicesValid))
			{
				return;
			}
			using (Markers.CopyIndex.Auto())
			{
				if (m_doubleBuffer)
				{
					SwapIndicesBuffer(Mathf.Max(num, matrixCount));
				}
				lastIndicesValid = UpdateIndexBufferBySubUpdate(num);
			}
		}
	}

	public void DoDebug()
	{
		try
		{
			int num = 0;
			for (int i = 0; i < validCells.Count; i++)
			{
				PlantCell plantCell = validCells.get_Item(i);
				int start = plantCell.interval.Start;
				if (start < 0)
				{
					Debug.LogError($"[Plant] invalid start location {start}");
					continue;
				}
				int length = plantCell.Length;
				if (start + length > continuouseBuffer.Length)
				{
					regenBuffers = true;
					break;
				}
				matrixIndicesBuffer.SetData(continuouseBuffer, start, num, length);
				num += length;
			}
		}
		catch (Exception)
		{
		}
	}

	public void DoForceDebug()
	{
		try
		{
			int length = continuouseBuffer.Length;
			int count = matrixIndicesBuffer.count;
			int count2 = math.max(length, count);
			matrixIndicesBuffer.SetData(continuouseBuffer, 0, 0, count2);
		}
		catch (Exception)
		{
		}
	}
}
