using System;
using System.Collections.Generic;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Core;
using Lens.Framework;
using Unity.Profiling;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public class StreamixPipelineMono : MonoBehaviour
{
	private struct InstanceMoveState
	{
		public Vector3 position;

		public Vector3 velocity;

		public float dirTimer;
	}

	private static readonly IStreamixLogger sLog = StreamixLogger.Register("StreamixPipelineMono");

	[Header("Camera / Light")]
	public Camera MainCamera;

	public Light MainLight;

	[SerializeField]
	private int m_ShadowOrthoSize = 50;

	[Header("Prefabs")]
	public List<GameObject> m_Prefabs = new List<GameObject>();

	[Header("Prefab Hashes (Baked Archetypes)")]
	[Tooltip("通过 prefabHash 注册烘焙 Archetype，Mesh/Material 异步加载")]
	public List<string> m_PrefabHashes = new List<string>();

	[Header("Init")]
	[SerializeField]
	private int m_DefaultInstanceCount = 1000;

	[Header("Random Update")]
	public bool addRandomObject;

	public bool removeRandomObject;

	public bool updateRandomObject;

	public bool randomizeObjectTransform;

	public bool randomizeObjectKeyword;

	public int maxObjectCount = 10000;

	[SerializeField]
	private int m_RandomCount = 10;

	[Header("Random Spawn Range")]
	[SerializeField]
	private Vector3 m_SpawnCenter = new Vector3(0f, 0f, 0f);

	[SerializeField]
	private float m_XZRange = 20f;

	[SerializeField]
	private float m_YRange = 2f;

	[Header("Dynamic Move Settings")]
	[SerializeField]
	private float m_MoveSpeed = 1f;

	[SerializeField]
	private float m_MoveSpeedMax = 2f;

	[SerializeField]
	private float m_DirMinTime = 1.5f;

	[SerializeField]
	private float m_DirMaxTime = 5f;

	[SerializeField]
	private float m_BorderPadding;

	[Header("Camera Rotation")]
	[SerializeField]
	private bool m_EnableCameraRotation;

	[SerializeField]
	private float m_RotationSpeed = 10f;

	[Header("Debug")]
	public bool enableDebug;

	public bool enableJob = true;

	public bool enableMonoUpdateManager;

	[Header("Proxy")]
	[SerializeField]
	private bool m_CreateProxies;

	[Header("Bounds Test")]
	[SerializeField]
	private Vector3 m_BoundsSize = new Vector3(2f, 2f, 2f);

	private InstanceMoveState[] m_MoveStates;

	private int[] m_MoveStateGens;

	private int m_MoveStateCapacity;

	private static readonly ProfilerMarker s_MarkerManagerUpdate = new ProfilerMarker("StreamixPipeline::ManagerUpdate");

	private static readonly ProfilerMarker s_MarkerRandomUpdate = new ProfilerMarker("StreamixPipeline::RandomUpdate");

	public StreamixManager Manager;

	private readonly List<ArchetypeHandle> m_ArchetypeInfos = new List<ArchetypeHandle>();

	private readonly List<InstanceHandle> m_ActiveHandles = new List<InstanceHandle>();

	private readonly Dictionary<InstanceHandle, StreamixInstanceProxy> m_HandleToProxy = new Dictionary<InstanceHandle, StreamixInstanceProxy>();

	private Transform m_ProxyParent;

	private int m_NextObjectCount;

	private int m_FrameCount;

	private int m_CreateInstancesAt;

	private bool m_NeedCreateInstances = true;

	public StreamixDebugMono DebugMono;

	private static readonly int s_PropertyId_BaseColor_INST = Shader.PropertyToID("_BaseColor_INST");

	private readonly Dictionary<string, bool> m_RandomKeywords = new Dictionary<string, bool>();

	private bool m_ShowDebugUI = true;

	private Rect m_DebugWindowRect = new Rect(10f, 350f, 420f, 600f);

	private Vector2 m_DebugScrollPos;

	private string m_PrefabPathInput = "";

	public bool enableHiz
	{
		get
		{
			return Manager?.GetHizEnabled() ?? false;
		}
		set
		{
			Manager?.SetHizEnabled(value);
		}
	}

	public bool enableHizDebug
	{
		get
		{
			return Manager?.GetHizDebugEnabled() ?? false;
		}
		set
		{
			Manager?.SetHizDebugEnabled(value);
		}
	}

	public bool enableLodDebug
	{
		get
		{
			return Manager?.GetLodDebugEnabled() ?? false;
		}
		set
		{
			Manager?.SetLodDebugEnabled(value);
		}
	}

	public IReadOnlyList<InstanceHandle> ActiveHandles => m_ActiveHandles;

	public void Start()
	{
		if (enableMonoUpdateManager)
		{
			Initialize();
		}
	}

	public void Initialize()
	{
		InitializeManager();
		InitializeArchetypes();
		InitializeInstances();
	}

	private void InitializeManager()
	{
		if (enableMonoUpdateManager)
		{
			if (Manager == null)
			{
				Manager = new StreamixManager();
			}
			if (MainCamera != null)
			{
				Manager.SetMainCamera(MainCamera);
				Manager.SetTraceTransform(MainCamera.transform);
			}
			if (MainLight != null)
			{
				Manager.SetMainLight(MainLight);
			}
			if (DebugMono != null)
			{
				DebugMono.Init(Manager);
			}
		}
		Manager?.Initialize("streamix_pipeline_mono", "Standalone");
		if (m_CreateProxies)
		{
			GameObject gameObject = new GameObject("InstanceProxies");
			gameObject.transform.SetParent(transform);
			m_ProxyParent = gameObject.transform;
		}
	}

	private void InitializeArchetypes()
	{
		if (m_Prefabs != null)
		{
			foreach (GameObject prefab in m_Prefabs)
			{
				if (!(prefab == null))
				{
					ArchetypeHandle item = Manager?.RegisterArchetype(prefab) ?? ArchetypeHandle.Invalid;
					if (item.ArchetypeId >= 0)
					{
						m_ArchetypeInfos.Add(item);
					}
				}
			}
		}
		if (m_PrefabHashes != null)
		{
			foreach (string prefabHash in m_PrefabHashes)
			{
				if (!string.IsNullOrEmpty(prefabHash))
				{
					ArchetypeHandle item2 = Manager?.RegisterArchetype(prefabHash) ?? ArchetypeHandle.Invalid;
					if (item2.ArchetypeId >= 0)
					{
						m_ArchetypeInfos.Add(item2);
					}
				}
			}
		}
		if (m_ArchetypeInfos.Count == 0)
		{
			sLog.Error("No valid archetypes registered.");
		}
	}

	private void InitializeInstances()
	{
		m_NeedCreateInstances = true;
		m_CreateInstancesAt = m_FrameCount + 15;
	}

	public void Update()
	{
		if (Manager == null)
		{
			return;
		}
		if (m_NeedCreateInstances && m_FrameCount >= m_CreateInstancesAt)
		{
			for (int i = 0; i < m_DefaultInstanceCount; i++)
			{
				SpawnInstance();
			}
			m_NeedCreateInstances = false;
		}
		if (m_EnableCameraRotation && MainCamera != null)
		{
			Vector3 eulerAngles = MainCamera.transform.eulerAngles;
			eulerAngles.y += m_RotationSpeed * Time.deltaTime;
			MainCamera.transform.eulerAngles = eulerAngles;
		}
		using (s_MarkerRandomUpdate.Auto())
		{
			TestRandomUpdate();
		}
		Manager.SetEnableJob(enableJob);
		m_FrameCount++;
	}

	public void LateUpdate()
	{
		if (Manager == null)
		{
			return;
		}
		Transform traceTransform = Manager.GetTraceTransform();
		if (traceTransform != null)
		{
			m_SpawnCenter = traceTransform.position;
		}
		else if (MainCamera != null)
		{
			m_SpawnCenter = MainCamera.transform.position;
		}
		if (!enableMonoUpdateManager)
		{
			return;
		}
		using (s_MarkerManagerUpdate.Auto())
		{
			Manager.Update();
		}
	}

	public void OnDestroy()
	{
		if (Manager == null)
		{
			return;
		}
		sLog.Info("Destroyed {0} proxies.", m_HandleToProxy.Count);
		foreach (KeyValuePair<InstanceHandle, StreamixInstanceProxy> item in m_HandleToProxy)
		{
			if (item.Value != null)
			{
				UnityEngine.Object.Destroy(item.Value.gameObject);
			}
		}
		m_HandleToProxy.Clear();
		sLog.Info("Unregistered {0} instances.", m_ActiveHandles.Count);
		foreach (InstanceHandle activeHandle in m_ActiveHandles)
		{
			InstanceHandle handle = activeHandle;
			Manager.UnregisterInstance(in handle);
		}
		m_ActiveHandles.Clear();
		sLog.Info("Unregistered {0} archetypes.", m_ArchetypeInfos.Count);
		foreach (ArchetypeHandle archetypeInfo in m_ArchetypeInfos)
		{
			ArchetypeHandle handle2 = archetypeInfo;
			Manager.UnregisterArchetype(in handle2);
		}
		m_ArchetypeInfos.Clear();
		Manager.Dispose();
		Manager = null;
	}

	public void EnableRandomUpdate()
	{
		addRandomObject = !addRandomObject;
		removeRandomObject = !removeRandomObject;
		updateRandomObject = !updateRandomObject;
	}

	public void ToggleCameraRotation()
	{
		m_EnableCameraRotation = !m_EnableCameraRotation;
	}

	private void TestRandomUpdate()
	{
		if (addRandomObject)
		{
			for (int i = 0; i < m_RandomCount; i++)
			{
				if (m_NextObjectCount >= maxObjectCount)
				{
					break;
				}
				SpawnInstance();
			}
		}
		if (removeRandomObject && m_ActiveHandles.Count > 0)
		{
			int num = Mathf.Min(m_RandomCount, m_ActiveHandles.Count);
			for (int j = 0; j < num; j++)
			{
				int num2 = m_ActiveHandles.Count - 1 - j;
				int num3 = UnityEngine.Random.Range(0, num2 + 1);
				List<InstanceHandle> activeHandles = m_ActiveHandles;
				int index = num2;
				List<InstanceHandle> activeHandles2 = m_ActiveHandles;
				int index2 = num3;
				InstanceHandle instanceHandle = m_ActiveHandles.get_Item(num3);
				InstanceHandle instanceHandle2 = m_ActiveHandles.get_Item(num2);
				InstanceHandle instanceHandle3;
				activeHandles.set_Item(index, instanceHandle3 = instanceHandle);
				activeHandles2.set_Item(index2, instanceHandle3 = instanceHandle2);
			}
			for (int k = 0; k < num; k++)
			{
				DestroyInstanceAtTail();
			}
		}
		if (updateRandomObject && m_ActiveHandles.Count > 0)
		{
			int num4 = Mathf.Min(m_RandomCount, m_ActiveHandles.Count);
			for (int l = 0; l < num4; l++)
			{
				int num5 = UnityEngine.Random.Range(l, m_ActiveHandles.Count);
				List<InstanceHandle> activeHandles3 = m_ActiveHandles;
				int index2 = l;
				List<InstanceHandle> activeHandles2 = m_ActiveHandles;
				int index = num5;
				InstanceHandle instanceHandle2 = m_ActiveHandles.get_Item(num5);
				InstanceHandle instanceHandle = m_ActiveHandles.get_Item(l);
				InstanceHandle instanceHandle3;
				activeHandles3.set_Item(index2, instanceHandle3 = instanceHandle2);
				activeHandles2.set_Item(index, instanceHandle3 = instanceHandle);
			}
			for (int m = 0; m < num4; m++)
			{
				RandomUpdateInstance(m_ActiveHandles.get_Item(m));
			}
		}
	}

	private void SpawnInstance()
	{
		if (m_ArchetypeInfos.Count == 0)
		{
			return;
		}
		ArchetypeHandle archetypeHandle = m_ArchetypeInfos.get_Item(UnityEngine.Random.Range(0, m_ArchetypeInfos.Count));
		RandomTransformData(out var transformData);
		InstanceHandle handle = Manager.RegisterInstance(in archetypeHandle, in transformData, m_ActiveHandles.Count);
		if (!(handle == InstanceHandle.Invalid))
		{
			GetPositionBasedColor(transformData.position, out var color);
			Manager.SetVector(in handle, s_PropertyId_BaseColor_INST, in color);
			Dictionary<string, bool> initialKeywords = RandomSetKeyword(handle);
			if (m_CreateProxies)
			{
				CreateProxyForInstance(in archetypeHandle, in handle, in transformData, (Color)color, initialKeywords);
			}
			m_ActiveHandles.Add(handle);
			m_NextObjectCount++;
			int index = handle.Index;
			EnsureMoveStateCapacity(index);
			m_MoveStates[index] = CreateMoveState(transformData.position);
			m_MoveStateGens[index] = handle.Generation;
		}
	}

	private void DestroyInstanceAtTail()
	{
		if (m_ActiveHandles.Count == 0)
		{
			return;
		}
		int index = m_ActiveHandles.Count - 1;
		InstanceHandle handle = m_ActiveHandles.get_Item(index);
		Manager.UnregisterInstance(in handle);
		m_ActiveHandles.RemoveAt(index);
		m_NextObjectCount--;
		int index2 = handle.Index;
		if (index2 >= 0 && index2 < m_MoveStateCapacity)
		{
			m_MoveStateGens[index2]++;
		}
		if (m_CreateProxies && m_HandleToProxy.TryGetValue(handle, out var value))
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value.gameObject);
			}
			m_HandleToProxy.Remove(handle);
		}
	}

	private void RandomUpdateInstance(InstanceHandle handle)
	{
		if (randomizeObjectKeyword)
		{
			RandomSetKeyword(handle);
		}
		if (!randomizeObjectTransform)
		{
			return;
		}
		int index = handle.Index;
		if (index < 0 || index >= m_MoveStateCapacity || m_MoveStateGens[index] != handle.Generation)
		{
			EnsureMoveStateCapacity((index >= 0) ? index : 0);
			m_MoveStates[(index >= 0) ? index : 0] = CreateMoveState(Vector3.zero);
			m_MoveStateGens[(index >= 0) ? index : 0] = handle.Generation;
			return;
		}
		InstanceMoveState instanceMoveState = m_MoveStates[index];
		instanceMoveState.dirTimer -= Time.deltaTime;
		if (instanceMoveState.dirTimer <= 0f)
		{
			instanceMoveState.velocity = RandomVelocity();
			instanceMoveState.dirTimer = UnityEngine.Random.Range(m_DirMinTime, m_DirMaxTime);
		}
		Vector3 position = instanceMoveState.position + instanceMoveState.velocity * Time.deltaTime;
		float borderPadding = m_BorderPadding;
		if (position.x < m_SpawnCenter.x - m_XZRange + borderPadding || position.x > m_SpawnCenter.x + m_XZRange - borderPadding)
		{
			instanceMoveState.velocity.x = 0f - instanceMoveState.velocity.x;
			position.x = Mathf.Clamp(position.x, m_SpawnCenter.x - m_XZRange + borderPadding, m_SpawnCenter.x + m_XZRange - borderPadding);
			instanceMoveState.dirTimer = UnityEngine.Random.Range(m_DirMinTime, m_DirMaxTime);
		}
		if (position.z < m_SpawnCenter.z - m_XZRange + borderPadding || position.z > m_SpawnCenter.z + m_XZRange - borderPadding)
		{
			instanceMoveState.velocity.z = 0f - instanceMoveState.velocity.z;
			position.z = Mathf.Clamp(position.z, m_SpawnCenter.z - m_XZRange + borderPadding, m_SpawnCenter.z + m_XZRange - borderPadding);
			instanceMoveState.dirTimer = UnityEngine.Random.Range(m_DirMinTime, m_DirMaxTime);
		}
		float num = Mathf.Min(1f, m_YRange * 0.05f);
		float num2 = m_SpawnCenter.y - m_YRange / 2f;
		float num3 = m_SpawnCenter.y + m_YRange / 2f;
		if (position.y < num2 + num || position.y > num3 - num)
		{
			instanceMoveState.velocity.y = 0f - instanceMoveState.velocity.y;
			position.y = Mathf.Clamp(position.y, num2 + num, num3 - num);
			instanceMoveState.dirTimer = UnityEngine.Random.Range(m_DirMinTime, m_DirMaxTime);
		}
		instanceMoveState.position = position;
		m_MoveStates[index] = instanceMoveState;
		Vector3 vector = new Vector3(instanceMoveState.velocity.x, 0f, instanceMoveState.velocity.z);
		TransformData transformData = new TransformData(in position, (vector.sqrMagnitude > 0.0001f) ? Quaternion.LookRotation(vector.normalized, Vector3.up) : Quaternion.identity, Vector3.one);
		Manager.SetTransform(in handle, in transformData);
		if (m_CreateProxies && m_HandleToProxy.TryGetValue(handle, out var value))
		{
			value.transform.SetPositionAndRotation(transformData.position, transformData.quaternion);
			value.transform.localScale = transformData.scale;
		}
	}

	private void EnsureMoveStateCapacity(int requiredIndex)
	{
		if (requiredIndex >= m_MoveStateCapacity)
		{
			int num = ((requiredIndex >= 1024) ? (requiredIndex * 2) : Mathf.Max(1024, m_MoveStateCapacity * 2));
			InstanceMoveState[] array = new InstanceMoveState[num];
			int[] array2 = new int[num];
			if (m_MoveStates != null)
			{
				Array.Copy(m_MoveStates, array, m_MoveStates.Length);
				Array.Copy(m_MoveStateGens, array2, m_MoveStateGens.Length);
			}
			m_MoveStates = array;
			m_MoveStateGens = array2;
			m_MoveStateCapacity = num;
		}
	}

	private InstanceMoveState CreateMoveState(Vector3 spawnPosition)
	{
		return new InstanceMoveState
		{
			position = spawnPosition,
			velocity = RandomVelocity(),
			dirTimer = UnityEngine.Random.Range(m_DirMinTime, m_DirMaxTime)
		};
	}

	private Vector3 RandomVelocity()
	{
		float num = UnityEngine.Random.Range(m_MoveSpeed, m_MoveSpeedMax);
		float f = UnityEngine.Random.Range(0f, 360f) * (MathF.PI / 180f);
		float y = UnityEngine.Random.Range((0f - m_MoveSpeed) * 0.1f, m_MoveSpeed * 0.1f);
		return new Vector3(Mathf.Cos(f) * num, y, Mathf.Sin(f) * num);
	}

	private void RandomTransformData(out TransformData transformData)
	{
		float num = UnityEngine.Random.Range(0.5f, 1f);
		transformData = new TransformData(new Vector3(m_SpawnCenter.x + UnityEngine.Random.Range(0f - m_XZRange, m_XZRange), m_SpawnCenter.y + UnityEngine.Random.Range((0f - m_YRange) / 2f, m_YRange / 2f), m_SpawnCenter.z + UnityEngine.Random.Range(0f - m_XZRange, m_XZRange)), Quaternion.AngleAxis(UnityEngine.Random.Range(0f, 360f), Vector3.up), new Vector3(num, num, num));
	}

	private Dictionary<string, bool> RandomSetKeyword(InstanceHandle handle)
	{
		m_RandomKeywords.Clear();
		bool value = UnityEngine.Random.value > 0.5f;
		bool value2 = UnityEngine.Random.value > 0.5f;
		Manager.SetKeyword(in handle, "_VERTEX_ANIMATION", value);
		Manager.SetKeyword(in handle, "_FADE_ON", value2);
		m_RandomKeywords.set_Item("_VERTEX_ANIMATION", value);
		m_RandomKeywords.set_Item("_FADE_ON", value2);
		return m_RandomKeywords;
	}

	private void GetPositionBasedColor(Vector3 position, out Vector4 color)
	{
		float h = (position.x - (m_SpawnCenter.x - m_XZRange)) / (m_XZRange * 2f);
		float num = (position.y - (m_SpawnCenter.y - m_YRange / 2f)) / m_YRange;
		float num2 = (position.z - (m_SpawnCenter.z - m_XZRange)) / (m_XZRange * 2f);
		color = Color.HSVToRGB(h, 0.7f + num * 0.3f, 0.6f + num2 * 0.4f);
	}

	private void CreateProxyForInstance(in ArchetypeHandle archetypeHandle, in InstanceHandle instanceHandle, in TransformData transformData, in Color initialColor, Dictionary<string, bool> initialKeywords)
	{
		if (!(m_ProxyParent == null))
		{
			GameObject gameObject = new GameObject($"Proxy_{instanceHandle.ProxyIndex}");
			gameObject.transform.SetParent(m_ProxyParent);
			gameObject.transform.position = transformData.position;
			gameObject.transform.rotation = transformData.quaternion;
			gameObject.transform.localScale = transformData.scale;
			StreamixInstanceProxy streamixInstanceProxy = gameObject.AddComponent<StreamixInstanceProxy>();
			streamixInstanceProxy.Initialize(Manager, in archetypeHandle, in instanceHandle, in initialColor, initialKeywords);
			m_HandleToProxy.set_Item(instanceHandle, streamixInstanceProxy);
		}
	}

	private void OnDrawGizmos()
	{
		if (enableDebug && Manager != null)
		{
			Manager.OnDrawGizmos();
		}
	}

	public void SpawnBoundsInstance()
	{
		if (Manager == null)
		{
			sLog.Error("Manager is null, cannot spawn Bounds instance.");
			return;
		}
		if (m_Prefabs == null || m_Prefabs.Count == 0)
		{
			sLog.Error("No prefabs available, add at least one prefab to m_Prefabs.");
			return;
		}
		Bounds bounds = new Bounds(Vector3.zero, m_BoundsSize);
		ArchetypeHandle archetypeHandle = Manager.RegisterArchetype(bounds);
		if (archetypeHandle.ArchetypeId < 0)
		{
			sLog.Error("Failed to register Bounds archetype.");
			return;
		}
		m_ArchetypeInfos.Add(archetypeHandle);
		Vector3 position = m_SpawnCenter + ((MainCamera != null) ? (MainCamera.transform.forward * 5f) : (Vector3.forward * 5f));
		TransformData transformData = new TransformData(in position, Quaternion.identity, Vector3.one);
		InstanceHandle instanceHandle = Manager.RegisterInstance(in archetypeHandle, in transformData, m_ActiveHandles.Count);
		if (instanceHandle == InstanceHandle.Invalid)
		{
			sLog.Error("Failed to register Bounds instance.");
			return;
		}
		m_ActiveHandles.Add(instanceHandle);
		m_NextObjectCount++;
		int index = instanceHandle.Index;
		EnsureMoveStateCapacity(index);
		m_MoveStates[index] = CreateMoveState(position);
		m_MoveStateGens[index] = instanceHandle.Generation;
		GameObject gameObject = UnityEngine.Object.Instantiate(m_Prefabs.get_Item(UnityEngine.Random.Range(0, m_Prefabs.Count)), position, Quaternion.identity);
		gameObject.name = $"BoundsProxy_{instanceHandle.Index}";
		StreamixInstanceProxy streamixInstanceProxy = gameObject.AddComponent<StreamixInstanceProxy>();
		streamixInstanceProxy.Initialize(Manager, in archetypeHandle, in instanceHandle, Color.cyan, null);
		m_HandleToProxy.set_Item(instanceHandle, streamixInstanceProxy);
		sLog.Info("Spawned Bounds instance: ArchetypeId={0}, Bounds={1}, Pos={2}", archetypeHandle.ArchetypeId, m_BoundsSize, position);
	}

	public void ClearInstances()
	{
		if (Manager == null)
		{
			return;
		}
		sLog.Info("Clearing instances...");
		foreach (KeyValuePair<InstanceHandle, StreamixInstanceProxy> item in m_HandleToProxy)
		{
			if (item.Value != null)
			{
				UnityEngine.Object.Destroy(item.Value.gameObject);
			}
		}
		m_HandleToProxy.Clear();
		foreach (InstanceHandle activeHandle in m_ActiveHandles)
		{
			InstanceHandle handle = activeHandle;
			Manager.UnregisterInstance(in handle);
		}
		m_ActiveHandles.Clear();
		m_NextObjectCount = 0;
		if (m_MoveStates != null)
		{
			Array.Clear(m_MoveStates, 0, m_MoveStates.Length);
			Array.Clear(m_MoveStateGens, 0, m_MoveStateGens.Length);
		}
		foreach (ArchetypeHandle archetypeInfo in m_ArchetypeInfos)
		{
			ArchetypeHandle handle2 = archetypeInfo;
			Manager.UnregisterArchetype(in handle2);
		}
		m_ArchetypeInfos.Clear();
		if (m_ProxyParent != null)
		{
			UnityEngine.Object.Destroy(m_ProxyParent.gameObject);
			m_ProxyParent = null;
		}
		sLog.Info("Instances cleared.");
	}

	public void ClearScene()
	{
		if (Manager != null)
		{
			ClearInstances();
			Manager.Clear();
			sLog.Info("Scene cleared.");
		}
	}

	public void ReinitializeScene()
	{
		if (Manager == null)
		{
			sLog.Error("Manager is null, cannot reinitialize.");
			return;
		}
		ClearScene();
		InitializeArchetypes();
		InitializeInstances();
		sLog.Info("Scene reinitialized.");
	}

	public void TogglePipelineDebugUI()
	{
		m_ShowDebugUI = !m_ShowDebugUI;
	}

	public void ToggleDebugUI()
	{
		if (Manager != null)
		{
			Manager.ToggleDebugUI(!Manager.DebugVisible);
		}
	}

	public void OnGUI()
	{
		if (m_ShowDebugUI)
		{
			m_DebugWindowRect = GUI.Window(22361, m_DebugWindowRect, DrawDebugWindowContent, "Streamix Pipeline Debug");
		}
	}

	private void DrawDebugWindowContent(int windowId)
	{
		m_DebugScrollPos = GUILayout.BeginScrollView(m_DebugScrollPos);
		GUILayout.Space(2f);
		GUILayout.Label("<b>Status</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		GUILayout.Label("  Manager        : " + ((Manager != null) ? "<color=#7FFF7F>Ready</color>" : "<color=#FF6666>Null</color>"), StreamixDebugStyles.Label);
		if (Manager != null)
		{
			GUILayout.Label($"  Active Instances : <color=#FFE066>{m_ActiveHandles.Count}</color>", StreamixDebugStyles.Label);
			GUILayout.Label($"  Archetypes       : {m_ArchetypeInfos.Count}", StreamixDebugStyles.Label);
		}
		GUILayout.Label($"  Enable Job       : {enableJob}", StreamixDebugStyles.Label);
		GUILayout.Label($"  Enable Debug     : {enableDebug}", StreamixDebugStyles.Label);
		GUILayout.Label($"  Enable LOD Debug   : {enableLodDebug}", StreamixDebugStyles.Label);
		GUILayout.Label($"  Enable Hiz Culling : {enableHiz}", StreamixDebugStyles.Label);
		GUILayout.EndVertical();
		GUILayout.Space(4f);
		GUILayout.Label("<b>Actions</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		if (GUILayout.Button("初始化组件", GUILayout.Height(22f)))
		{
			Initialize();
		}
		if (GUILayout.Button("切换随机操作", GUILayout.Height(22f)))
		{
			EnableRandomUpdate();
		}
		if (GUILayout.Button("切换摄像机旋转", GUILayout.Height(22f)))
		{
			ToggleCameraRotation();
		}
		if (GUILayout.Button("清空实例", GUILayout.Height(22f)))
		{
			ClearInstances();
		}
		if (GUILayout.Button("销毁组件", GUILayout.Height(22f)))
		{
			ClearScene();
		}
		if (GUILayout.Button("重新初始化场景", GUILayout.Height(22f)))
		{
			ReinitializeScene();
		}
		if (GUILayout.Button("创建Bounds实例", GUILayout.Height(22f)))
		{
			SpawnBoundsInstance();
		}
		if (GUILayout.Button("开关 Manager UI", GUILayout.Height(22f)))
		{
			ToggleDebugUI();
		}
		if (GUILayout.Button("开关 Pipeline UI", GUILayout.Height(22f)))
		{
			TogglePipelineDebugUI();
		}
		GUILayout.EndVertical();
		GUILayout.Space(4f);
		GUILayout.Label("<b>Registered Prefabs</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		if (m_Prefabs == null || m_Prefabs.Count == 0)
		{
			GUILayout.Label("  <i>No prefabs registered</i>", StreamixDebugStyles.Label);
		}
		else
		{
			for (int i = 0; i < m_Prefabs.Count; i++)
			{
				GameObject gameObject = m_Prefabs.get_Item(i);
				string arg = ((gameObject != null) ? gameObject.name : "<color=#FF6666>None</color>");
				GUILayout.Label($"  [{i}] {arg}", StreamixDebugStyles.Label);
			}
		}
		GUILayout.EndVertical();
		GUILayout.Label("<b>Registered PrefabHashes (Baked)</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		if (m_PrefabHashes == null || m_PrefabHashes.Count == 0)
		{
			GUILayout.Label("  <i>No prefab hashes registered</i>", StreamixDebugStyles.Label);
		}
		else
		{
			for (int j = 0; j < m_PrefabHashes.Count; j++)
			{
				string text = m_PrefabHashes.get_Item(j);
				string arg2 = ((!string.IsNullOrEmpty(text)) ? text : "<color=#FF6666>Empty</color>");
				GUILayout.Label($"  [{j}] {arg2}", StreamixDebugStyles.Label);
			}
		}
		GUILayout.EndVertical();
		GUILayout.Space(4f);
		GUILayout.Label("<b>Manual Instantiate</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		m_PrefabPathInput = GUILayout.TextField(m_PrefabPathInput, GUILayout.MinWidth(360f));
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Add Prefab", GUILayout.Width(170f), GUILayout.Height(22f)) && !string.IsNullOrEmpty(m_PrefabPathInput))
		{
			GameObject result = AzurAssets.InstantiateSync(m_PrefabPathInput).Result;
			if (result != null)
			{
				sLog.Info("Instantiated: {0}", m_PrefabPathInput);
				m_Prefabs.Add(result);
			}
			else
			{
				sLog.Error("Failed to instantiate: {0}", m_PrefabPathInput);
			}
		}
		if (GUILayout.Button("Add PrefabHash", GUILayout.Width(170f), GUILayout.Height(22f)) && !string.IsNullOrEmpty(m_PrefabPathInput))
		{
			m_PrefabHashes.Add(m_PrefabPathInput);
		}
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		GUILayout.Space(2f);
		GUILayout.EndScrollView();
		GUI.DragWindow();
	}
}
