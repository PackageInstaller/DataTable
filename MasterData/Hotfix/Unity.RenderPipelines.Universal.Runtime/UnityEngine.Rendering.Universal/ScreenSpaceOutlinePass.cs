using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal;

public sealed class ScreenSpaceOutlinePass : ScriptableRenderPass, IDisposable
{
	private sealed class AtlasSet
	{
		public readonly List<RenderTexture> pages = new List<RenderTexture>();

		public int lastUsedFrame;

		public void Dispose()
		{
			foreach (RenderTexture page in pages)
			{
				DestroyAtlas(page);
			}
			pages.Clear();
		}
	}

	private sealed class ParticleGeometry
	{
		public Mesh body;

		public Mesh trails;

		public bool bodyBaked;

		public bool trailsBaked;

		public ParticleGeometry()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private sealed class Entry
	{
		public ScreenSpaceOutline owner;

		public ScreenSpaceOutlineMaskRequest request;

		public OwnerState state;

		public readonly List<Renderer> targets = new List<Renderer>();

		public int page;

		public int tile;

		public int pair;

		public Vector4 rect;

		public Vector4 channels;

		public float width
		{
			get
			{
				if (!owner)
				{
					return request.width;
				}
				return owner.RenderedOutlineWidth;
			}
		}

		public Material maskMaterial
		{
			get
			{
				if (!owner)
				{
					return request.maskMaterial;
				}
				return owner.maskMaterial;
			}
		}
	}

	private sealed class OwnerState
	{
		public Material composite;

		public Material compositeSource;

		public Material inner;

		public Material innerSource;

		public readonly Dictionary<Material, Material> compositeCache = new Dictionary<Material, Material>();

		public readonly Dictionary<Material, Material> innerCache = new Dictionary<Material, Material>();

		public void Dispose()
		{
			foreach (Material value in compositeCache.Values)
			{
				CoreUtils.Destroy(value);
			}
			foreach (Material value2 in innerCache.Values)
			{
				CoreUtils.Destroy(value2);
			}
			compositeCache.Clear();
			innerCache.Clear();
			composite = null;
			inner = null;
		}
	}

	private sealed class CompositePass : ScriptableRenderPass
	{
		private readonly ScreenSpaceOutlinePass owner;

		private static readonly int ResolvedDepth = Shader.PropertyToID("_DepthTemp");

		public CompositePass(ScreenSpaceOutlinePass owner)
		{
			this.owner = owner;
			renderPassEvent = (RenderPassEvent)495;
			colorStoreAction = RenderBufferStoreAction.Store;
			depthStoreAction = RenderBufferStoreAction.Store;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor descriptor)
		{
			ForwardRenderer forwardRenderer = (ForwardRenderer)renderer;
			RenderTargetIdentifier renderTargetIdentifier = forwardRenderer.cameraColorTarget;
			RenderTargetIdentifier renderTargetIdentifier2 = forwardRenderer.cameraDepthTarget;
			if (forwardRenderer.RenderType == CameraRenderType.Base && forwardRenderer.MobilePlatform && forwardRenderer.DepthPassPipeline == DepthPassPipeline.PostPass && (forwardRenderer.MSAASamples > 1 || !forwardRenderer.NeedStencilInTransparentPass))
			{
				renderTargetIdentifier = forwardRenderer.FetchColor0Target().Identifier();
				renderTargetIdentifier2 = new RenderTargetIdentifier(ResolvedDepth);
			}
			ConfigureTarget(renderTargetIdentifier, renderTargetIdentifier2);
			if (RenderingUtils.IsMRT(ScriptableRenderer.GetActiveColorAttachments()))
			{
				ScriptableRenderer.ConfigureActiveTarget(BuiltinRenderTextureType.None, BuiltinRenderTextureType.None);
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData data)
		{
			owner.Composite(context, ref data);
		}
	}

	private const float IdleGraceSeconds = 30f;

	private static float idleSince = -1f;

	private const int GroupsPerPage = 8;

	private const string SystemShaderName = "Hidden/ScreenSpaceOutline/System";

	private const int SystemMaskPass = 0;

	private const int SystemExpandHorizontalPass = 1;

	private const int SystemEdgePass = 2;

	private const int SystemBlurPass = 3;

	private const int SystemExpandVerticalPass = 4;

	private const int SystemDownsamplePass = 5;

	private const int SystemUpsamplePass = 6;

	private const int SystemCompositePass = 7;

	private const int SystemGlowGreenPass = 8;

	private const int SystemGlowAlphaPass = 9;

	private readonly CompositePass compositePass;

	private readonly List<Entry> entries = new List<Entry>();

	private readonly List<Entry> entryPool = new List<Entry>();

	private static readonly IComparer<Entry> EntryOrder = Comparer<Entry>.Create((Entry a, Entry b) =>
	{
		int num = (a.owner ? a.owner.priority : 0).CompareTo(b.owner ? b.owner.priority : 0);
		int num2 = (a.owner ? a.owner.GetInstanceID() : a.request.owner.GetInstanceID());
		int value = (b.owner ? b.owner.GetInstanceID() : b.request.owner.GetInstanceID());
		return (num == 0) ? num2.CompareTo(value) : num;
	});

	private readonly Dictionary<ScreenSpaceOutline, OwnerState> states = new Dictionary<ScreenSpaceOutline, OwnerState>();

	private readonly Dictionary<Vector2Int, AtlasSet> atlasPool = new Dictionary<Vector2Int, AtlasSet>();

