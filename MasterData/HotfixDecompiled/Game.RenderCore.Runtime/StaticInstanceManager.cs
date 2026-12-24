[ExecuteInEditMode]
public class StaticInstanceManager : MonoBehaviour
{
	[Serializable]
	public class Group
	{
		[FormerlySerializedAs("materail")]
		public Material material;

		[SerializeField]
		public Mesh mesh;

		public int subMeshIndex;

		public int lightmapIndex;

		public ReflectionProbe reflectionProbe;

		[NonSerialized]
		public MaterialPropertyBlock block;

		[NonSerialized]
		public bool lightmap;

		[NonSerialized]
		public bool shadowMask;

		[NonSerialized]
		public string sortString;

		[NonSerialized]
		public int depthNormalPassIndex = -1;

		[NonSerialized]
		public int depthOnlyPassIndex = -1;

		[SerializeField]
		public int ignoreHeightFogPassIndex = -1;

		[Conditional("UNITY_EDITOR")]
		public void GenerateSortString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(((Material)(material)).renderQueue);
			stringBuilder.Append(((UnityEngine.Object)(((Material)(material)).shader)).name);
			string[] array = ((Material)(material)).shaderKeywords;
			Array.Sort(array);
			string[] array2 = array;
			foreach (string value in array2)
			{
				stringBuilder.Append(value);
			}
			stringBuilder.Append(((UnityEngine.Object)(material)).GetInstanceID());
			stringBuilder.Append(lightmapIndex);
			ReflectionProbe reflectionProbe = this.reflectionProbe;
			stringBuilder.Append(((object)reflectionProbe != null) ? ((UnityEngine.Object)(reflectionProbe)).GetInstanceID() : 0);
			stringBuilder.Append(((UnityEngine.Object)(mesh)).GetInstanceID());
			stringBuilder.Append(subMeshIndex);
			stringBuilder.Append(ignoreHeightFogPassIndex);
			sortString = stringBuilder.ToString();
		}

