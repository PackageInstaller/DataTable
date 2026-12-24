public class PerObjectShadowPass : ScriptableRenderPass
{
	private class DistanceComparer : IComparer<PerObjectShadowMgr.RoleRenderers>
	{
		public int Compare(PerObjectShadowMgr.RoleRenderers a, PerObjectShadowMgr.RoleRenderers b)
		{
			float num = a?.sortSqrDistance ?? float.MaxValue;
			float value = b?.sortSqrDistance ?? float.MaxValue;
			return num.CompareTo(value);
		}
	}

	private Light mainLight;

	private Light lastLight;

	private RenderTexture targetRT;

	private PerObjectShadowFeature.PerObjectShadowSettings settings;

	private GameObject cameraObject;

	private Camera lightCamera;

	private const float ShadowCullDistance = 10f;

	private bool _isActive;

	private List<Renderer> curRoleRenderers = new List<Renderer>();

	private List<PerObjectShadowMgr.RoleRenderers> allRoleRenderers = new List<PerObjectShadowMgr.RoleRenderers>();

	private List<PerObjectShadowMgr.RoleRenderers> rolesRenderers = new List<PerObjectShadowMgr.RoleRenderers>();

	private bool first = true;

	private List<Renderer> removes = new List<Renderer>();

	private const string profilerTag = "PerObjectShadowPass";

	private ProfilingSampler _profilingSampler = new ProfilingSampler("PerObjectShadowPass");

	private const string mergeTag = "PerObjectShadowMerge";

	private ProfilingSampler _mergeSampler = new ProfilingSampler("PerObjectShadowMerge");

	private FilteringSettings _filteringSettings = new FilteringSettings(RenderQueueRange.opaque);

	private ShaderTagId _shaderTagId = new ShaderTagId("PerObjectShadowCasterPass");

	private Vector4 _shadowParam = Vector4.zero;

	private Matrix4x4[] perObjectShadowVPArray;

	private float[] perObjectShadowDitherFadeArray;

	private RenderTexture PerObjectShadowMergeRT;

	private Shader mergeShader;

	private static Material mergeMaterial = null;

	private bool fisrt = true;

	private Matrix4x4 InvViewProjectionMatrix;

	private float[] _roleIndexArray = new float[24];

	private int _largeBoxSide = 1;

	private bool _useLargeBox;

	private PerObjectShadowMgr.RoleRenderers _largeBoxRole;

	private Plane[] _frustumPlanes = new Plane[6];

	private Bounds _tempBounds;

	private bool[] _usedTileIndexes = new bool[24];

	private Vector3 _cachedCamPos;

	private List<PerObjectShadowMgr.RoleRenderers> _largeList = new List<PerObjectShadowMgr.RoleRenderers>(24);

	private List<PerObjectShadowMgr.RoleRenderers> _smallList = new List<PerObjectShadowMgr.RoleRenderers>(24);

	private readonly List<Bounds> _roleBounds = new List<Bounds>(24);

	private readonly List<PerObjectShadowMgr.RoleRenderers> _visibleRoles = new List<PerObjectShadowMgr.RoleRenderers>(24);

	private readonly List<Bounds> _visibleBounds = new List<Bounds>(24);

	private List<Bounds> _tempBoundsList = new List<Bounds>(24);

	private List<Vector3> _tempDirList = new List<Vector3>(24);

	private bool[] _mergeVisited = new bool[0];

	private Queue<int> _mergeQueue = new Queue<int>(24);

	private float[] _mergeDiagLens = new float[0];

	private Matrix4x4[] _cachedPerObjectShadowVPArray;

	private float[] _cachedPerObjectShadowDitherFadeArray;

	private Vector4 _cachedPerObjectShadowParam2 = Vector4.zero;

	private NativeArray<Vector3> s_boundOffsets;

	private NativeList<Bounds> _boundsList;

	private NativeReference<Vector3> _centerWS;

	private NativeReference<float> _halfDis;

	private NativeReference<float> _size;

	private NativeReference<Bounds> _bounds;

	private int frameCount;

	private bool _hasRoleSnapshot;

	private Matrix4x4 _previousProjectMatrix = Matrix4x4.identity;

	private Matrix4x4 _previousViewMatrix = Matrix4x4.identity;

	private static readonly int MergeShadowMapRoleIndex = Shader.PropertyToID((string)("_MergeShadowMapRoleIndex"));

	private const string PerObjectShadowPassName = "PerObjectShadowCasterPass";

	private const string PerObjectTransparentShadowPassName = "PerObjectTransparentShadowCasterPass";

	private MaterialPropertyBlock _mergeShadowMapRoleIndexBlock = new MaterialPropertyBlock();

	private List<Material> _matCache = new List<Material>();

	private readonly Dictionary<Shader, int> _shadowPassIndexCache = new Dictionary<Shader, int>();

	private DistanceComparer _distanceComparer = new DistanceComparer();

	private Dictionary<Renderer, bool> _rendererForceRenderingOffDic = new Dictionary<Renderer, bool>();

	private Dictionary<int, Bounds> _tileIndexToBounds = new Dictionary<int, Bounds>();

	private Dictionary<int, int> _tileIdToClusterId = new Dictionary<int, int>();

	private Vector3 lightForward;

	public PerObjectShadowPass(RenderPassEvent renderPassEvent)
	{
		((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)renderPassEvent);
		_cachedPerObjectShadowVPArray = new Matrix4x4[24];
		_cachedPerObjectShadowDitherFadeArray = new float[24];
		cameraObject = GameObject.Find((string)("PerObjectShadowCamera"));
		if (!(UnityEngine.Object)(cameraObject))
		{
			cameraObject = new GameObject();
			((UnityEngine.Object)(cameraObject)).name = (string)("PerObjectShadowCamera");
			((UnityEngine.Object)(cameraObject)).hideFlags = (HideFlags)(61);
			if (Application.isPlaying)
			{
				UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(cameraObject));
			}
		}
		lightCamera = ((GameObject)(cameraObject)).GetComponent<Camera>();
		if (!(UnityEngine.Object)(lightCamera))
		{
			lightCamera = ((GameObject)(cameraObject)).AddComponent<Camera>();
		}
		((Camera)(lightCamera)).orthographic = ((1)) != 0;
		((Camera)(lightCamera)).targetDisplay = (7);
		((Camera)(lightCamera)).nearClipPlane = (0.1f);
		if (((GameObject)(cameraObject)).activeInHierarchy)
		{
			((GameObject)(cameraObject)).SetActive(((0)) != 0);
		}
		((PerObjectShadowPass)(this)).CheckNativeColectionsValid();
		frameCount = 0;
	}

	~PerObjectShadowPass()
	{
		((PerObjectShadowPass)(this)).DisposeNativeCollections();
	}

	public unsafe void DisposeNativeCollections()
	{
		if (((NativeList<Bounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _boundsList)))->IsCreated)
		{
			((NativeList<Bounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _boundsList)))->Dispose();
		}
		if (((NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))->IsCreated)
		{
			((NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))->Dispose();
		}
		if (((NativeReference<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _centerWS)))->IsCreated)
		{
			((NativeReference<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _centerWS)))->Dispose();
		}
		if (((NativeReference<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _halfDis)))->IsCreated)
		{
			((NativeReference<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _halfDis)))->Dispose();
		}
		if (((NativeReference<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _size)))->IsCreated)
		{
			((NativeReference<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _size)))->Dispose();
		}
		if (((NativeReference<Bounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _bounds)))->IsCreated)
		{
			((NativeReference<Bounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _bounds)))->Dispose();
		}
		_shadowPassIndexCache.Clear();
	}

	private unsafe void CheckNativeColectionsValid()
	{
		if (!((NativeList<Bounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _boundsList)))->IsCreated)
		{
			_boundsList = new NativeList<Bounds>((AllocatorManager.AllocatorHandle)(Allocator)(4));
		}
		if (!((NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))->IsCreated)
		{
			s_boundOffsets = new NativeArray<Vector3>(8, Allocator.Persistent);
			(*(NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))[(0)] = (new Vector3(-1f, 1f, -1f));
			(*(NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))[(1)] = (new Vector3(1f, 1f, -1f));
			(*(NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))[(2)] = (new Vector3(1f, 1f, 1f));
			(*(NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))[(3)] = (new Vector3(-1f, 1f, 1f));
			(*(NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))[(4)] = (new Vector3(-1f, -1f, -1f));
			(*(NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))[(5)] = (new Vector3(1f, -1f, -1f));
			(*(NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))[(6)] = (new Vector3(1f, -1f, 1f));
			(*(NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))[(7)] = (new Vector3(-1f, -1f, 1f));
		}
		if (!((NativeReference<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _centerWS)))->IsCreated)
		{
			_centerWS = new NativeReference<Vector3>((AllocatorManager.AllocatorHandle)(Allocator)(4));
		}
		if (!((NativeReference<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _halfDis)))->IsCreated)
		{
			_halfDis = new NativeReference<float>((AllocatorManager.AllocatorHandle)(Allocator)(4));
		}
		if (!((NativeReference<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _size)))->IsCreated)
		{
			_size = new NativeReference<float>((AllocatorManager.AllocatorHandle)(Allocator)(4));
		}
		if (!((NativeReference<Bounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _bounds)))->IsCreated)
		{
			_bounds = new NativeReference<Bounds>((AllocatorManager.AllocatorHandle)(Allocator)(4));
		}
	}

	public void SetUp(PerObjectShadowFeature.PerObjectShadowSettings settings, RenderTexture targetRT, bool isActive)
	{
		this.settings = settings;
		_isActive = isActive;
		mergeShader = settings.mergeShader;
		if ((UnityEngine.Object)(mergeMaterial) == (UnityEngine.Object)(null) && (UnityEngine.Object)(mergeShader) != (UnityEngine.Object)(null))
		{
			mergeMaterial = new Material(mergeShader);
		}
		if ((UnityEngine.Object)(mainLight) == (UnityEngine.Object)(null) || (UnityEngine.Object)(lastLight) != (UnityEngine.Object)(((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).GetPerObjectShadowLight()))
		{
			PerObjectShadowLight perObjectShadowLight = ((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).GetPerObjectShadowLight();
			mainLight = (((object)perObjectShadowLight != null) ? ((UnityEngine.Component)(perObjectShadowLight)).GetComponent<Light>() : null);
			lastLight = mainLight;
		}
		this.targetRT = targetRT;
	}

	public unsafe override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
	{
		if (!_isActive)
		{
			((CommandBuffer)(cmd)).SetGlobalTexture((string)("_MergeShadowMap"), ((Texture)(Texture2D.whiteTexture)));
			((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).ChangeKeyword(((0)) != 0);
		}
		else
		{
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			PerObjectShadowMergeRT = RenderTexture.GetTemporary(((int)((float)((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->width * settings.mergeShadowRTScale)), ((int)((float)((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->height * settings.mergeShadowRTScale)), (0), (RenderTextureFormat)(16));
			((UnityEngine.Object)(PerObjectShadowMergeRT)).name = (string)("_MergeShadowMap");
		}
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		if (_isActive && (UnityEngine.Object)(cameraObject) && (UnityEngine.Object)(lightCamera))
		{
			((ScriptableRenderPass)(this)).ConfigureTarget((new RenderTargetIdentifier(targetRT)));
			((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(7), (Color.red));
		}
	}

	private void RestoreLargeBoxRoleIndex()
	{
		_largeBoxRole = null;
		_useLargeBox = false;
		_largeBoxSide = 1;
	}

	private int GetRenderTileIndex(PerObjectShadowMgr.RoleRenderers roleRenderers)
	{
		if (!_useLargeBox || roleRenderers != _largeBoxRole)
		{
			return roleRenderers.tileIndex;
		}
		return 0;
	}

	private unsafe void BuildVisibleRoleCache()
	{
		_visibleRoles.Clear();
		_visibleBounds.Clear();
		Vector3 vector = ((UnityEngine.Object)(mainLight) ? ((Transform)(((UnityEngine.Component)(mainLight)).transform)).forward : ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref settings.defaultMainDir)))->normalized);
		int num = Mathf.Min((rolesRenderers.Count), (_roleBounds.Count));
		for (int i = 0; i < num; i++)
		{
			PerObjectShadowMgr.RoleRenderers roleRenderers = rolesRenderers[i];
			if (roleRenderers != null && roleRenderers.tileIndex >= 0)
			{
				Bounds bounds = _roleBounds[i];
				Vector3 vector2 = (roleRenderers.useMaterialLightShadow ? ((PerObjectShadowPass)(this)).EulerToDir((roleRenderers.mainLightDir)) : vector);
				Bounds bounds2 = bounds;
				((Bounds*)((nint)(&bounds2)))->Encapsulate((new Bounds((((Bounds*)((nint)(&bounds)))->center) + ((vector2) * (10f)), ((Bounds*)((nint)(&bounds)))->size)));
				if (GeometryUtility.TestPlanesAABB((_frustumPlanes), (bounds2)))
				{
					_visibleRoles.Add(roleRenderers);
					_visibleBounds.Add(bounds);
				}
			}
		}
	}

	private void UpdateLargeBoxMode(PerObjectShadowFeature.PerObjectShadowSettings shadowSettings, PerObjectShadowFeature.AtlasLayout layout)
	{
		((PerObjectShadowPass)(this)).RestoreLargeBoxRoleIndex();
		if (_visibleRoles.Count == 0)
		{
			return;
		}
		PerObjectShadowMgr.RoleRenderers largeBoxRole = null;
		int num = 0;
		for (int i = 0; i < _visibleRoles.Count; i++)
		{
			PerObjectShadowMgr.RoleRenderers roleRenderers = _visibleRoles[i];
			if (roleRenderers.tileIndex < shadowSettings.largeTileCount)
			{
				largeBoxRole = roleRenderers;
				num++;
				if (num > 1)
				{
					break;
				}
			}
		}
		if (num == 1 && layout.largeXNum >= 2 && layout.largeYNum >= 2)
		{
			_largeBoxSide = Mathf.Min((layout.largeXNum), (layout.largeYNum));
			if (_largeBoxSide > 1)
			{
				_largeBoxRole = largeBoxRole;
				_useLargeBox = true;
			}
		}
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (!_isActive || !(UnityEngine.Object)(cameraObject) || !(UnityEngine.Object)(lightCamera) || (renderingData.cameraData.cameraType != CameraType.Game && renderingData.cameraData.cameraType != CameraType.SceneView))
		{
			return;
		}
		_ = renderingData.cameraData;
		((PerObjectShadowPass)(this)).CheckNativeColectionsValid();
		GeometryUtility.CalculateFrustumPlanes((Camera)(renderingData.cameraData.camera), (_frustumPlanes));
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		frameCount++;
		if (((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).PurgeDestroyedRoles() || ((PerObjectShadowPass)(this)).SnapshotHasDestroyedRole())
		{
			_hasRoleSnapshot = false;
		}
		if (!_hasRoleSnapshot || settings.frameRate <= 0 || frameCount >= settings.frameRate)
		{
			((PerObjectShadowPass)(this)).RefreshRoleRenderers(ref renderingData);
			_hasRoleSnapshot = true;
			frameCount = 0;
		}
		((PerObjectShadowPass)(this)).BuildVisibleRoleCache();
		PerObjectShadowFeature.AtlasLayout atlasLayout = PerObjectShadowFeature.CalcAtlasLayout((PerObjectShadowFeature.PerObjectShadowSettings)(settings));
		((PerObjectShadowPass)(this)).UpdateLargeBoxMode((PerObjectShadowFeature.PerObjectShadowSettings)(settings), (atlasLayout));
		((PerObjectShadowPass)(this)).ApplyMergeShadowMapRoleIndexToPropertyBlocks();
		((CommandBuffer)(commandBuffer)).SetGlobalVector((string)("_PerObjectShadowParam3"), (new Vector4(atlasLayout.smallXNum, atlasLayout.smallYNum, settings.largeTileCount, _useLargeBox ? 1 : 0)));
		((CommandBuffer)(commandBuffer)).SetGlobalVector((string)("_PerObjectShadowAtlasParams"), (new Vector4(atlasLayout.largeSize, atlasLayout.smallSize, (atlasLayout.totalH > 0) ? ((float)atlasLayout.smallOriginY / (float)atlasLayout.totalH) : 0f, atlasLayout.totalH)));
		if (rolesRenderers.Count > 0)
		{
			((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).ChangeKeyword(((1)) != 0);
			int num = settings.largeTileCount + settings.smallTileCount;
			if (_cachedPerObjectShadowVPArray.Length < num)
			{
				_cachedPerObjectShadowVPArray = new Matrix4x4[num];
				_cachedPerObjectShadowDitherFadeArray = new float[num];
			}
			else
			{
				Array.Clear(_cachedPerObjectShadowVPArray, 0, _cachedPerObjectShadowVPArray.Length);
				Array.Clear(_cachedPerObjectShadowDitherFadeArray, 0, _cachedPerObjectShadowDitherFadeArray.Length);
			}
			perObjectShadowVPArray = _cachedPerObjectShadowVPArray;
			perObjectShadowDitherFadeArray = _cachedPerObjectShadowDitherFadeArray;
			int num2 = -1;
			int num3 = 0;
			for (int i = 0; i < _visibleRoles.Count; i++)
			{
				PerObjectShadowMgr.RoleRenderers roleRenderers = _visibleRoles[i];
				Bounds bounds = _visibleBounds[i];
				curRoleRenderers.Clear();
				curRoleRenderers.AddRange(roleRenderers.renderers);
				int num4 = ((PerObjectShadowPass)(this)).GetRenderTileIndex((PerObjectShadowMgr.RoleRenderers)(roleRenderers));
				((PerObjectShadowPass)(this)).SetCamera(ref renderingData, (PerObjectShadowMgr.RoleRenderers)(roleRenderers), (bounds));
				if (num4 > num2)
				{
					num2 = num4;
				}
				num3++;
				using (new ProfilingScope(commandBuffer, _profilingSampler))
				{
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
					((CommandBuffer)(commandBuffer)).Clear();
					int num5 = ((PerObjectShadowPass)(this)).SetTileViewport((num4), in *(PerObjectShadowFeature.AtlasLayout*)((UIntPtr)(&atlasLayout)), (CommandBuffer)(commandBuffer));
					((PerObjectShadowPass)(this)).CalculatePerObjectShadowParam((num5), ref _shadowParam);
					((PerObjectShadowPass)(this)).RenderSingleShadow((num4), (CommandBuffer)(commandBuffer), (context), ref renderingData, (PerObjectShadowMgr.RoleRenderers)(roleRenderers));
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
				}
				((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
				((CommandBuffer)(commandBuffer)).Clear();
			}
			int num6 = ((num2 >= 0) ? (num2 + 1) : 0);
			_cachedPerObjectShadowParam2.x = atlasLayout.largeXNum;
			_cachedPerObjectShadowParam2.y = atlasLayout.largeYNum;
			_cachedPerObjectShadowParam2.z = num6;
			_cachedPerObjectShadowParam2.w = ((!_useLargeBox) ? 1 : _largeBoxSide);
			((CommandBuffer)(commandBuffer)).SetGlobalVector((string)("_PerObjectShadowParam2"), (_cachedPerObjectShadowParam2));
			((CommandBuffer)(commandBuffer)).SetGlobalFloat((string)("_RoleCount"), (num6));
			((CommandBuffer)(commandBuffer)).SetGlobalMatrixArray((string)("_PerObjectShadowVPArray"), (perObjectShadowVPArray));
			((CommandBuffer)(commandBuffer)).SetGlobalFloatArray((string)("_PerObjectShadowDitherFadeArray"), (perObjectShadowDitherFadeArray));
			using (new ProfilingScope(commandBuffer, _mergeSampler))
			{
				((CommandBuffer)(commandBuffer)).Blit((Texture)(null), ((Texture)(PerObjectShadowMergeRT)), (Material)(mergeMaterial));
				((CommandBuffer)(commandBuffer)).SetGlobalTexture((string)("_MergeShadowMap"), ((Texture)(PerObjectShadowMergeRT)));
			}
			((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
			((CommandBuffer)(commandBuffer)).Clear();
			CommandBufferPool.Release((CommandBuffer)(commandBuffer));
		}
		else
		{
			((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).ChangeKeyword(((0)) != 0);
			((CommandBuffer)(commandBuffer)).SetGlobalTexture((string)("_MergeShadowMap"), ((Texture)(Texture2D.whiteTexture)));
			((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
			((CommandBuffer)(commandBuffer)).Clear();
			CommandBufferPool.Release((CommandBuffer)(commandBuffer));
		}
	}

	private void ApplyMergeShadowMapRoleIndexToPropertyBlocks()
	{
		foreach (PerObjectShadowMgr.RoleRenderers rolesRenderer in rolesRenderers)
		{
			foreach (Renderer renderer in rolesRenderer.renderers)
			{
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(_mergeShadowMapRoleIndexBlock));
					((MaterialPropertyBlock)(_mergeShadowMapRoleIndexBlock)).SetFloat((MergeShadowMapRoleIndex), (((PerObjectShadowPass)(this)).GetRenderTileIndex((PerObjectShadowMgr.RoleRenderers)(rolesRenderer))));
					((Renderer)(renderer)).SetPropertyBlock((MaterialPropertyBlock)(_mergeShadowMapRoleIndexBlock));
				}
			}
		}
	}

	private unsafe void RefreshRoleRenderers(ref RenderingData renderingData)
	{
		rolesRenderers.Clear();
		allRoleRenderers.Clear();
		_useLargeBox = false;
		_largeBoxSide = 1;
		allRoleRenderers.AddRange(PerObjectShadowMgr.Instance.rolesRenderers);
		for (int num = allRoleRenderers.Count - 1; num >= 0; num--)
		{
			if (allRoleRenderers[num] == null || (UnityEngine.Object)(allRoleRenderers[num].role) == (UnityEngine.Object)(null))
			{
				allRoleRenderers.RemoveAt(num);
			}
		}
		_cachedCamPos = ((Transform)(((UnityEngine.Component)(renderingData.cameraData.camera)).transform)).position;
		for (int i = 0; i < allRoleRenderers.Count; i++)
		{
			PerObjectShadowMgr.RoleRenderers roleRenderers = allRoleRenderers[i];
			Vector3 vector = (((Transform)(((UnityEngine.Component)(roleRenderers.role)).transform)).position) - (_cachedCamPos);
			roleRenderers.sortSqrDistance = ((Vector3*)((nint)(&vector)))->sqrMagnitude;
		}
		allRoleRenderers.Sort(_distanceComparer);
		_largeList.Clear();
		_smallList.Clear();
		List<PerObjectShadowMgr.RoleRenderers> largeList = _largeList;
		List<PerObjectShadowMgr.RoleRenderers> smallList = _smallList;
		foreach (PerObjectShadowMgr.RoleRenderers allRoleRenderer in allRoleRenderers)
		{
			if (allRoleRenderer != null && !(UnityEngine.Object)(allRoleRenderer.role) == (UnityEngine.Object)(null))
			{
				if (allRoleRenderer.role.littleSceneItem)
				{
					smallList.Add(allRoleRenderer);
				}
				else if (largeList.Count < settings.largeTileCount)
				{
					largeList.Add(allRoleRenderer);
				}
				else
				{
					smallList.Add(allRoleRenderer);
				}
			}
		}
		smallList.Sort(_distanceComparer);
		float num2 = settings.minDistance * settings.minDistance;
		((PerObjectShadowPass)(this)).TrimRoleList((List<PerObjectShadowMgr.RoleRenderers>)(largeList), (settings.largeTileCount), (num2));
		((PerObjectShadowPass)(this)).TrimRoleList((List<PerObjectShadowMgr.RoleRenderers>)(smallList), (settings.smallTileCount), (num2));
		for (int j = 0; j < largeList.Count; j++)
		{
			largeList[j].tileIndex = j;
		}
		for (int k = 0; k < smallList.Count; k++)
		{
			smallList[k].tileIndex = settings.largeTileCount + k;
		}
		rolesRenderers.AddRange(largeList);
		rolesRenderers.AddRange(smallList);
		_roleBounds.Clear();
		for (int l = 0; l < rolesRenderers.Count; l++)
		{
			PerObjectShadowMgr.RoleRenderers roleRenderers2 = rolesRenderers[l];
			_roleBounds.Add((roleRenderers2 != null) ? ((List<Renderer>)(roleRenderers2.renderers)).BOUNDS() : default(Bounds));
		}
		if (settings.enableShadowMerge && PerObjectShadowFeature.EnableOptimization)
		{
			lightForward = settings.defaultMainDir;
			if ((UnityEngine.Object)(mainLight))
			{
				lightForward = ((Transform)(((UnityEngine.Component)(mainLight)).transform)).forward;
			}
			_tempBoundsList.Clear();
			_tempDirList.Clear();
			for (int m = 0; m < largeList.Count; m++)
			{
				_tempBoundsList.Add(_roleBounds[m]);
				_tempDirList.Add(largeList[m].useMaterialLightShadow ? ((PerObjectShadowPass)(this)).EulerToDir((largeList[m].mainLightDir)) : lightForward);
			}
			_tileIndexToBounds.Clear();
			((PerObjectShadowPass)(this)).MergeBounds((List<Bounds>)(_tempBoundsList), (List<Vector3>)(_tempDirList), (List<PerObjectShadowMgr.RoleRenderers>)(largeList), (0));
			_tempBoundsList.Clear();
			_tempDirList.Clear();
			for (int n = 0; n < smallList.Count; n++)
			{
				_tempBoundsList.Add(_roleBounds[largeList.Count + n]);
				_tempDirList.Add(smallList[n].useMaterialLightShadow ? ((PerObjectShadowPass)(this)).EulerToDir((smallList[n].mainLightDir)) : lightForward);
			}
			((PerObjectShadowPass)(this)).MergeBounds((List<Bounds>)(_tempBoundsList), (List<Vector3>)(_tempDirList), (List<PerObjectShadowMgr.RoleRenderers>)(smallList), (settings.largeTileCount));
		}
		else
		{
			_tileIndexToBounds.Clear();
			for (int num3 = 0; num3 < rolesRenderers.Count; num3++)
			{
				_tileIndexToBounds[rolesRenderers[num3].tileIndex] = _roleBounds[num3];
			}
		}
		if (settings.boundsSpace == PerObjectShadowFeature.PerObjectShadowSettings.BoundsSpace.LightSpace)
		{
			for (int num4 = 0; num4 < rolesRenderers.Count; num4++)
			{
				if (_tileIndexToBounds.TryGetValue(rolesRenderers[num4].tileIndex, out var value))
				{
					_roleBounds[num4] = value;
				}
			}
		}
		PerObjectShadowFeature.AtlasLayout atlasLayout = PerObjectShadowFeature.CalcAtlasLayout((PerObjectShadowFeature.PerObjectShadowSettings)(settings));
		_largeBoxSide = Mathf.Min((atlasLayout.largeXNum), (atlasLayout.largeYNum));
		_useLargeBox = false;
		Array.Clear(_roleIndexArray, 0, _roleIndexArray.Length);
		int num5 = 0;
		for (int num6 = 0; num6 < rolesRenderers.Count; num6++)
		{
			if (num5 >= _roleIndexArray.Length)
			{
				break;
			}
			if (rolesRenderers[num6].tileIndex >= 0)
			{
				_roleIndexArray[num5] = rolesRenderers[num6].tileIndex;
				num5++;
			}
		}
		Shader.SetGlobalFloatArray((string)("_PerObjectShadowRoleIndexes"), (_roleIndexArray));
		((PerObjectShadowPass)(this)).ApplyMergeShadowMapRoleIndexToPropertyBlocks();
	}

	public int SetTileViewport(int index, in PerObjectShadowFeature.AtlasLayout layout, CommandBuffer cmd)
	{
		if (index < settings.largeTileCount)
		{
			if (_useLargeBox && index == 0)
			{
				int num = _largeBoxSide * layout.largeSize;
				((CommandBuffer)(cmd)).SetViewport((new Rect(0f, 0f, num, num)));
				return num;
			}
			int num2 = index % layout.largeXNum;
			int num3 = index / layout.largeXNum;
			((CommandBuffer)(cmd)).SetViewport((new Rect(num2 * layout.largeSize, num3 * layout.largeSize, layout.largeSize, layout.largeSize)));
			return layout.largeSize;
		}
		int num4 = index - settings.largeTileCount;
		int num5 = num4 % layout.smallXNum;
		int num6 = num4 / layout.smallXNum;
		((CommandBuffer)(cmd)).SetViewport((new Rect(num5 * layout.smallSize, layout.smallOriginY + num6 * layout.smallSize, layout.smallSize, layout.smallSize)));
		return layout.smallSize;
	}

	private bool SnapshotHasDestroyedRole()
	{
		for (int i = 0; i < rolesRenderers.Count; i++)
		{
			PerObjectShadowMgr.RoleRenderers roleRenderers = rolesRenderers[i];
			if (roleRenderers == null || (UnityEngine.Object)(roleRenderers.role) == (UnityEngine.Object)(null))
			{
				return true;
			}
		}
		return false;
	}

	private unsafe void TrimRoleList(List<PerObjectShadowMgr.RoleRenderers> list, int maxCount, float minDistanceSqr)
	{
		for (int num = list.Count - 1; num >= 0; num--)
		{
			PerObjectShadowMgr.RoleRenderers roleRenderers = list[num];
			if (roleRenderers != null && !(UnityEngine.Object)(roleRenderers.role) == (UnityEngine.Object)(null))
			{
				Vector3 vector = (((Transform)(((UnityEngine.Component)(roleRenderers.role)).transform)).position) - (_cachedCamPos);
				if (!(((Vector3*)((nint)(&vector)))->sqrMagnitude > minDistanceSqr))
				{
					continue;
				}
			}
			list.RemoveAt(num);
		}
		for (int i = maxCount; i < list.Count; i++)
		{
			list[i].tileIndex = -1;
		}
		if (list.Count > maxCount)
		{
			list.RemoveRange(maxCount, list.Count - maxCount);
		}
	}

	private unsafe Dictionary<Renderer, bool> InitShowRenderersAndOutRemoves(PerObjectShadow curRole, ref RenderingData renderingData)
	{
		curRoleRenderers.RemoveAll((Renderer s) => (UnityEngine.Object)(s) == (UnityEngine.Object)(null) || !((GameObject)(((UnityEngine.Component)(s)).gameObject)).activeInHierarchy);
		removes.Clear();
		_rendererForceRenderingOffDic.Clear();
		GeometryUtility.CalculateFrustumPlanes((Camera)(renderingData.cameraData.camera), (_frustumPlanes));
		foreach (Renderer curRoleRenderer in curRoleRenderers)
		{
			if ((UnityEngine.Object)(curRoleRenderer))
			{
				Vector3 vector = ((Transform)(((UnityEngine.Component)(curRoleRenderer)).transform)).lossyScale;
				bool flag = ((1 << ((GameObject)(((UnityEngine.Component)(curRoleRenderer)).gameObject)).layer) & ((LayerMask*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref settings.layerMask)))->value) != 0;
				if (((Renderer)(curRoleRenderer)).forceRenderingOff || !flag || (vector) == (Vector3.zero) || !GeometryUtility.TestPlanesAABB((_frustumPlanes), (((Renderer)(curRoleRenderer)).bounds)))
				{
					removes.Add(curRoleRenderer);
				}
			}
		}
		foreach (PerObjectShadowMgr.RoleRenderers allRoleRenderer in allRoleRenderers)
		{
			if ((UnityEngine.Object)(allRoleRenderer.role) != (UnityEngine.Object)(curRole))
			{
				removes.AddRange(allRoleRenderer.renderers);
			}
		}
		foreach (Renderer remove in removes)
		{
			if ((UnityEngine.Object)(remove))
			{
				if (!_rendererForceRenderingOffDic.ContainsKey(remove))
				{
					_rendererForceRenderingOffDic.Add(remove, ((Renderer)(remove)).forceRenderingOff);
				}
				((Renderer)(remove)).forceRenderingOff = ((1)) != 0;
				curRoleRenderers.Remove(remove);
			}
		}
		return _rendererForceRenderingOffDic;
	}

	private unsafe void MergeBounds(List<Bounds> boundsList, List<Vector3> lightDirList, List<PerObjectShadowMgr.RoleRenderers> targetList, int tileIdOffset)
	{
		<>c__DisplayClass87_0 obj = default;
		obj.<>4__this = this;
		if (boundsList == null || boundsList.Count == 0)
		{
			return;
		}
		int count = boundsList.Count;
		if (count == 0)
		{
			return;
		}
		if (_mergeDiagLens.Length < count)
		{
			_mergeDiagLens = new float[count * 2];
		}
		float[] mergeDiagLens = _mergeDiagLens;
		Vector3 vector;
		for (int i = 0; i < count; i++)
		{
			Bounds bounds = boundsList[i];
			int num = i;
			vector = ((Bounds*)((nint)(&bounds)))->size;
			mergeDiagLens[num] = ((Vector3*)((nint)(&vector)))->magnitude;
		}
		Array.Sort(mergeDiagLens);
		float num2 = mergeDiagLens[count / 2];
		if (num2 <= 1E-05f)
		{
			num2 = 1f;
		}
		obj.mergeRadius = num2 * 1.5f;
		float num3 = num2 * 4f;
		if (_mergeVisited.Length < count)
		{
			_mergeVisited = new bool[count * 2];
		}
		bool[] mergeVisited = _mergeVisited;
		Array.Clear(mergeVisited, 0, count);
		Queue<int> mergeQueue = _mergeQueue;
		mergeQueue.Clear();
		int num4 = tileIdOffset;
		for (int j = 0; j < count; j++)
		{
			if (mergeVisited[j])
			{
				continue;
			}
			mergeVisited[j] = true;
			mergeQueue.Clear();
			mergeQueue.Enqueue(j);
			Bounds bounds2 = boundsList[j];
			while (mergeQueue.Count > 0)
			{
				int num5 = mergeQueue.Dequeue();
				Bounds bounds3 = boundsList[num5];
				Vector3 vector2 = ((lightDirList != null && lightDirList.Count > num5) ? lightDirList[num5] : Vector3.zero);
				for (int k = 0; k < count; k++)
				{
					if (mergeVisited[k])
					{
						continue;
					}
					Bounds bounds4 = boundsList[k];
					Vector3 vector3 = ((lightDirList != null && lightDirList.Count > k) ? lightDirList[k] : Vector3.zero);
					if (!IsNear(in *(Bounds*)((UIntPtr)(&bounds3)), in *(Bounds*)((UIntPtr)(&bounds4)), (vector2), (vector3), ref *(PerObjectShadowPass.<>c__DisplayClass87_0*)((UIntPtr)(&obj))))
					{
						continue;
					}
					Bounds bounds5 = bounds2;
					((Bounds*)((nint)(&bounds5)))->Encapsulate((bounds4));
					vector = ((Bounds*)((nint)(&bounds5)))->size;
					if (!(((Vector3*)((nint)(&vector)))->magnitude > num3))
					{
						mergeVisited[k] = true;
						mergeQueue.Enqueue(k);
						bounds2 = bounds5;
						if (targetList != null && k < targetList.Count)
						{
							targetList[k].tileIndex = num4;
						}
					}
				}
			}
			_tileIndexToBounds[num4] = bounds2;
			if (targetList != null && j < targetList.Count)
			{
				targetList[j].tileIndex = num4;
			}
			num4++;
		}
	}

	private void ResetRemoveRenderer(Dictionary<Renderer, bool> rendererForceRenderingOffDic)
	{
		foreach (Renderer remove in removes)
		{
			if ((UnityEngine.Object)(remove))
			{
				if (rendererForceRenderingOffDic != null && rendererForceRenderingOffDic.ContainsKey(remove))
				{
					((Renderer)(remove)).forceRenderingOff = ((rendererForceRenderingOffDic[remove] ? ((byte)1) : ((byte)0))) != 0;
				}
				else
				{
					((Renderer)(remove)).forceRenderingOff = ((0)) != 0;
				}
			}
		}
	}

	private unsafe float GetBoundSize(Bounds bounds)
	{
		Vector3 vector = ((Bounds*)((nint)(&bounds)))->extents;
		return ((Vector3*)((nint)(&vector)))->magnitude;
	}

	public Vector3 EulerToDir(Vector3 rotation)
	{
		return (Quaternion.Euler((rotation))) * (Vector3.forward);
	}

	private unsafe Bounds SetCamera(ref RenderingData renderingData, PerObjectShadowMgr.RoleRenderers roleRenderers, Bounds cachedBounds)
	{
		Transform transform = ((GameObject)(cameraObject)).transform;
		lightForward = settings.defaultMainDir;
		if ((UnityEngine.Object)(mainLight))
		{
			lightForward = ((Transform)(((UnityEngine.Component)(mainLight)).transform)).forward;
		}
		Quaternion quaternion = Quaternion.LookRotation((lightForward));
		((Transform)(transform)).forward = (lightForward);
		if (roleRenderers.useMaterialLightShadow)
		{
			((Transform)(transform)).forward = (((PerObjectShadowPass)(this)).EulerToDir((roleRenderers.mainLightDir)));
			quaternion = Quaternion.LookRotation((((PerObjectShadowPass)(this)).EulerToDir((roleRenderers.mainLightDir))));
		}
		Bounds bounds;
		if (settings.boundsSpace == PerObjectShadowFeature.PerObjectShadowSettings.BoundsSpace.LightSpace)
		{
			Vector3 vector = default;
			float num = default;
			float num2 = default;
			bounds = ((PerObjectShadowPass)(this)).ClosestBounds((cachedBounds), (quaternion), out *(Vector3*)((UIntPtr)(&vector)), out *(float*)((UIntPtr)(&num)), out *(float*)((UIntPtr)(&num2)));
			((Transform)(transform)).position = (((settings.boundsOffset) + (vector)) - ((((Transform)(transform)).forward) * (num + ((Camera)(lightCamera)).nearClipPlane + 5f)));
			((Camera)(lightCamera)).aspect = (1f);
			((Camera)(lightCamera)).orthographicSize = (num2);
			((Camera)(lightCamera)).farClipPlane = (2f * num + ((Camera)(lightCamera)).nearClipPlane + 100f);
		}
		else
		{
			bounds = cachedBounds;
			float num3 = ((PerObjectShadowPass)(this)).GetBoundSize((bounds));
			((Transform)(transform)).position = (((settings.boundsOffset) + (((Bounds*)((nint)(&bounds)))->center)) - ((((Transform)(transform)).forward) * (num3 + ((Camera)(lightCamera)).nearClipPlane + 0.5f)));
			((Camera)(lightCamera)).aspect = (1f);
			((Camera)(lightCamera)).orthographicSize = (num3 + settings.boundsSize);
			((Camera)(lightCamera)).farClipPlane = (num3 * 2f + ((Camera)(lightCamera)).nearClipPlane + 100f);
		}
		return bounds;
	}

	private unsafe Bounds ClosestBounds(Bounds bound, Quaternion lightRotation, out Vector3 centerWS, out float halfDis, out float size)
	{
		Matrix4x4 matrix4x = Matrix4x4.TRS((Vector3.zero), (lightRotation), (Vector3.one));
		Matrix4x4 matrix4x2 = ((Matrix4x4*)((nint)(&matrix4x)))->inverse;
		Vector3 vector = ((Bounds*)((nint)(&bound)))->extents;
		Vector3 vector2 = ((Bounds*)((nint)(&bound)))->center;
		bool flag = false;
		Bounds bounds = default;
		for (int i = 0; i < 8; i++)
		{
			Vector3 vector3 = (*(NativeArray<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_boundOffsets)))[(i)];
			Vector3 vector4 = vector2;
			vector4.x += vector3.x * vector.x;
			vector4.y += vector3.y * vector.y;
			vector4.z += vector3.z * vector.z;
			Vector3 vector5 = ((Matrix4x4*)((nint)(&matrix4x2)))->MultiplyPoint3x4((vector4));
			if (!flag)
			{
				bounds = new Bounds(vector5, Vector3.zero);
				flag = true;
			}
			else
			{
				((Bounds*)((nint)(&bounds)))->Encapsulate((vector5));
			}
		}
		if (!flag)
		{
			centerWS = vector2;
			size = 0f;
			halfDis = 0f;
			return bound;
		}
		centerWS = ((Matrix4x4*)((nint)(&matrix4x)))->MultiplyPoint3x4((((Bounds*)((nint)(&bounds)))->center));
		size = Mathf.Max((((Bounds*)((nint)(&bounds)))->extents.x), (((Bounds*)((nint)(&bounds)))->extents.y));
		halfDis = ((Bounds*)((nint)(&bounds)))->extents.z;
		return bound;
	}

	private unsafe Bounds ClosestBounds(List<Renderer> renderers, Quaternion lightRotation, out Vector3 centerWS, out float halfDis, out float size)
	{
		((NativeList<Bounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _boundsList)))->Clear();
		for (int num = renderers.Count - 1; num >= 0; num--)
		{
			Renderer renderer = renderers[num];
			if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
			{
				renderers.RemoveAt(num);
			}
			else
			{
				ref NativeList<Bounds> boundsList = ref _boundsList;
				Bounds bounds = ((Renderer)(renderer)).bounds;
				((NativeList<Bounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref boundsList)))->Add(in *(Bounds*)((UIntPtr)(&bounds)));
			}
		}
		IJobExtensions.Run((new ClosestBoundsJob
		{
			lightRotation = lightRotation,
			BoundsList = _boundsList,
			s_boundOffsets = s_boundOffsets,
			outBounds = _bounds,
			centerWS = _centerWS,
			halfDis = _halfDis,
			size = _size
		}));
		centerWS = ((NativeReference<Vector3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _centerWS)))->Value;
		halfDis = ((NativeReference<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _halfDis)))->Value;
		size = ((NativeReference<float>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _size)))->Value;
		return ((NativeReference<Bounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _bounds)))->Value;
	}

	[Obsolete("Obsolete")]
	private unsafe void RenderSingleShadow(int index, CommandBuffer cmd, ScriptableRenderContext context, ref RenderingData renderingData, PerObjectShadowMgr.RoleRenderers roleRenderers)
	{
		Matrix4x4 matrix4x = ((Camera)(lightCamera)).worldToCameraMatrix;
		Matrix4x4 matrix4x2 = ((Camera)(lightCamera)).worldToCameraMatrix;
		Vector4 vector = ((Matrix4x4*)((nint)(&matrix4x2)))->GetRow((2));
		Vector3 vector2 = Vector3.Normalize((Vector3.Lerp((((Transform)(((UnityEngine.Component)(lightCamera)).transform)).forward), (((Transform)(((UnityEngine.Component)(renderingData.cameraData.camera)).transform)).forward), (settings.ViewFactor))));
		vector.x = 0f - vector2.x;
		vector.y = 0f - vector2.y;
		vector.z = 0f - vector2.z;
		((Matrix4x4*)((nint)(&matrix4x)))->SetRow((2), (vector));
		Matrix4x4 matrix4x3 = (GL.GetGPUProjectionMatrix((((Camera)(lightCamera)).projectionMatrix), ((1)) != 0)) * (matrix4x);
		((CommandBuffer)(cmd)).SetGlobalMatrix((string)("_HalfVP"), (matrix4x3));
		Matrix4x4 matrix4x4 = (GL.GetGPUProjectionMatrix((((Camera)(lightCamera)).projectionMatrix), ((1)) != 0)) * (matrix4x);
		Matrix4x4.Inverse((matrix4x4));
		((CommandBuffer)(cmd)).SetGlobalFloat((string)("_FrameCountMod8"), (Time.frameCount % 8));
		((CommandBuffer)(cmd)).SetGlobalMatrix((string)("_PerObjectShadowVP"), (matrix4x4));
		perObjectShadowVPArray[index] = matrix4x4;
		perObjectShadowDitherFadeArray[index] = roleRenderers.ditherFade;
		((CommandBuffer)(cmd)).SetGlobalVector((string)("_PerObjectShadowParam"), (_shadowParam));
		((CommandBuffer)(cmd)).SetGlobalVector((string)("_PerObjectShadowLightDir"), (-(vector)));
		((CommandBuffer)(cmd)).SetGlobalMatrixArray((string)("_PerObjectShadowVPArray"), (perObjectShadowVPArray));
		((CommandBuffer)(cmd)).SetGlobalFloatArray((string)("_PerObjectShadowDitherFadeArray"), (perObjectShadowDitherFadeArray));
		((CommandBuffer)(cmd)).SetGlobalVector((string)("_PerspectiveRemovalCenter"), ((Vector4)(roleRenderers.perspectiveRemovalCenter)));
		((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _tempBounds)))->center = (roleRenderers.perspectiveRemovalCenter);
		((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _tempBounds)))->size = ((Vector3.one) * (0.01f));
		if (GeometryUtility.TestPlanesAABB((_frustumPlanes), (_tempBounds)))
		{
			((CommandBuffer)(cmd)).SetGlobalVector((string)("_PerspectiveRemovalParas"), (roleRenderers.perspectiveRemovalParas));
		}
		else
		{
			((CommandBuffer)(cmd)).SetGlobalVector((string)("_PerspectiveRemovalParas"), (Vector4.zero));
		}
		((FilteringSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _filteringSettings)))->layerMask = ((int)(settings.layerMask));
		((CommandBuffer)(cmd)).EnableShaderKeyword((string)("_PEROBJECT_SHADOW_CASTER"));
		for (int i = 0; i < curRoleRenderers.Count; i++)
		{
			Renderer renderer = curRoleRenderers[i];
			if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null) || !((Renderer)(renderer)).enabled || ((Renderer)(renderer)).forceRenderingOff || !((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).activeInHierarchy)
			{
				continue;
			}
			((Renderer)(renderer)).GetSharedMaterials((List<Material>)(_matCache));
			for (int j = 0; j < _matCache.Count; j++)
			{
				Material material = _matCache[j];
				int num = ((PerObjectShadowPass)(this)).GetPerObjectShadowPassIndex((Material)(material));
				if (num >= 0)
				{
					((CommandBuffer)(cmd)).DrawRenderer((Renderer)(renderer), (Material)(material), (j), (num));
				}
			}
			_matCache.Clear();
		}
		((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(cmd));
		((CommandBuffer)(cmd)).Clear();
		((CommandBuffer)(cmd)).DisableShaderKeyword((string)("_PEROBJECT_SHADOW_CASTER"));
	}

	private int GetPerObjectShadowPassIndex(Material material)
	{
		if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null) || (UnityEngine.Object)(((Material)(material)).shader) == (UnityEngine.Object)(null))
		{
			return -1;
		}
		Shader key = ((Material)(material)).shader;
		if (_shadowPassIndexCache.TryGetValue(key, out var value))
		{
			return value;
		}
		value = ((Material)(material)).FindPass((string)("PerObjectTransparentShadowCasterPass"));
		if (value < 0)
		{
			value = ((Material)(material)).FindPass((string)("PerObjectShadowCasterPass"));
		}
		if (value >= 0)
		{
			_shadowPassIndexCache[key] = value;
		}
		return value;
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		if ((UnityEngine.Object)(PerObjectShadowMergeRT) != (UnityEngine.Object)(null))
		{
			RenderTexture.ReleaseTemporary((RenderTexture)(PerObjectShadowMergeRT));
			PerObjectShadowMergeRT = null;
		}
	}

	private void CalculatePerObjectShadowParam(int tileSize, ref Vector4 shaderParam)
	{
		float num;
		if (!(UnityEngine.Object)(mainLight) || ((Light)(mainLight)).type == LightType.Directional)
		{
			num = 2f / GL.GetGPUProjectionMatrix((((Camera)(lightCamera)).projectionMatrix), ((1)) != 0).m00;
		}
		else if (((Light)(mainLight)).type == LightType.Spot)
		{
			num = Mathf.Tan((((Light)(mainLight)).spotAngle * 0.5f * (MathF.PI / 180f))) * ((Light)(mainLight)).range;
		}
		else
		{
			UnityEngine.Debug.LogWarning(("Only spot and directional shadow casters are supported in universal pipeline"));
			num = 0f;
		}
		float num2 = num / (float)tileSize;
		float num3 = (0f - settings.DepthBias) * num2;
		float num4 = (0f - settings.NormalBias) * num2;
		if (!(UnityEngine.Object)(mainLight) || ((Light)(mainLight)).shadows == LightShadows.Soft)
		{
			num3 *= 2.5f;
			num4 *= 2.5f;
		}
		shaderParam.x = num3;
		shaderParam.y = num4;
		shaderParam.z = settings.ShadowIntensity;
		shaderParam.w = settings.PCFRadius;
	}

	private static void EnsureMergeRT(ref RenderTexture rt, int width, int height, string name)
	{
		if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null) && ((RenderTexture)(rt)).IsCreated() && ((Texture)(rt)).width == width && ((Texture)(rt)).height == height)
		{
			((UnityEngine.Object)(rt)).name = (string)(name);
			return;
		}
		if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
		{
			((RenderTexture)(rt)).Release();
			UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(rt));
			rt = null;
		}
		RenderTexture renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBHalf);
		((UnityEngine.Object)(renderTexture)).name = (string)(name);
		((Texture)(renderTexture)).filterMode = (FilterMode)(1);
		((Texture)(renderTexture)).wrapMode = (TextureWrapMode)(1);
		((RenderTexture)(renderTexture)).useMipMap = ((0)) != 0;
		((RenderTexture)(renderTexture)).autoGenerateMips = ((0)) != 0;
		rt = renderTexture;
		((RenderTexture)(rt)).Create();
		RenderTexture renderTexture2 = RenderTexture.active;
		RenderTexture.active = (RenderTexture)(rt);
		GL.Clear(((0)) != 0, ((1)) != 0, (Color.black));
		RenderTexture.active = (RenderTexture)(renderTexture2);
	}
}