	private readonly List<Vector2Int> unusedSizes = new List<Vector2Int>();

	private readonly Dictionary<Camera, Rect> cameraViewports = new Dictionary<Camera, Rect>();

	private readonly List<Camera> deadCameras = new List<Camera>();

	private List<RenderTexture> pages;

	private bool prepared;

	private bool needsComposite;

	private readonly Plane[] planes = new Plane[6];

	private readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();

	private readonly MaterialPropertyBlock particleProperties = new MaterialPropertyBlock();

	private readonly List<Material> sourceMaterials = new List<Material>();

	private readonly Dictionary<ParticleSystemRenderer, ParticleGeometry> particleGeometry = new Dictionary<ParticleSystemRenderer, ParticleGeometry>();

	private readonly List<ParticleGeometry> particleGeometryPool = new List<ParticleGeometry>();

	private Camera currentCamera;

	private int particleGeometryCount;

	private Material systemMaterial;

	private bool shaderErrorReported;

	private int tileWidth;

	private int tileHeight;

	private int screenWidth;

	private int screenHeight;

	private Rect cameraViewport;

	private readonly RenderTexture[] scratches = new RenderTexture[3];

	private readonly RenderTexture[] glowDown = new RenderTexture[16];

	private readonly RenderTexture[] glowWork = new RenderTexture[16];

	private RenderTexture glowSeed;

	public static bool HasActiveRequests
	{
		get
		{
			if (ScreenSpaceOutline.Active.Count == 0)
			{
				return ScreenSpaceOutlineMaskRequest.Active.Count != 0;
			}
			return true;
		}
	}

	private static event Action Idle;

	internal static void ReleaseIfIdle()
	{
		if (HasActiveRequests)
		{
			idleSince = -1f;
		}
		else
		{
			idleSince = Time.realtimeSinceStartup;
		}
	}

	private static void DestroyAtlas(RenderTexture atlas)
	{
		if ((bool)atlas)
		{
			atlas.Release();
			CoreUtils.Destroy(atlas);
		}
	}

	public ScreenSpaceOutlinePass()
	{
		renderPassEvent = RenderPassEvent.BeforeRenderingPrepasses;
		colorStoreAction = RenderBufferStoreAction.Store;
		depthStoreAction = RenderBufferStoreAction.Store;
		compositePass = new CompositePass(this);
		ScreenSpaceOutline.Removed += Remove;
		Idle += ReleaseResources;
	}

	public void PrepareCamera(ForwardRenderer forward, ref CameraData data)
	{
		ScreenSpaceOutline.PrepareMaterialRendering(data.camera);
		ReleaseFrame();
		Camera camera = data.camera;
		if (!HasActiveRequests || camera.cameraType == CameraType.Preview || (data.renderType != CameraRenderType.Base && data.renderType != CameraRenderType.Overlay) || data.isStereoEnabled)
		{
			foreach (ScreenSpaceOutlineMaskRequest item in ScreenSpaceOutlineMaskRequest.Active)
			{
				item.Publish(default);
			}
			return;
		}
		screenWidth = Mathf.Max(1, data.cameraTargetDescriptor.width);
		screenHeight = Mathf.Max(1, data.cameraTargetDescriptor.height);
		Vector2Int key = new Vector2Int(screenWidth, screenHeight);
		if (atlasPool.TryGetValue(key, out var value))
		{
			value.lastUsedFrame = Time.frameCount;
		}
		GeometryUtility.CalculateFrustumPlanes(camera, planes);
		bool flag = false;
		foreach (ScreenSpaceOutlineMaskRequest item2 in ScreenSpaceOutlineMaskRequest.Active)
		{
			int count = entries.Count;
			if (count == entryPool.Count)
			{
				entryPool.Add(new Entry());
			}
			Entry entry = entryPool.get_Item(count);
			entry.owner = null;
			entry.request = item2;
			entry.targets.Clear();
			entries.Add(entry);
			if (!item2.owner || !item2.owner.gameObject.activeInHierarchy || (data.isSceneViewCamera && !item2.showInSceneView) || ((bool)item2.consumer && (!item2.consumer.enabled || !item2.consumer.gameObject.activeInHierarchy || (camera.cullingMask & (1 << item2.consumer.gameObject.layer)) == 0 || !GeometryUtility.TestPlanesAABB(planes, item2.consumer.bounds))) || item2.targets == null)
			{
				continue;
			}
			Renderer[] targets = item2.targets;
			foreach (Renderer renderer in targets)
			{
				if ((bool)renderer && renderer.enabled && renderer.gameObject.activeInHierarchy && (renderer is MeshRenderer || renderer is SkinnedMeshRenderer || renderer is ParticleSystemRenderer) && (camera.cullingMask & (1 << renderer.gameObject.layer)) != 0 && GeometryUtility.TestPlanesAABB(planes, renderer.bounds))
				{
					entry.targets.Add(renderer);
				}
			}
			flag |= entry.targets.Count > 0;
		}
		foreach (ScreenSpaceOutline item3 in ScreenSpaceOutline.Active)
		{
			if (!item3 || (item3.RenderedOutlineWidth <= 0f && !item3.HasOverlayMaterial))
			{
				continue;
			}
			int count2 = entries.Count;
			if (count2 == entryPool.Count)
			{
				entryPool.Add(new Entry());
			}
			Entry entry2 = entryPool.get_Item(count2);
			entry2.owner = item3;
			entry2.request = null;
			entry2.targets.Clear();
			entries.Add(entry2);
			if (!item3.isActiveAndEnabled || (data.isSceneViewCamera && !item3.showInSceneView))
			{
				continue;
			}
			Renderer[] targets = item3.GetRenderers();
			foreach (Renderer renderer2 in targets)
			{
				if ((bool)renderer2 && renderer2.enabled && renderer2.gameObject.activeInHierarchy && item3.Owns(renderer2) && (camera.cullingMask & (1 << renderer2.gameObject.layer)) != 0 && GeometryUtility.TestPlanesAABB(planes, renderer2.bounds))
				{
					entry2.targets.Add(renderer2);
				}
			}
			flag |= entry2.targets.Count > 0;
		}
		if (!flag || !EnsureMaterials(forward))
		{
			foreach (ScreenSpaceOutlineMaskRequest item4 in ScreenSpaceOutlineMaskRequest.Active)
			{
				item4.Publish(default);
			}
			return;
		}
		currentCamera = camera;
		entries.Sort(EntryOrder);
		tileWidth = Mathf.Max(1, (screenWidth + 1) / 2);
		tileHeight = Mathf.Max(1, (screenHeight + 1) / 2);
		if (value == null)
		{
			if (atlasPool.Count == 0)
			{
				RenderPipelineManager.endFrameRendering += TrimAtlasPool;
			}
			value = new AtlasSet
			{
				lastUsedFrame = Time.frameCount
			};
			atlasPool.Add(key, value);
		}
		pages = value.pages;
		cameraViewport = (cameraViewports.TryGetValue(camera, out var value2) ? new Rect(value2.x * (float)screenWidth, value2.y * (float)screenHeight, value2.width * (float)screenWidth, value2.height * (float)screenHeight) : new Rect(0f, 0f, screenWidth, screenHeight));
		for (int j = 0; j < entries.Count; j++)
		{
			Entry entry3 = entries.get_Item(j);
			if ((bool)entry3.owner && !states.TryGetValue(entry3.owner, out entry3.state))
			{
				entry3.state = new OwnerState();
				states.Add(entry3.owner, entry3.state);
			}
			needsComposite |= entry3.owner != null && entry3.targets.Count > 0;
			entry3.page = j / 8;
			entry3.tile = j % 8 / 2;
			entry3.pair = j % 2;
			int num = Mathf.Min(8, entries.Count - entry3.page * 8);
			int num2 = ((num <= 2) ? 1 : 2);
			int num3 = ((num <= 4) ? 1 : 2);
			entry3.rect = new Vector4(1f / (float)num2, 1f / (float)num3, (float)(entry3.tile % 2) / (float)num2, (float)(entry3.tile / 2) / (float)num3);
			entry3.channels = ((entry3.pair == 0) ? new Vector4(1f, 0f, 0f, 0f) : new Vector4(0f, 0f, 1f, 0f));
		}
		EnsureAtlasPages();
		PublishMasks();
		prepared = true;
	}