		public void InitMaterialPropertyBlock()
		{
			block = new MaterialPropertyBlock();
			if (lightmapIndex >= 0 && lightmapIndex < LightmapSettings.lightmaps.Length)
			{
				LightmapData lightmapData = LightmapSettings.lightmaps[lightmapIndex];
				if ((UnityEngine.Object)(((LightmapData)(lightmapData)).lightmapColor) != (UnityEngine.Object)(null))
				{
					((MaterialPropertyBlock)(block)).SetTexture((string)("unity_Lightmap"), (Texture)(((LightmapData)(lightmapData)).lightmapColor));
					lightmap = true;
				}
				if ((UnityEngine.Object)(((LightmapData)(lightmapData)).lightmapDir) != (UnityEngine.Object)(null))
				{
					((MaterialPropertyBlock)(block)).SetTexture((string)("unity_LightmapInd"), (Texture)(((LightmapData)(lightmapData)).lightmapDir));
					lightmap = true;
				}
				if ((UnityEngine.Object)(((LightmapData)(lightmapData)).shadowMask) != (UnityEngine.Object)(null))
				{
					((MaterialPropertyBlock)(block)).SetTexture((string)("unity_ShadowMask"), (Texture)(((LightmapData)(lightmapData)).shadowMask));
					shadowMask = true;
				}
			}
			if ((UnityEngine.Object)(reflectionProbe) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((ReflectionProbe)(reflectionProbe)).customBakedTexture) != (UnityEngine.Object)(null))
			{
				((MaterialPropertyBlock)(block)).SetTexture((string)("unity_SpecCube0"), (Texture)(((ReflectionProbe)(reflectionProbe)).customBakedTexture));
			}
			else if ((UnityEngine.Object)(StaticInstanceManager.DefaultCube) != (UnityEngine.Object)(null))
			{
				((MaterialPropertyBlock)(block)).SetTexture((string)("unity_SpecCube0"), (Texture)(StaticInstanceManager.DefaultCube));
			}
		}

		public override int GetHashCode()
		{
			return mesh.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj is Group obj2 && (UnityEngine.Object)(obj2.material) == (UnityEngine.Object)(material) && (UnityEngine.Object)(obj2.mesh) == (UnityEngine.Object)(mesh) && obj2.subMeshIndex == subMeshIndex && obj2.lightmapIndex == lightmapIndex)
			{
				return (UnityEngine.Object)(obj2.reflectionProbe) == (UnityEngine.Object)(reflectionProbe);
			}
			return false;
		}
	}

	[Serializable]
	private struct Instance : IEqualityComparer
	{
		public bool isHide;

		public bool isPillars;

		public sbyte lightmapIndex;

		public short groupIndex;

		public short texIndex;

		public short lod;

		public short rendererIndex;

		public int layerMask;

		public Bounds bounds;

		public float3 worldPos;

		public float3 totalDelta;

		public float4 lightmapST;

		public float4x3 transform;

		public new unsafe bool Equals(object x, object y)
		{
			Instance instance = (Instance)x;
			Instance instance2 = (Instance)y;
			if ((instance.bounds) == (instance2.bounds))
			{
				return ((float4x3*)((nint)(&instance.transform)))->Equals((instance2.transform));
			}
			return false;
		}

		public unsafe override bool Equals(object obj)
		{
			return ((StaticInstanceManager.Instance*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((this), (obj));
		}

		public int GetHashCode(object obj)
		{
			return GetHashCode();
		}
	}

	private struct Batch
	{
		public bool isPillars;

		public short groupIndex;

		public int instanceIndex;

		public int instanceCount;
	}

	[Serializable]
	private struct PrefabInstance
	{
		public MeshRenderer renderer;

		public int lightmapIndex;

		public Vector4 lightmapScaleOffset;
	}

	[BurstCompile]
	private struct CullJob : IJob
	{
		[Unity.Collections.ReadOnly]
		public NativeArray<Instance> instances;

		public float3 cameraPos;

		public float3x4 planeNormal;

		public int mainLightCullingMask;

		public int cameraCullingMask;

		[Unity.Collections.ReadOnly]
		public NativeArray<byte> softwareOcclusionVisibility;

		public int softwareOcclusionOccludeeOffset;

		public bool softwareOcclusionEnabled;

		public NativeList<float4x4> instanceData;

		public NativeList<float> instanceLightData;

		public NativeList<float> instanceTextureIndexData;

		public NativeList<Batch> batches;

		public NativeList<float3> pillarsPos;

		public void Execute()
		{
			instanceData.Clear();
			instanceLightData.Clear();
			instanceTextureIndexData.Clear();
			pillarsPos.Clear();
			batches.Clear();
			float3x4 float3x5 = 0;
			float4 x = 0;
			for (int i = 0; i < 4; i++)
			{
				float3x5[i] = math.sign(planeNormal[i]);
				x[i] = math.dot(planeNormal[i], cameraPos);
			}
			NativeList<short> nativeList = new NativeList<short>(instances.Length, Allocator.Temp);
			NativeList<short> list = new NativeList<short>(Allocator.Temp);
			float4x4 value = default;
			for (int j = 0; j < instances.Length; j++)
			{
				Instance instance = instances[j];
				if (instance.isHide)
				{
					continue;
				}
				float4 y = 0;
				for (int k = 0; k < 4; k++)
				{
					float3 x2 = (float3)instance.bounds.center - instance.bounds.extents * float3x5[k];
					y[k] = math.dot(x2, planeNormal[k]);
				}
				if ((instance.lod != 0 && instance.lod != 2) || (cameraCullingMask & instance.layerMask) == 0 || !math.all(math.step(y, x)))
				{
					continue;
				}
				int num = softwareOcclusionOccludeeOffset + j;
				if (softwareOcclusionEnabled && num < softwareOcclusionVisibility.Length && softwareOcclusionVisibility[num] == 0)
				{
					continue;
				}
				value.c0 = instance.lightmapST;
				value.c1 = instance.transform.c0;
				value.c2 = instance.transform.c1;
				value.c3 = instance.transform.c2;
				instanceData.Add(in value);
				bool c = (mainLightCullingMask & instance.layerMask) != 0;
				instanceLightData.Add((float)(half)math.select(0f, 1f, c));
				nativeList.Add(in instance.groupIndex);
				instanceTextureIndexData.Add((float)(half)instance.texIndex);
				if (instance.isPillars)
				{
					pillarsPos.Add(in instance.worldPos);
					if (!list.Contains(instance.groupIndex))
					{
						list.Add(in instance.groupIndex);
					}
				}
			}
			if (nativeList.Length > 0)
			{
				Batch value2 = default;
				value2.groupIndex = nativeList[0];
				value2.instanceIndex = 0;
				value2.instanceCount = 0;
				value2.isPillars = false;
				for (int l = 0; l < nativeList.Length; l++)
				{
					if (value2.groupIndex == nativeList[l])
					{
						value2.instanceCount++;
						continue;
					}
					batches.Add(in value2);
					value2.groupIndex = nativeList[l];
					value2.instanceIndex = l;
					value2.instanceCount = 1;
					value2.isPillars = false;
					if (list.Contains(value2.groupIndex))
					{
						value2.isPillars = true;
					}
				}
				batches.Add(in value2);
			}
			nativeList.Dispose();
		}
	}

	public delegate void PillarsJob(NativeList<float3> pillarsPos, NativeList<float> outputAlphas);

	private static class ID
	{
		public static int _StaticInstanceDataBuffer = Shader.PropertyToID((string)("_StaticInstanceDataBuffer"));

		public static int _StaticInstanceLightDataBuffer = Shader.PropertyToID((string)("_StaticInstanceLightDataBuffer"));

		public static int _StaticInstanceTextureIndexDataBuffer = Shader.PropertyToID((string)("_StaticInstanceTextureIndexDataBuffer"));

		public static int _StaticInstancePillarsDataBuffer = Shader.PropertyToID((string)("_StaticInstancePillarsDataBuffer"));

		public static int _StaticInstanceData = Shader.PropertyToID((string)("_StaticInstanceData"));

		public static int _StaticInstanceLightData = Shader.PropertyToID((string)("_StaticInstanceLightData"));

		public static int _StaticInstanceTextureIndexData = Shader.PropertyToID((string)("_StaticInstanceTextureIndexData"));

		public static int _StaticInstancePillarsData = Shader.PropertyToID((string)("_StaticInstancePillarsData"));

		public static int _StaticInstanceIndexBase = Shader.PropertyToID((string)("_StaticInstanceIndexBase"));

		public static int _PillarsInstanceIndexBase = Shader.PropertyToID((string)("_PillarsInstanceIndexBase"));

		public static int unity_SHAr = Shader.PropertyToID((string)("unity_SHAr"));

		public static int unity_SHAg = Shader.PropertyToID((string)("unity_SHAg"));

		public static int unity_SHAb = Shader.PropertyToID((string)("unity_SHAb"));

		public static int unity_SHBr = Shader.PropertyToID((string)("unity_SHBr"));

		public static int unity_SHBg = Shader.PropertyToID((string)("unity_SHBg"));

		public static int unity_SHBb = Shader.PropertyToID((string)("unity_SHBb"));

		public static int unity_SHC = Shader.PropertyToID((string)("unity_SHC"));

		public static int _AdditionalLightsCount = Shader.PropertyToID((string)("_AdditionalLightsCount"));

		public static int _CharDisFactor = Shader.PropertyToID((string)("_CharDisFactor"));
	}

	private static StaticInstanceManager s_instance;

	private static List<StaticInstanceManager> s_activeScripts = new List<StaticInstanceManager>();

	private static Cubemap _defaultCube;

	[SerializeField]
	private List<Group> m_groups = new List<Group>();

	[SerializeField]
	private List<Instance> m_instances = new List<Instance>();

	[SerializeField]
	private List<PrefabInstance> m_prefabInstances = new List<PrefabInstance>();

	private NativeArray<Instance> m_instancesFullCopy;

	private NativeArray<byte> m_softwareOcclusionFallbackVisibility;

	private NativeList<float4x4> m_instanceData;

	private NativeList<float> m_instanceLightData;

	private NativeList<float> m_instanceTextureIndexData;

	private NativeList<float3> m_instancePillarsPos;

	private NativeList<float> m_instancePillarsAlpha;

	private NativeList<Batch> m_batches;

	private List<ComputeBuffer> m_instanceDataBuffer = new List<ComputeBuffer>();

	private List<ComputeBuffer> m_instanceDataBufferExtra = new List<ComputeBuffer>();

	private List<ComputeBuffer> m_instanceLightDataBuffer = new List<ComputeBuffer>();

	private List<ComputeBuffer> m_instanceLightDataBufferExtra = new List<ComputeBuffer>();

	private List<ComputeBuffer> m_instanceTextureIndexDataBuffer = new List<ComputeBuffer>();

	private List<ComputeBuffer> m_instanceTextureIndexDataBufferExtra = new List<ComputeBuffer>();

	private ComputeBuffer m_instancePillarsBuffer;

	private ComputeBuffer m_instancePillarsBufferExtra;

	private Dictionary<int, List<Mesh>> m_splitMeshes = new Dictionary<int, List<Mesh>>();

	private List<GameObject> m_createdObjs = new List<GameObject>();

	private int m_softwareOcclusionRevision;

	public PillarsJob pillarsJob;

	private int m_pillarsIndex;

	private bool _needRecheckPassIndex = true;

	private bool _isUnpacked;

	private bool _catchedException;

	public static StaticInstanceManager instance => s_instance;

	public unsafe static Cubemap DefaultCube
	{
		get
		{
			if ((UnityEngine.Object)(_defaultCube) == (UnityEngine.Object)(null))
			{
				AsyncOperationHandle<Cubemap> asyncOperationHandle = Addressables.LoadAssetAsync<Cubemap>(("DefaultTexture/DefaultCube.exr"));
				_defaultCube = ((AsyncOperationHandle<Cubemap>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
			}
			return _defaultCube;
		}
	}

	public unsafe int SoftwareOcclusionInstanceOccludeeCount
	{
		get
		{
			if (!((NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))->IsCreated)
			{
				return 0;
			}
			return ((NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))->Length;
		}
	}

	private unsafe void SplitSubmesh(Mesh mesh, int meshIndex)
	{
		for (int i = 0; i < ((Mesh)(mesh)).subMeshCount; i++)
		{
			Mesh mesh2 = new Mesh();
			SubMeshDescriptor subMeshDescriptor = ((Mesh)(mesh)).GetSubMesh((i));
			Vector3[] array = ((Mesh)(mesh)).vertices;
			Vector3[] array2 = new Vector3[((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->vertexCount];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = array[((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->firstVertex + j];
			}
			((Mesh)(mesh2)).vertices = (array2);
			int[] array3 = ((Mesh)(mesh)).triangles;
			int[] array4 = new int[((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->indexCount];
			for (int k = 0; k < array4.Length; k++)
			{
				array4[k] = array3[((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->indexStart + k] - ((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->firstVertex;
			}
			((Mesh)(mesh2)).triangles = (array4);
			if (((Mesh)(mesh)).tangents != null && ((Mesh)(mesh)).tangents.Length == ((Mesh)(mesh)).vertices.Length)
			{
				Vector4[] array5 = ((Mesh)(mesh)).tangents;
				Vector4[] array6 = new Vector4[((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->vertexCount];
				for (int l = 0; l < array6.Length; l++)
				{
					array6[l] = array5[((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->firstVertex + l];
				}
				((Mesh)(mesh2)).tangents = (array6);
			}
			if (((Mesh)(mesh)).uv != null && ((Mesh)(mesh)).uv.Length == ((Mesh)(mesh)).vertices.Length)
			{
				Vector2[] array7 = ((Mesh)(mesh)).uv;
				Vector2[] array8 = new Vector2[((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->vertexCount];
				for (int m = 0; m < array8.Length; m++)
				{
					array8[m] = array7[((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->firstVertex + m];
				}
				((Mesh)(mesh2)).uv = (array8);
			}
			if (((Mesh)(mesh)).uv2 != null && ((Mesh)(mesh)).uv2.Length == ((Mesh)(mesh)).vertices.Length)
			{
				Vector2[] array9 = ((Mesh)(mesh)).uv2;
				Vector2[] array10 = new Vector2[((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->vertexCount];
				for (int n = 0; n < array10.Length; n++)
				{
					array10[n] = array9[((SubMeshDescriptor*)((nint)(&subMeshDescriptor)))->firstVertex + n];
				}
				((Mesh)(mesh2)).uv2 = (array10);
			}
			((Mesh)(mesh2)).RecalculateNormals();
			((Mesh)(mesh2)).Optimize();
			((Mesh)(mesh2)).OptimizeIndexBuffers();
			((Mesh)(mesh2)).RecalculateBounds();
			((UnityEngine.Object)(mesh2)).name = (string)(((UnityEngine.Object)(mesh)).name + $" Submesh {i}");
			if (!m_splitMeshes.TryGetValue(meshIndex, out var value))
			{
				value = new List<Mesh>();
				m_splitMeshes.Add(meshIndex, value);
			}
			value.Add(mesh2);
		}
		((Mesh)(mesh)).UploadMeshData(((1)) != 0);
	}

	private unsafe void OnEnable()
	{
		if (m_instances.Count == 0)
		{
			return;
		}
		if (!s_activeScripts.Contains(this))
		{
			s_activeScripts.Add(this);
		}
		if (s_activeScripts.Count > 0)
		{
			s_instance = s_activeScripts[s_activeScripts.Count - 1];
			UniversalRenderer.StaticInstancingDrawAction = s_instance.Draw;
		}
		if (((NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))->IsCreated)
		{
			((NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))->Dispose();
		}
		if (((NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_softwareOcclusionFallbackVisibility)))->IsCreated)
		{
			((NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_softwareOcclusionFallbackVisibility)))->Dispose();
		}
		if (((NativeList<float4x4>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceData)))->IsCreated)
		{
			((NativeList<float4x4>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceData)))->Dispose();
		}
		if (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceLightData)))->IsCreated)
		{
			((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceLightData)))->Dispose();
		}
		if (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceTextureIndexData)))->IsCreated)
		{
			((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceTextureIndexData)))->Dispose();
		}
		if (((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancePillarsPos)))->IsCreated)
		{
			((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancePillarsPos)))->Dispose();
		}
		if (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancePillarsAlpha)))->IsCreated)
		{
			((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancePillarsAlpha)))->Dispose();
		}
		if (((NativeList<StaticInstanceManager.Batch>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_batches)))->IsCreated)
		{
			((NativeList<StaticInstanceManager.Batch>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_batches)))->Dispose();
		}
		m_instancesFullCopy = ((List<StaticInstanceManager.Instance>)(m_instances)).ToNativeArray(((AllocatorManager.AllocatorHandle)(Allocator)(4)));
		m_softwareOcclusionFallbackVisibility = new NativeArray<byte>(1, Allocator.Persistent);
		m_softwareOcclusionRevision++;
		SoftwareOcclusionManager.Invalidate();
		m_instanceData = new NativeList<float4x4>(m_instances.Count, (AllocatorManager.AllocatorHandle)(Allocator)(4));
		m_instanceLightData = new NativeList<float>(m_instances.Count, (AllocatorManager.AllocatorHandle)(Allocator)(4));
		m_instanceTextureIndexData = new NativeList<float>(m_instances.Count, (AllocatorManager.AllocatorHandle)(Allocator)(4));
		m_instancePillarsPos = new NativeList<float3>(128, (AllocatorManager.AllocatorHandle)(Allocator)(4));
		m_instancePillarsAlpha = new NativeList<float>(128, (AllocatorManager.AllocatorHandle)(Allocator)(4));
		m_batches = new NativeList<Batch>(m_groups.Count, (AllocatorManager.AllocatorHandle)(Allocator)(4));
		for (int i = 0; i < 128; i++)
		{
			ref NativeList<float> instancePillarsAlpha = ref m_instancePillarsAlpha;
			float num = 1f;
			((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref instancePillarsAlpha)))->Add(in *(float*)((UIntPtr)(&num)));
		}
		if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3)
		{
			int num2 = (m_instances.Count - 1) / 129;
			for (int j = 0; j < num2; j++)
			{
				m_instanceDataBuffer.Add(new ComputeBuffer(128, 64, ComputeBufferType.Constant));
				m_instanceDataBufferExtra.Add(new ComputeBuffer(128, 64, ComputeBufferType.Constant));
				m_instanceLightDataBuffer.Add(new ComputeBuffer(128, 4, ComputeBufferType.Constant));
				m_instanceLightDataBufferExtra.Add(new ComputeBuffer(128, 4, ComputeBufferType.Constant));
				m_instanceTextureIndexDataBuffer.Add(new ComputeBuffer(128, 4, ComputeBufferType.Constant));
				m_instanceTextureIndexDataBufferExtra.Add(new ComputeBuffer(128, 4, ComputeBufferType.Constant));
			}
			m_instancePillarsBuffer = new ComputeBuffer(128, 4, ComputeBufferType.Constant);
			m_instancePillarsBufferExtra = new ComputeBuffer(128, 4, ComputeBufferType.Constant);
		}
		else
		{
			m_instanceDataBuffer.Add(new ComputeBuffer(m_instances.Count * 4, 16, ComputeBufferType.Structured));
			m_instanceLightDataBuffer.Add(new ComputeBuffer(m_instances.Count, 4, ComputeBufferType.Structured));
			m_instanceTextureIndexDataBuffer.Add(new ComputeBuffer(m_instances.Count, 4, ComputeBufferType.Structured));
			m_instancePillarsBuffer = new ComputeBuffer(256, 4, ComputeBufferType.Structured);
		}
		((StaticInstanceManager)(this)).InitGroup();
		if (!SystemInfo.supportsInstancing)
		{
			((StaticInstanceManager)(this)).UnpackInstance(((1)) != 0);
		}
		_catchedException = false;
	}

	public unsafe void UnpackInstance(bool staticCombine)
	{
		if (m_groups.Count == 0)
		{
			return;
		}
		Dictionary<Mesh, int> dictionary = new Dictionary<Mesh, int>();
		for (int i = 0; i < m_groups.Count; i++)
		{
			Group obj = m_groups[i];
			if (!dictionary.TryGetValue(obj.mesh, out var value))
			{
				value = dictionary.Count;
				dictionary.Add(obj.mesh, value);
				((StaticInstanceManager)(this)).SplitSubmesh((Mesh)(obj.mesh), (value));
			}
		}
		GameObject gameObject = new GameObject("Root");
		((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(52);
		((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
		for (int j = 0; j < m_instances.Count; j++)
		{
			Instance instance = m_instances[j];
			GameObject gameObject2 = new GameObject("newObj");
			Group obj2 = m_groups[instance.groupIndex];
			((MeshFilter)(((GameObject)(gameObject2)).AddComponent<MeshFilter>())).sharedMesh = (Mesh)(m_splitMeshes[dictionary[obj2.mesh]][obj2.subMeshIndex]);
			Matrix4x4 matrix4x = default;
			((Matrix4x4*)((nint)(&matrix4x)))->SetRow((0), ((Vector4)(instance.transform.c0)));
			((Matrix4x4*)((nint)(&matrix4x)))->SetRow((1), ((Vector4)(instance.transform.c1)));
			((Matrix4x4*)((nint)(&matrix4x)))->SetRow((2), ((Vector4)(instance.transform.c2)));
			((Transform)(((GameObject)(gameObject2)).transform)).localPosition = ((Vector3)(((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((3))));
			Transform transform = ((GameObject)(gameObject2)).transform;
			Vector4 vector = ((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((0));
			float x = ((Vector4*)((nint)(&vector)))->magnitude;
			vector = ((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((1));
			float y = ((Vector4*)((nint)(&vector)))->magnitude;
			vector = ((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((2));
			((Transform)(transform)).localScale = (new Vector3(x, y, ((Vector4*)((nint)(&vector)))->magnitude));
			_ = Mathf.Sqrt((1f + matrix4x.m00 + matrix4x.m11 + matrix4x.m22)) / 2f;
			((Transform)(((GameObject)(gameObject2)).transform)).localRotation = (Quaternion.LookRotation(((Vector3)(((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((2)))), ((Vector3)(((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((1))))));
			MeshRenderer meshRenderer = ((GameObject)(gameObject2)).AddComponent<MeshRenderer>();
			((Renderer)(meshRenderer)).sharedMaterial = (Material)(obj2.material);
			((Renderer)(meshRenderer)).lightmapIndex = (obj2.lightmapIndex);
			((Renderer)(meshRenderer)).lightmapScaleOffset = ((Vector4)(instance.lightmapST));
			((Renderer)(meshRenderer)).lightProbeUsage = (LightProbeUsage)(0);
			((GameObject)(gameObject2)).layer = (instance.layerMask);
			((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform));
			m_createdObjs.Add(gameObject2);
		}
		if (staticCombine)
		{
			StaticBatchingUtility.Combine((GameObject)(gameObject));
		}
		_isUnpacked = true;
	}

	public unsafe void MoveAllInstancePos(Vector3 delta)
	{
		for (int i = 0; i < m_instances.Count; i++)
		{
			Instance value = m_instances[i];
			ref float3 worldPos = ref value.worldPos;
			worldPos = (worldPos) + (new float3(delta.x, delta.y, delta.z));
			ref Bounds bounds = ref value.bounds;
			((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref bounds)))->center = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref bounds)))->center) + (new Vector3(delta.x, delta.y, delta.z)));
			value.transform.c0.w += delta.x;
			value.transform.c1.w += delta.y;
			value.transform.c2.w += delta.z;
			ref float3 totalDelta = ref value.totalDelta;
			totalDelta = (totalDelta) + (new float3(delta.x, delta.y, delta.z));
			m_instances[i] = value;
		}
		if (((Behaviour)(this)).enabled)
		{
			((StaticInstanceManager)(this)).OnDisable();
			((StaticInstanceManager)(this)).OnEnable();
		}
	}

	public unsafe void ResetAllInstancePos()
	{
		for (int i = 0; i < m_instances.Count; i++)
		{
			Instance value = m_instances[i];
			ref float3 worldPos = ref value.worldPos;
			worldPos = (worldPos) - (new float3(value.totalDelta.x, value.totalDelta.y, value.totalDelta.z));
			ref Bounds bounds = ref value.bounds;
			((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref bounds)))->center = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref bounds)))->center) - (new Vector3(value.totalDelta.x, value.totalDelta.y, value.totalDelta.z)));
			value.transform.c0.w -= value.totalDelta.x;
			value.transform.c1.w -= value.totalDelta.y;
			value.transform.c2.w -= value.totalDelta.z;
			value.totalDelta = new float3(0f, 0f, 0f);
			m_instances[i] = value;
		}
		if (((Behaviour)(this)).enabled)
		{
			((StaticInstanceManager)(this)).OnDisable();
			((StaticInstanceManager)(this)).OnEnable();
		}
	}

	private unsafe void OnDisable()
	{
		if (m_instances.Count == 0)
		{
			return;
		}
		s_instance = null;
		UniversalRenderer.StaticInstancingDrawAction = null;
		s_activeScripts.Remove(this);
		if (s_activeScripts.Count > 0)
		{
			s_instance = s_activeScripts[s_activeScripts.Count - 1];
			UniversalRenderer.StaticInstancingDrawAction = s_instance.Draw;
		}
		if (((NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))->IsCreated)
		{
			((NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))->Dispose();
		}
		if (((NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_softwareOcclusionFallbackVisibility)))->IsCreated)
		{
			((NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_softwareOcclusionFallbackVisibility)))->Dispose();
		}
		if (((NativeList<float4x4>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceData)))->IsCreated)
		{
			((NativeList<float4x4>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceData)))->Dispose();
		}
		if (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceLightData)))->IsCreated)
		{
			((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceLightData)))->Dispose();
		}
		if (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceTextureIndexData)))->IsCreated)
		{
			((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceTextureIndexData)))->Dispose();
		}
		if (((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancePillarsPos)))->IsCreated)
		{
			((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancePillarsPos)))->Dispose();
		}
		if (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancePillarsAlpha)))->IsCreated)
		{
			((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancePillarsAlpha)))->Dispose();
		}
		if (((NativeList<StaticInstanceManager.Batch>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_batches)))->IsCreated)
		{
			((NativeList<StaticInstanceManager.Batch>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_batches)))->Dispose();
		}
		m_instanceDataBuffer.ForEach((ComputeBuffer o) =>
		{
			((ComputeBuffer)(o)).Dispose();
		});
		m_instanceDataBuffer.Clear();
		m_instanceLightDataBuffer.ForEach((ComputeBuffer o) =>
		{
			((ComputeBuffer)(o)).Dispose();
		});
		m_instanceLightDataBuffer.Clear();
		m_instanceTextureIndexDataBuffer.ForEach((ComputeBuffer o) =>
		{
			((ComputeBuffer)(o)).Dispose();
		});
		m_instanceTextureIndexDataBuffer.Clear();
		if (m_instancePillarsBuffer != null && ((ComputeBuffer)(m_instancePillarsBuffer)).IsValid())
		{
			((ComputeBuffer)(m_instancePillarsBuffer)).Dispose();
		}
		if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3)
		{
			m_instanceDataBufferExtra.ForEach((ComputeBuffer o) =>
			{
				((ComputeBuffer)(o)).Dispose();
			});
			m_instanceDataBufferExtra.Clear();
			m_instanceLightDataBufferExtra.ForEach((ComputeBuffer o) =>
			{
				((ComputeBuffer)(o)).Dispose();
			});
			m_instanceLightDataBufferExtra.Clear();
			m_instanceTextureIndexDataBufferExtra.ForEach((ComputeBuffer o) =>
			{
				((ComputeBuffer)(o)).Dispose();
			});
			m_instanceTextureIndexDataBufferExtra.Clear();
			if (m_instancePillarsBufferExtra != null && ((ComputeBuffer)(m_instancePillarsBufferExtra)).IsValid())
			{
				((ComputeBuffer)(m_instancePillarsBufferExtra)).Dispose();
			}
		}
		foreach (KeyValuePair<int, List<Mesh>> splitMesh in m_splitMeshes)
		{
			for (int num = 0; num < splitMesh.Value.Count; num++)
			{
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(splitMesh.Value[num]));
			}
		}
		for (int num2 = 0; num2 < m_createdObjs.Count; num2++)
		{
			UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(m_createdObjs[num2]));
		}
		_needRecheckPassIndex = true;
	}

	private void MakesurePassIndexValid()
	{
		if (!_needRecheckPassIndex)
		{
			return;
		}
		for (int i = 0; i < m_groups.Count; i++)
		{
			Group obj = m_groups[i];
			obj.depthNormalPassIndex = ((Material)(obj.material)).FindPass((string)("DepthNormals"));
			obj.depthOnlyPassIndex = ((Material)(obj.material)).FindPass((string)("DepthOnly"));
			if (obj.ignoreHeightFogPassIndex >= 0)
			{
				obj.ignoreHeightFogPassIndex = ((Material)(obj.material)).FindPass((string)("IgnoreExponentialHeightFog"));
			}
			if (obj.depthNormalPassIndex >= 0 || obj.depthOnlyPassIndex >= 0)
			{
				_needRecheckPassIndex = false;
			}
		}
	}

	public SoftwareOcclusionInstanceOccludeeSource GetSoftwareOcclusionOccludeeSource()
	{
		return new SoftwareOcclusionInstanceOccludeeSource
		{
			ManagerId = ((UnityEngine.Object)(this)).GetInstanceID(),
			Revision = m_softwareOcclusionRevision,
			OccludeeCount = ((StaticInstanceManager)(this)).SoftwareOcclusionInstanceOccludeeCount
		};
	}

	public unsafe void CopySoftwareOcclusionOccludeeBounds(NativeArray<SoftwareOcclusionOccludeeBounds> destination, int destinationOffset)
	{
		if (((NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))->IsCreated && destinationOffset >= 0 && destinationOffset + ((NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))->Length <= ((NativeArray<SoftwareOcclusionOccludeeBounds>*)((nint)(&destination)))->Length)
		{
			for (int i = 0; i < ((NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))->Length; i++)
			{
				(*(NativeArray<SoftwareOcclusionOccludeeBounds>*)((nint)(&destination)))[(destinationOffset + i)] = (new SoftwareOcclusionOccludeeBounds((*(NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))[(i)].bounds));
			}
		}
	}

	public unsafe void Cull(float3 cameraPos, float3x4 planeNormal, int mainLightCullingMask, int cameraCullingMask, Camera camera)
	{
		m_pillarsIndex = 0;
		NativeArray<byte> softwareOcclusionFallbackVisibility = default;
		int softwareOcclusionOccludeeOffset = default;
		bool flag = SoftwareOcclusionManager.TryGetInstanceVisibility((Camera)(camera), (StaticInstanceManager)(this), out *(NativeArray<byte>*)((UIntPtr)(&softwareOcclusionFallbackVisibility)), out *(int*)((UIntPtr)(&softwareOcclusionOccludeeOffset)));
		if (!flag)
		{
			softwareOcclusionFallbackVisibility = m_softwareOcclusionFallbackVisibility;
			softwareOcclusionOccludeeOffset = 0;
		}
		IJobExtensions.Run((new CullJob
		{
			instances = m_instancesFullCopy,
			cameraPos = cameraPos,
			planeNormal = planeNormal,
			mainLightCullingMask = mainLightCullingMask,
			cameraCullingMask = cameraCullingMask,
			softwareOcclusionVisibility = softwareOcclusionFallbackVisibility,
			softwareOcclusionOccludeeOffset = softwareOcclusionOccludeeOffset,
			softwareOcclusionEnabled = flag,
			instanceData = m_instanceData,
			instanceLightData = m_instanceLightData,
			instanceTextureIndexData = m_instanceTextureIndexData,
			batches = m_batches,
			pillarsPos = m_instancePillarsPos
		}));
		if (pillarsJob != null)
		{
			pillarsJob(m_instancePillarsPos, m_instancePillarsAlpha);
		}
	}

	public unsafe void SetInstanceHide(int index, bool hide)
	{
		Instance instance = (*(NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))[(index)];
		instance.isHide = hide;
		(*(NativeArray<StaticInstanceManager.Instance>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancesFullCopy)))[(index)] = (instance);
	}

	public void UpdateLightmap(ReadOnlySpan<VGameObjectLightmapData> lightmapData)
	{
		for (int i = 0; i < m_instances.Count; i++)
		{
			Instance value = m_instances[i];
			if (value.rendererIndex == -1)
			{
				continue;
			}
			int num = ((StaticInstanceManager)(this)).FindLigtmapDataIndex((value.rendererIndex), (lightmapData));
			if (num < 0 || num >= lightmapData.Length)
			{
				continue;
			}
			VGameObjectLightmapData vGameObjectLightmapData = lightmapData[num];
			if (vGameObjectLightmapData.LightmapIndex < 0)
			{
				continue;
			}
			if (vGameObjectLightmapData.LightmapIndex != value.lightmapIndex)
			{
				Group obj = m_groups[value.groupIndex];
				Group obj2 = new Group
				{
					material = obj.material,
					mesh = obj.mesh,
					subMeshIndex = obj.subMeshIndex,
					lightmapIndex = vGameObjectLightmapData.LightmapIndex,
					reflectionProbe = obj.reflectionProbe
				};
				int num2 = ((StaticInstanceManager)(this)).FindGroupIndex((StaticInstanceManager.Group)(obj2));
				if (num2 == -1)
				{
					((StaticInstanceManager.Group)(obj2)).InitMaterialPropertyBlock();
					m_groups.Add(obj2);
					value.groupIndex = (short)(m_groups.Count - 1);
				}
				else
				{
					value.groupIndex = (short)num2;
				}
			}
			value.lightmapIndex = (sbyte)vGameObjectLightmapData.LightmapIndex;
			value.lightmapST = (float4)(vGameObjectLightmapData.LightmapST);
			m_instances[i] = value;
		}
		if (((Behaviour)(this)).enabled)
		{
			((StaticInstanceManager)(this)).OnDisable();
			((StaticInstanceManager)(this)).OnEnable();
		}
	}

	public void InitGroup()
	{
		for (int i = 0; i < m_groups.Count; i++)
		{
			Group obj = m_groups[i];
			((StaticInstanceManager.Group)(obj)).InitMaterialPropertyBlock();
			obj.depthNormalPassIndex = ((Material)(obj.material)).FindPass((string)("DepthNormals"));
			obj.depthOnlyPassIndex = ((Material)(obj.material)).FindPass((string)("DepthOnly"));
			if (obj.ignoreHeightFogPassIndex >= 0)
			{
				obj.ignoreHeightFogPassIndex = ((Material)(obj.material)).FindPass((string)("IgnoreExponentialHeightFog"));
			}
			if (obj.depthNormalPassIndex >= 0 || obj.depthOnlyPassIndex >= 0)
			{
				_needRecheckPassIndex = false;
			}
		}
	}

	private int FindLigtmapDataIndex(int rendererIndex, ReadOnlySpan<VGameObjectLightmapData> lightmapData)
	{
		for (int i = 0; i < lightmapData.Length; i++)
		{
			if (lightmapData[i].RendererIndex == rendererIndex)
			{
				return i;
			}
		}
		return -1;
	}

	private int FindGroupIndex(Group group)
	{
		for (int i = 0; i < m_groups.Count; i++)
		{
			if (m_groups[i].Equals(group))
			{
				return i;
			}
		}
		return -1;
	}

	private void SetKeyword(CommandBuffer cmd, string keyword, bool state, ref bool cachedState)
	{
		if (cachedState != state)
		{
			cachedState = state;
			if (state)
			{
				((CommandBuffer)(cmd)).EnableShaderKeyword((string)(keyword));
			}
			else
			{
				((CommandBuffer)(cmd)).DisableShaderKeyword((string)(keyword));
			}
		}
	}

	public unsafe void Draw(CommandBuffer cmd, int renderQueue, int passType = 0)
	{
		try
		{
			if (_isUnpacked)
			{
				return;
			}
			List<ComputeBuffer> list = m_instanceDataBuffer;
			List<ComputeBuffer> list2 = m_instanceLightDataBuffer;
			List<ComputeBuffer> list3 = m_instanceTextureIndexDataBuffer;
			ComputeBuffer computeBuffer = m_instancePillarsBuffer;
			if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3 && Time.frameCount % 2 == 1)
			{
				list = m_instanceDataBufferExtra;
				list2 = m_instanceLightDataBufferExtra;
				list3 = m_instanceTextureIndexDataBufferExtra;
				computeBuffer = m_instancePillarsBufferExtra;
			}
			if (renderQueue == 2000)
			{
				((CommandBuffer)(cmd)).BeginSample((string)("UpdateBuffer"));
				if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3)
				{
					for (int i = 0; i < ((NativeList<float4x4>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceData)))->Length; i += 128)
					{
						int num = Mathf.Min((128), (((NativeList<float4x4>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceData)))->Length - i));
						((CommandBuffer)(cmd)).SetBufferData((ComputeBuffer)(list[i / 128]), (((NativeList<float4x4>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceData)))->AsArray()), (i), (0), (num));
						((CommandBuffer)(cmd)).SetBufferData((ComputeBuffer)(list2[i / 128]), (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceLightData)))->AsArray()), (i), (0), (num));
						((CommandBuffer)(cmd)).SetBufferData((ComputeBuffer)(list3[i / 128]), (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceTextureIndexData)))->AsArray()), (i), (0), (num));
					}
				}
				else
				{
					((CommandBuffer)(cmd)).SetBufferData((ComputeBuffer)(list[0]), (((NativeList<float4x4>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceData)))->AsArray()));
					((CommandBuffer)(cmd)).SetBufferData((ComputeBuffer)(list2[0]), (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceLightData)))->AsArray()));
					((CommandBuffer)(cmd)).SetBufferData((ComputeBuffer)(list3[0]), (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instanceTextureIndexData)))->AsArray()));
				}
				((CommandBuffer)(cmd)).SetBufferData((ComputeBuffer)(computeBuffer), (((NativeList<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_instancePillarsAlpha)))->AsArray()));
				((CommandBuffer)(cmd)).EndSample((string)("UpdateBuffer"));
			}
			((CommandBuffer)(cmd)).SetGlobalVector((string)("unity_LightData"), (new Vector4(1f, 1f, 0f, 0f)));
			((CommandBuffer)(cmd)).DisableShaderKeyword((string)("LIGHTMAP_ON"));
			((CommandBuffer)(cmd)).DisableShaderKeyword((string)("SHADOWS_SHADOWMASK"));
			bool flag = false;
			bool flag2 = false;
			m_pillarsIndex = 0;
			if (passType != 0)
			{
				((StaticInstanceManager)(this)).MakesurePassIndexValid();
			}
			NativeArray<Batch>.Enumerator enumerator;
			if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3)
			{
				((CommandBuffer)(cmd)).SetGlobalConstantBuffer((ComputeBuffer)(computeBuffer), (ID._StaticInstancePillarsDataBuffer), (0), (128));
				ComputeBuffer computeBuffer2 = null;
				enumerator = m_batches.GetEnumerator();
				try
				{
					while (((NativeArray<StaticInstanceManager.Batch>.Enumerator*)((nint)(&enumerator)))->MoveNext())
					{
						Batch batch = ((NativeArray<StaticInstanceManager.Batch>.Enumerator*)((nint)(&enumerator)))->Current;
						Group obj = m_groups[batch.groupIndex];
						if (passType == 3 && ((StaticInstanceManager)(this)).GetPassIndex((passType), (StaticInstanceManager.Group)(obj)) < 0)
						{
							continue;
						}
						int num2 = ((Material)(obj.material)).renderQueue;
						if (num2 < 2450)
						{
							num2 = 2000;
						}
						else if (num2 < 2800)
						{
							num2 = 2450;
						}
						else if (num2 > 2799)
						{
							num2 = 3000;
						}
						if (num2 != renderQueue)
						{
							continue;
						}
						((StaticInstanceManager)(this)).SetKeyword((CommandBuffer)(cmd), (string)("LIGHTMAP_ON"), ((obj.lightmap ? ((byte)1) : ((byte)0))) != 0, ref *(bool*)((UIntPtr)(&flag)));
						((StaticInstanceManager)(this)).SetKeyword((CommandBuffer)(cmd), (string)("SHADOWS_SHADOWMASK"), ((obj.shadowMask ? ((byte)1) : ((byte)0))) != 0, ref *(bool*)((UIntPtr)(&flag2)));
						int j = batch.instanceIndex;
						int num4;
						for (int num3 = j + batch.instanceCount; j < num3; j += num4)
						{
							ComputeBuffer computeBuffer3 = list[j / 128];
							ComputeBuffer computeBuffer4 = list2[j / 128];
							ComputeBuffer computeBuffer5 = list3[j / 128];
							if (computeBuffer2 != computeBuffer3)
							{
								computeBuffer2 = computeBuffer3;
								((CommandBuffer)(cmd)).SetGlobalConstantBuffer((ComputeBuffer)(computeBuffer3), (ID._StaticInstanceDataBuffer), (0), (8192));
								((CommandBuffer)(cmd)).SetGlobalConstantBuffer((ComputeBuffer)(computeBuffer4), (ID._StaticInstanceLightDataBuffer), (0), (6144));
								((CommandBuffer)(cmd)).SetGlobalConstantBuffer((ComputeBuffer)(computeBuffer5), (ID._StaticInstanceTextureIndexDataBuffer), (0), (6144));
							}
							num4 = Mathf.Min((128 - j % 128), (num3 - j));
							((CommandBuffer)(cmd)).SetGlobalInt((ID._StaticInstanceIndexBase), (j % 128));
							if (batch.isPillars)
							{
								((CommandBuffer)(cmd)).SetGlobalInt((ID._PillarsInstanceIndexBase), (m_pillarsIndex));
								m_pillarsIndex += num4;
							}
							int num5 = ((StaticInstanceManager)(this)).GetPassIndex((passType), (StaticInstanceManager.Group)(obj));
							if (num5 > -1)
							{
								((CommandBuffer)(cmd)).DrawMeshInstancedProcedural((Mesh)(obj.mesh), (obj.subMeshIndex), (Material)(obj.material), (num5), (num4), (MaterialPropertyBlock)(obj.block));
							}
						}
					}
					return;
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
			((CommandBuffer)(cmd)).SetGlobalBuffer((ID._StaticInstanceData), (ComputeBuffer)(list[0]));
			((CommandBuffer)(cmd)).SetGlobalBuffer((ID._StaticInstanceLightData), (ComputeBuffer)(list2[0]));
			((CommandBuffer)(cmd)).SetGlobalBuffer((ID._StaticInstanceTextureIndexData), (ComputeBuffer)(list3[0]));
			((CommandBuffer)(cmd)).SetGlobalBuffer((ID._StaticInstancePillarsData), (ComputeBuffer)(computeBuffer));
			enumerator = m_batches.GetEnumerator();
			try
			{
				while (((NativeArray<StaticInstanceManager.Batch>.Enumerator*)((nint)(&enumerator)))->MoveNext())
				{
					Batch batch2 = ((NativeArray<StaticInstanceManager.Batch>.Enumerator*)((nint)(&enumerator)))->Current;
					Group obj2 = m_groups[batch2.groupIndex];
					if (passType == 3 && ((StaticInstanceManager)(this)).GetPassIndex((passType), (StaticInstanceManager.Group)(obj2)) < 0)
					{
						continue;
					}
					int num6 = ((Material)(obj2.material)).renderQueue;
					if (num6 < 2450)
					{
						num6 = 2000;
					}
					else if (num6 < 2800)
					{
						num6 = 2450;
					}
					else if (num6 > 2799)
					{
						num6 = 3000;
					}
					if (num6 == renderQueue)
					{
						((StaticInstanceManager)(this)).SetKeyword((CommandBuffer)(cmd), (string)("LIGHTMAP_ON"), ((obj2.lightmap ? ((byte)1) : ((byte)0))) != 0, ref *(bool*)((UIntPtr)(&flag)));
						((StaticInstanceManager)(this)).SetKeyword((CommandBuffer)(cmd), (string)("SHADOWS_SHADOWMASK"), ((obj2.shadowMask ? ((byte)1) : ((byte)0))) != 0, ref *(bool*)((UIntPtr)(&flag2)));
						((CommandBuffer)(cmd)).SetGlobalInt((ID._StaticInstanceIndexBase), (batch2.instanceIndex));
						if (batch2.isPillars)
						{
							((CommandBuffer)(cmd)).SetGlobalInt((ID._PillarsInstanceIndexBase), (m_pillarsIndex));
							m_pillarsIndex += batch2.instanceCount;
						}
						int num7 = ((StaticInstanceManager)(this)).GetPassIndex((passType), (StaticInstanceManager.Group)(obj2));
						if (num7 > -1)
						{
							((CommandBuffer)(cmd)).DrawMeshInstancedProcedural((Mesh)(obj2.mesh), (obj2.subMeshIndex), (Material)(obj2.material), (num7), (batch2.instanceCount), (MaterialPropertyBlock)(obj2.block));
						}
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		catch (Exception ex)
		{
			if (!_catchedException)
			{
				UnityEngine.Debug.LogError(("static instance error : " + ex.Message + "\n" + ex.StackTrace));
				_catchedException = true;
			}
		}
	}

	private int GetPassIndex(int passType, Group group)
	{
		return ((EStaticInstancePssType)passType) switch
		{
			EStaticInstancePssType.None => 0, 
			EStaticInstancePssType.NormalDepth => group.depthNormalPassIndex, 
			EStaticInstancePssType.DepthOnly => group.depthOnlyPassIndex, 
			EStaticInstancePssType.IgnoreHeightFog => group.ignoreHeightFogPassIndex, 
			_ => 0, 
		};
	}

	private unsafe void OnDrawGizmosSelected()
	{
		m_instances.ForEach((Instance o) =>
		{
			Gizmos.DrawWireCube((((Bounds*)((nint)(&o.bounds)))->center), (((Bounds*)((nint)(&o.bounds)))->size));
		});
	}
}