	public void Enqueue(ForwardRenderer forward, ref RenderingData data)
	{
		if (prepared && !(currentCamera != data.cameraData.camera))
		{
			forward.EnqueuePass(this);
			if (needsComposite)
			{
				forward.EnqueuePass(compositePass);
			}
		}
	}

	private void TrimAtlasPool(ScriptableRenderContext context, Camera[] cameras)
	{
		if (HasActiveRequests)
		{
			idleSince = -1f;
		}
		else if (idleSince >= 0f && Time.realtimeSinceStartup - idleSince >= 30f)
		{
			idleSince = -1f;
			Idle?.Invoke();
			return;
		}
		int num = Time.frameCount - 1;
		int num2 = (ScreenSpaceOutline.Active.Count + ScreenSpaceOutlineMaskRequest.Active.Count + 8 - 1) / 8;
		foreach (KeyValuePair<Vector2Int, AtlasSet> item in atlasPool)
		{
			if (item.Value.lastUsedFrame < num)
			{
				unusedSizes.Add(item.Key);
			}
			List<RenderTexture> list = item.Value.pages;
			while (list.Count > num2)
			{
				DestroyAtlas(list.get_Item(list.Count - 1));
				list.RemoveAt(list.Count - 1);
			}
		}
		foreach (Vector2Int unusedSize in unusedSizes)
		{
			atlasPool.get_Item(unusedSize).Dispose();
			atlasPool.Remove(unusedSize);
		}
		unusedSizes.Clear();
		foreach (KeyValuePair<Camera, Rect> cameraViewport in cameraViewports)
		{
			if (!cameraViewport.Key)
			{
				deadCameras.Add(cameraViewport.Key);
			}
		}
		foreach (Camera deadCamera in deadCameras)
		{
			cameraViewports.Remove(deadCamera);
		}
		deadCameras.Clear();
		if (atlasPool.Count == 0)
		{
			cameraViewports.Clear();
			RenderPipelineManager.endFrameRendering -= TrimAtlasPool;
		}
	}

	private void EnsureAtlasPages()
	{
		int num = (entries.Count + 8 - 1) / 8;
		while (pages.Count > num)
		{
			DestroyAtlas(pages.get_Item(pages.Count - 1));
			pages.RemoveAt(pages.Count - 1);
		}
		for (int i = 0; i < num; i++)
		{
			int num2 = Mathf.Min(8, entries.Count - i * 8);
			int num3 = tileWidth * ((num2 <= 2) ? 1 : 2);
			int num4 = tileHeight * ((num2 <= 4) ? 1 : 2);
			if (i == pages.Count)
			{
				pages.Add(null);
			}
			RenderTexture renderTexture = pages.get_Item(i);
			if ((bool)renderTexture && renderTexture.width == num3 && renderTexture.height == num4)
			{
				if (!renderTexture.IsCreated())
				{
					renderTexture.Create();
				}
				continue;
			}
			DestroyAtlas(renderTexture);
			renderTexture = new RenderTexture(num3, num4, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
			{
				name = "Screen Space Outline Atlas " + i,
				hideFlags = HideFlags.HideAndDontSave,
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp,
				useMipMap = false,
				autoGenerateMips = false
			};
			renderTexture.Create();
			pages.set_Item(i, renderTexture);
		}
	}

	private void PublishMasks()
	{
		foreach (Entry entry in entries)
		{
			if (entry.request != null && entry.request.isRegistered)
			{
				entry.request.Publish((entry.targets.Count == 0) ? default(ScreenSpaceOutlineMaskData) : new ScreenSpaceOutlineMaskData(currentCamera, pages.get_Item(entry.page), entry.rect, entry.channels, (entry.pair == 0) ? new Vector4(0f, 1f, 0f, 0f) : new Vector4(0f, 0f, 0f, 1f), screenWidth, screenHeight, cameraViewport));
			}
		}
	}

	private bool EnsureMaterials(ForwardRenderer forward)
	{
		if ((bool)systemMaterial)
		{
			return true;
		}
		ForwardRendererData forwardRendererData = forward.m_ForwardRendererData;
		Shader shader = (((bool)forwardRendererData && forwardRendererData.shaders != null) ? forwardRendererData.shaders.screenSpaceOutlineSystemShader : null);
		if (!shader || !shader.isSupported)
		{
			if (!shaderErrorReported)
			{
				Debug.LogError("ScreenSpaceOutline: required shaders are missing or unsupported.");
			}
			shaderErrorReported = true;
			return false;
		}
		systemMaterial = CoreUtils.CreateEngineMaterial(shader);
		return true;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor descriptor)
	{
		if (((ForwardRenderer)renderer).RenderType == CameraRenderType.Overlay)
		{
			ConfigureTarget(renderer.cameraColorTarget, renderer.cameraDepthTarget);
		}
		else
		{
			ConfigureTarget(new RenderTargetIdentifier(pages.get_Item(0)), BuiltinRenderTextureType.CameraTarget);
		}
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData data)
	{
		if (entries.Count == 0 || !systemMaterial)
		{
			return;
		}
		ForwardRenderer forwardRenderer = (ForwardRenderer)renderer;
		cameraViewport = ((forwardRenderer.cameraColorTarget == BuiltinRenderTextureType.CameraTarget) ? data.cameraData.pixelRect : new Rect(0f, 0f, screenWidth, screenHeight));
		cameraViewports.set_Item(currentCamera, new Rect(cameraViewport.x / (float)screenWidth, cameraViewport.y / (float)screenHeight, cameraViewport.width / (float)screenWidth, cameraViewport.height / (float)screenHeight));
		CommandBuffer commandBuffer = CommandBufferPool.Get("Screen Space Outline Masks");
		try
		{
			int num = (entries.Count + 8 - 1) / 8;
			Matrix4x4 proj = (forwardRenderer.HasTAA ? TemporalAntiAliasing.jitteredProjectMatrix : data.cameraData.projectionMatrix);
			commandBuffer.SetViewProjectionMatrices(data.cameraData.viewMatrix, proj);
			for (int i = 0; i < num; i++)
			{
				int num2 = i * 8;
				int num3 = Mathf.Min(num2 + 8, entries.Count);
				int num4 = num3 - num2;
				int num5 = ((num4 > 4) ? 2 : ((num4 > 2) ? 1 : 0));
				RenderTextureDescriptor desc = new RenderTextureDescriptor(tileWidth * ((num4 <= 2) ? 1 : 2), tileHeight * ((num4 <= 4) ? 1 : 2), RenderTextureFormat.ARGB32, 0);
				desc.msaaSamples = 1;
				desc.sRGB = false;
				desc.useMipMap = false;
				desc.autoGenerateMips = false;
				bool flag = false;
				for (int j = num2; j < num3; j++)
				{
					flag |= entries.get_Item(j).width > 0f;
				}
				RenderTexture renderTexture = scratches[num5];
				if (flag && !renderTexture)
				{
					renderTexture = (scratches[num5] = RenderTexture.GetTemporary(desc));
					renderTexture.filterMode = FilterMode.Bilinear;
					renderTexture.wrapMode = TextureWrapMode.Clamp;
				}
				RenderTexture renderTexture2 = pages.get_Item(i);
				SetColorTarget(commandBuffer, renderTexture2);
				commandBuffer.SetViewport(new Rect(0f, 0f, desc.width, desc.height));
				commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, Color.clear);
				for (int k = num2; k < num3; k++)
				{
					Entry entry = entries.get_Item(k);
					Rect rect = TileViewport(entry.tile);
					commandBuffer.SetViewport(rect);
					commandBuffer.EnableScissorRect(rect);
					commandBuffer.SetGlobalVector("_ScreenSpaceOutlineWriteChannel", entry.channels);
					foreach (Renderer target in entry.targets)
					{
						DrawMask(commandBuffer, entry, target);
					}
					commandBuffer.DisableScissorRect();
				}
				int num6 = 0;
				while (flag && num6 < 2)
				{
					SetColorTarget(commandBuffer, (num6 == 0) ? renderTexture : renderTexture2);
					commandBuffer.SetViewport(new Rect(0f, 0f, desc.width, desc.height));
					commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, Color.clear);
					for (int l = 0; l < 4; l++)
					{
						int num7 = num2 + l * 2;
						if (num7 >= num3)
						{
							break;
						}
						properties.Clear();
						properties.SetTexture("_ScreenSpaceOutlineSource", (num6 == 0) ? renderTexture2 : renderTexture);
						properties.SetVector("_ScreenSpaceOutlineRect", entries.get_Item(num7).rect);
						properties.SetVector("_ScreenSpaceOutlineSourceSize", new Vector4(desc.width, desc.height, 1f / (float)desc.width, 1f / (float)desc.height));
						float num8 = (float)screenWidth / 1920f;
						float num9 = Mathf.Clamp(entries.get_Item(num7).width, 0f, 64f) * num8;
						float num10 = ((num7 + 1 < num3) ? (Mathf.Clamp(entries.get_Item(num7 + 1).width, 0f, 64f) * num8) : 0f);
						properties.SetVector("_ScreenSpaceOutlineWidths", new Vector4(num9 / (float)screenWidth, num9 / (float)screenHeight, num10 / (float)screenWidth, num10 / (float)screenHeight));
						commandBuffer.SetViewport(TileViewport(l));
						commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, systemMaterial, 0, (num6 == 0) ? 1 : 4, properties);
					}
					num6++;
				}
				for (int m = num2; m < num3; m++)
				{
					Entry entry2 = entries.get_Item(m);
					if ((bool)entry2.owner && entry2.targets.Count > 0 && entry2.owner.RenderedOutlineWidth > 0f && entry2.owner.effect == ScreenSpaceOutline.Effect.Glow && entry2.owner.RenderedGlowIntensity > 0f)
					{
						BuildGlow(commandBuffer, entry2, renderTexture);
					}
				}
			}
			commandBuffer.SetViewProjectionMatrices(data.cameraData.viewMatrix, data.cameraData.projectionMatrix);
			commandBuffer.DisableScissorRect();
			commandBuffer.SetViewport(cameraViewport);
			context.ExecuteCommandBuffer(commandBuffer);
			ScriptableRenderer.ConfigureActiveTarget(new RenderTargetIdentifier(pages.get_Item(num - 1)), BuiltinRenderTextureType.CameraTarget);
			PublishMasks();
		}
		finally
		{
			ReleaseGlow();
			for (int n = 0; n < scratches.Length; n++)
			{
				if ((bool)scratches[n])
				{
					RenderTexture.ReleaseTemporary(scratches[n]);
				}
				scratches[n] = null;
			}
			CommandBufferPool.Release(commandBuffer);
		}
	}

	private Rect TileViewport(int tile)
	{
		return new Rect(tile % 2 * tileWidth, tile / 2 * tileHeight, tileWidth, tileHeight);
	}

	private static void SetColorTarget(CommandBuffer cmd, RenderTexture texture)
	{
		cmd.SetRenderTarget(new RenderTargetIdentifier(texture), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
	}

	private void DrawMask(CommandBuffer cmd, Entry entry, Renderer target)
	{
		GetSourceMaterials(target);
		for (int i = 0; i < sourceMaterials.Count; i++)
		{
			Material material = sourceMaterials.get_Item(i);
			Material material2 = (entry.maskMaterial ? entry.maskMaterial : material);
			int num = (material2 ? material2.FindPass("ScreenSpaceOutlineMask") : (-1));
			if ((bool)entry.maskMaterial || num >= 0)
			{
				DrawTarget(cmd, target, material2, i, Mathf.Max(0, num));
			}
			else
			{
				DrawTarget(cmd, target, systemMaterial, i, 0);
			}
		}
	}

	private void GetSourceMaterials(Renderer target)
	{
		sourceMaterials.Clear();
		target.GetSharedMaterials(sourceMaterials);
		ParticleSystemRenderer particleSystemRenderer = target as ParticleSystemRenderer;
		if ((bool)particleSystemRenderer && (bool)particleSystemRenderer.trailMaterial && sourceMaterials.Count == 1)
		{
			sourceMaterials.Add(particleSystemRenderer.trailMaterial);
		}
	}

	private void DrawTarget(CommandBuffer cmd, Renderer target, Material material, int submesh, int shaderPass)
	{
		ParticleSystemRenderer particleSystemRenderer = target as ParticleSystemRenderer;
		if (!particleSystemRenderer)
		{
			cmd.DrawRenderer(target, material, submesh, shaderPass);
			return;
		}
		bool flag = submesh == 1 && (bool)particleSystemRenderer.trailMaterial;
		if ((submesh != 0 && !flag) || (!flag && particleSystemRenderer.renderMode == ParticleSystemRenderMode.None))
		{
			return;
		}
		if (!particleGeometry.TryGetValue(particleSystemRenderer, out var value))
		{
			if (particleGeometryCount == particleGeometryPool.Count)
			{
				particleGeometryPool.Add(new ParticleGeometry());
			}
			value = particleGeometryPool.get_Item(particleGeometryCount++);
			value.bodyBaked = (value.trailsBaked = false);
			particleGeometry.Add(particleSystemRenderer, value);
		}
		Mesh mesh = (flag ? value.trails : value.body);
		if (!mesh)
		{
			mesh = new Mesh
			{
				name = (flag ? "Outline Particle Trails" : "Outline Particle Geometry"),
				hideFlags = HideFlags.HideAndDontSave,
				indexFormat = IndexFormat.UInt32
			};
			mesh.MarkDynamic();
			if (flag)
			{
				value.trails = mesh;
			}
			else
			{
				value.body = mesh;
			}
		}
		if (flag ? (!value.trailsBaked) : (!value.bodyBaked))
		{
			mesh.Clear(keepVertexLayout: false);
			if (flag)
			{
				particleSystemRenderer.BakeTrailsMesh(mesh, currentCamera, useTransform: true);
				value.trailsBaked = true;
			}
			else
			{
				particleSystemRenderer.BakeMesh(mesh, currentCamera, useTransform: true);
				value.bodyBaked = true;
			}
		}
		if (mesh.vertexCount == 0)
		{
			return;
		}
		Matrix4x4 matrix = Matrix4x4.Translate(particleSystemRenderer.transform.position);
		MaterialPropertyBlock materialPropertyBlock = null;
		if (target.HasPropertyBlock())
		{
			particleProperties.Clear();
			if (submesh == 0)
			{
				target.GetPropertyBlock(particleProperties, 0);
			}
			if (particleProperties.isEmpty)
			{
				target.GetPropertyBlock(particleProperties);
			}
			materialPropertyBlock = particleProperties;
		}
		for (int i = 0; i < mesh.subMeshCount; i++)
		{
			cmd.DrawMesh(mesh, matrix, material, i, shaderPass, materialPropertyBlock);
		}
	}

	private void SetInputs(Material material, Entry entry)
	{
		material.SetTexture("_ScreenSpaceOutlineAtlas", pages.get_Item(entry.page));
		material.SetVector("_ScreenSpaceOutlineRect", entry.rect);
		material.SetVector("_ScreenSpaceOutlineBaseChannel", entry.channels);
		material.SetVector("_ScreenSpaceOutlineExpandedChannel", (entry.pair == 0) ? new Vector4(0f, 1f, 0f, 0f) : new Vector4(0f, 0f, 0f, 1f));
		RenderTexture renderTexture = pages.get_Item(entry.page);
		material.SetVector("_ScreenSpaceOutlineAtlasSize", new Vector4(renderTexture.width, renderTexture.height, 1f / (float)renderTexture.width, 1f / (float)renderTexture.height));
		material.SetVector("_ScreenSpaceOutlineScreenSize", new Vector4(screenWidth, screenHeight, 1f / (float)screenWidth, 1f / (float)screenHeight));
		material.SetVector("_ScreenSpaceOutlineViewport", new Vector4(cameraViewport.x, cameraViewport.y, cameraViewport.width, cameraViewport.height));
		Color renderedOutlineColor = entry.owner.RenderedOutlineColor;
		renderedOutlineColor.a *= entry.owner.RenderedOutlineIntensity;
		material.SetColor("_ScreenSpaceOutlineColor", renderedOutlineColor);
		material.SetFloat("_ScreenSpaceOutlineBreathing", entry.owner.RenderedBreathing ? 1 : 0);
		material.SetFloat("_ScreenSpaceOutlineBreathingFrequency", entry.owner.breathingFrequency);
		material.SetFloat("_ScreenSpaceOutlineBreathingMin", entry.owner.breathingMin);
		material.SetInt("_ScreenSpaceOutlineStencilRef", entry.owner.stencilRef);
		material.SetInt("_ScreenSpaceOutlineStencilReadMask", entry.owner.stencilReadMask);
		material.SetInt("_ScreenSpaceOutlineStencilComp", (int)entry.owner.stencilCompare);
		material.SetInt("_ScreenSpaceOutlineStencilWriteMask", Mathf.Clamp(entry.owner.stencilWriteMask, 0, 255));
		material.SetInt("_ScreenSpaceOutlineStencilPass", (int)entry.owner.stencilPass);
		material.SetInt("_ScreenSpaceOutlineStencilFail", (int)entry.owner.stencilFail);
		material.SetInt("_ScreenSpaceOutlineStencilZFail", (int)entry.owner.stencilZFail);
	}

	private void DrawInner(CommandBuffer cmd, Entry entry)
	{
		if (!entry.owner.HasOverlayMaterial)
		{
			return;
		}
		Material innerMaterial = entry.owner.innerMaterial;
		if (!innerMaterial)
		{
			return;
		}
		if (!entry.state.innerCache.TryGetValue(innerMaterial, out entry.state.inner) || !entry.state.inner)
		{
			entry.state.inner = new Material(innerMaterial)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
			entry.state.innerCache.set_Item(innerMaterial, entry.state.inner);
		}
		entry.state.innerSource = innerMaterial;
		Material inner = entry.state.inner;
		if (inner.shader != innerMaterial.shader)
		{
			inner.shader = innerMaterial.shader;
		}
		inner.CopyPropertiesFromMaterial(innerMaterial);
		SetInputs(inner, entry);
		entry.owner.ApplyInnerMaterialProperties(inner, currentCamera);
		inner.SetFloat("_ScreenSpaceOutlineInnerMaskEnabled", 1f);
		int num = inner.FindPass("ScreenSpaceOutlineInner");
		if (num < 0)
		{
			num = 0;
		}
		foreach (Renderer target in entry.targets)
		{
			if ((bool)target && target.enabled && target.gameObject.activeInHierarchy)
			{
				GetSourceMaterials(target);
				for (int i = 0; i < sourceMaterials.Count; i++)
				{
					DrawTarget(cmd, target, inner, i, num);
				}
			}
		}
	}

	private void Composite(ScriptableRenderContext context, ref RenderingData data)
	{
		if (pages.Count == 0)
		{
			return;
		}
		Matrix4x4 proj = (((ForwardRenderer)renderer).HasTAA ? TemporalAntiAliasing.jitteredProjectMatrix : data.cameraData.projectionMatrix);
		RenderTargetIdentifier renderTargetIdentifier = compositePass.colorAttachment;
		cameraViewport = ((renderTargetIdentifier == BuiltinRenderTextureType.CameraTarget) ? data.cameraData.pixelRect : new Rect(0f, 0f, screenWidth, screenHeight));
		CommandBuffer commandBuffer = CommandBufferPool.Get("Screen Space Outline Composite");
		try
		{
			foreach (Entry entry in entries)
			{
				if (!entry.owner || !entry.owner.isActiveAndEnabled || entry.targets.Count == 0)
				{
					continue;
				}
				Material material = (entry.owner.compositeMaterial ? entry.owner.compositeMaterial : systemMaterial);
				if (!entry.state.compositeCache.TryGetValue(material, out entry.state.composite) || !entry.state.composite)
				{
					entry.state.composite = new Material(material)
					{
						hideFlags = HideFlags.HideAndDontSave
					};
					entry.state.compositeCache.set_Item(material, entry.state.composite);
				}
				entry.state.compositeSource = material;
				Material composite = entry.state.composite;
				if (material != systemMaterial)
				{
					composite.CopyPropertiesFromMaterial(material);
				}
				SetInputs(composite, entry);
				properties.Clear();
				bool flag = entry.owner.effect == ScreenSpaceOutline.Effect.Glow;
				properties.SetFloat("_ScreenSpaceOutlineGlowEnabled", flag ? 1 : 0);
				properties.SetFloat("_ScreenSpaceOutlineGlowIntensity", flag ? entry.owner.RenderedGlowIntensity : 0f);
				commandBuffer.DisableScissorRect();
				commandBuffer.SetViewport(cameraViewport);
				commandBuffer.SetViewProjectionMatrices(data.cameraData.viewMatrix, proj);
				DrawInner(commandBuffer, entry);
				if (!(entry.owner.RenderedOutlineWidth <= 0f))
				{
					int num = ((material == systemMaterial) ? 7 : composite.FindPass("ScreenSpaceOutlineComposite"));
					if (num < 0)
					{
						num = 0;
					}
					commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, composite, 0, num, properties);
				}
			}
			commandBuffer.SetViewport(cameraViewport);
			context.ExecuteCommandBuffer(commandBuffer);
		}
		finally
		{
			CommandBufferPool.Release(commandBuffer);
		}
	}

	private RenderTexture GlowTexture(RenderTexture[] textures, int level)
	{
		if (!textures[level])
		{
			RenderTextureFormat colorFormat = (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RHalf) ? RenderTextureFormat.RHalf : RenderTextureFormat.ARGBHalf);
			RenderTextureDescriptor desc = new RenderTextureDescriptor(Mathf.Max(1, tileWidth >> level), Mathf.Max(1, tileHeight >> level), colorFormat, 0);
			desc.sRGB = false;
			desc.msaaSamples = 1;
			textures[level] = RenderTexture.GetTemporary(desc);
			textures[level].filterMode = FilterMode.Bilinear;
			textures[level].wrapMode = TextureWrapMode.Clamp;
		}
		return textures[level];
	}

	private void BuildGlow(CommandBuffer cmd, Entry entry, RenderTexture innerSource)
	{
		RenderTexture renderTexture = GlowTexture(glowDown, 0);
		properties.Clear();
		properties.SetTexture("_ScreenSpaceOutlineSource", pages.get_Item(entry.page));
		properties.SetVector("_ScreenSpaceOutlineRect", entry.rect);
		properties.SetVector("_ScreenSpaceOutlineChannels", new Vector4(entry.channels.x, entry.channels.z, 0f, 0f));
		RenderTexture renderTexture2 = pages.get_Item(entry.page);
		properties.SetVector("_ScreenSpaceOutlineSourceSize", new Vector4(renderTexture2.width, renderTexture2.height, 1f / (float)renderTexture2.width, 1f / (float)renderTexture2.height));
		DrawGlow(cmd, renderTexture, 2);
		float num = Mathf.Clamp(entry.owner.RenderedGlowRadius, 0f, 1024f);
		Blur(cmd, renderTexture, GlowTexture(glowWork, 0), new Vector2(1f / (float)tileWidth, 0f));
		if (num <= 2f || Mathf.Max(tileWidth, tileHeight) <= 1)
		{
			SetGlowSource(glowWork[0]);
			properties.SetVector("_ScreenSpaceOutlineBlurStep", new Vector2(0f, 1f / (float)tileHeight));
			WriteGlowToAtlas(cmd, entry, innerSource, upsample: false);
			return;
		}
		if (!glowSeed)
		{
			glowSeed = RenderTexture.GetTemporary(renderTexture.descriptor);
			glowSeed.filterMode = FilterMode.Bilinear;
			glowSeed.wrapMode = TextureWrapMode.Clamp;
		}
		Blur(cmd, glowWork[0], glowSeed, new Vector2(0f, 1f / (float)tileHeight));
		int num2 = 0;
		RenderTexture renderTexture3 = glowSeed;
		while (num2 < glowDown.Length - 1 && Mathf.Max(renderTexture3.width, renderTexture3.height) > 1 && num > 2f * (float)(1 << num2))
		{
			SetGlowSource(renderTexture3);
			renderTexture3 = GlowTexture(glowDown, ++num2);
			DrawGlow(cmd, renderTexture3, 5);
		}
		for (int num3 = num2 - 1; num3 >= 0; num3--)
		{
			SetGlowSource(renderTexture3);
			properties.SetTexture("_ScreenSpaceOutlineLowGlow", (num3 == 0) ? glowSeed : glowDown[num3]);
			float num4 = 2f * (float)(1 << num3);
			float value = Mathf.Clamp01(num / num4 - 1f);
			properties.SetFloat("_ScreenSpaceOutlineGlowRadiusBlend", value);
			if (num3 == 0)
			{
				WriteGlowToAtlas(cmd, entry, innerSource, upsample: true);
			}
			else
			{
				renderTexture3 = GlowTexture(glowWork, num3);
				DrawGlow(cmd, renderTexture3, 6);
			}
		}
	}

	private void WriteGlowToAtlas(CommandBuffer cmd, Entry entry, RenderTexture innerSource, bool upsample)
	{
		properties.SetTexture("_ScreenSpaceOutlineInnerSource", innerSource);
		properties.SetVector("_ScreenSpaceOutlineInnerSourceSize", new Vector4(innerSource.width, innerSource.height, 1f / (float)innerSource.width, 1f / (float)innerSource.height));
		properties.SetVector("_ScreenSpaceOutlineRect", entry.rect);
		properties.SetVector("_ScreenSpaceOutlineBaseChannel", entry.channels);
		properties.SetFloat("_ScreenSpaceOutlineGlowFinalUpsample", upsample ? 1 : 0);
		cmd.SetRenderTarget(new RenderTargetIdentifier(pages.get_Item(entry.page)), RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
		cmd.SetViewport(TileViewport(entry.tile));
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, systemMaterial, 0, (entry.pair == 0) ? 8 : 9, properties);
	}

	private void SetGlowSource(RenderTexture from)
	{
		properties.Clear();
		properties.SetTexture("_ScreenSpaceOutlineSource", from);
		properties.SetVector("_ScreenSpaceOutlineSourceSize", new Vector4(from.width, from.height, 1f / (float)from.width, 1f / (float)from.height));
	}

	private void DrawGlow(CommandBuffer cmd, RenderTexture to, int shaderPass)
	{
		SetColorTarget(cmd, to);
		cmd.SetViewport(new Rect(0f, 0f, to.width, to.height));
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, systemMaterial, 0, shaderPass, properties);
	}

	private void Blur(CommandBuffer cmd, RenderTexture from, RenderTexture to, Vector2 direction)
	{
		properties.Clear();
		properties.SetTexture("_ScreenSpaceOutlineSource", from);
		properties.SetVector("_ScreenSpaceOutlineBlurStep", new Vector4(direction.x, direction.y, 0f, 0f));
		DrawGlow(cmd, to, 3);
	}

	private void ReleaseGlow()
	{
		for (int i = 0; i < glowDown.Length; i++)
		{
			if ((bool)glowDown[i])
			{
				RenderTexture.ReleaseTemporary(glowDown[i]);
			}
			if ((bool)glowWork[i])
			{
				RenderTexture.ReleaseTemporary(glowWork[i]);
			}
			glowDown[i] = (glowWork[i] = null);
		}
		if ((bool)glowSeed)
		{
			RenderTexture.ReleaseTemporary(glowSeed);
		}
		glowSeed = null;
	}

	private void ReleaseFrame()
	{
		particleGeometry.Clear();
		particleGeometryCount = 0;
		currentCamera = null;
		prepared = (needsComposite = false);
		pages = null;
		foreach (Entry item in entryPool)
		{
			item.owner = null;
			item.request = null;
			item.state = null;
			item.targets.Clear();
		}
		entries.Clear();
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		ReleaseFrame();
	}

	private void Remove(ScreenSpaceOutline owner)
	{
		if (states.TryGetValue(owner, out var value))
		{
			value.Dispose();
			states.Remove(owner);
		}
	}

	public void Dispose()
	{
		ScreenSpaceOutline.Removed -= Remove;
		Idle -= ReleaseResources;
		ReleaseResources();
		ReleaseMaterials();
	}

	private void ReleaseResources()
	{
		RenderPipelineManager.endFrameRendering -= TrimAtlasPool;
		foreach (ScreenSpaceOutlineMaskRequest item in ScreenSpaceOutlineMaskRequest.Active)
		{
			item.Publish(default);
		}
		ReleaseFrame();
		foreach (AtlasSet value in atlasPool.Values)
		{
			value.Dispose();
		}
		atlasPool.Clear();
		unusedSizes.Clear();
		cameraViewports.Clear();
		deadCameras.Clear();
		entryPool.Clear();
	}

	private void ReleaseMaterials()
	{
		foreach (OwnerState value in states.Values)
		{
			value.Dispose();
		}
		states.Clear();
		foreach (ParticleGeometry item in particleGeometryPool)
		{
			CoreUtils.Destroy(item.body);
			CoreUtils.Destroy(item.trails);
		}
		particleGeometryPool.Clear();
		CoreUtils.Destroy(systemMaterial);
		systemMaterial = null;
	}
}
