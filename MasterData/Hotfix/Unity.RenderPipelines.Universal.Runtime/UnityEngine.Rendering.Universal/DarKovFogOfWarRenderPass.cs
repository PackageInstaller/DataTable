namespace UnityEngine.Rendering.Universal;

public sealed class DarKovFogOfWarRenderPass : ScriptableRenderPass
{
	private static class DarKovFogOfWarShaderConstants
	{
		public static readonly int _DarKovFOWMask = Shader.PropertyToID("_DarKovFOWMask");
	}

	private const string ProfilerTag = "DarKov Fog Of War Render Pass";

	private readonly ProfilingSampler _profilingSampler = ProfilingSampler.Get(URPProfileId.FogOfWar);

	private readonly Material _maskMaterial;

	private DarKovFogOfWar _darKovFogOfWar;

	private RenderTargetHandle _colorRT;

	private RenderTexture _maskRT;

	private Vector2Int _maskRTSize;

	private bool _maskRTInitialized;

	public DarKovFogOfWarRenderPass(RenderPassEvent renderPassEvent, Material maskMaterial)
	{
		base.renderPassEvent = renderPassEvent;
		_maskMaterial = maskMaterial;
	}

	public void Setup(in RenderTargetHandle colorSource)
	{
		_colorRT = colorSource;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		VolumeStack stack = VolumeManager.instance.stack;
		_darKovFogOfWar = stack.GetComponent<DarKovFogOfWar>();
		CameraData cameraData = renderingData.cameraData;
		if (!_darKovFogOfWar.IsActive() || cameraData.isSceneViewCamera)
		{
			return;
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get("DarKov Fog Of War Render Pass");
		try
		{
			using (new ProfilingScope(commandBuffer, _profilingSampler))
			{
				SetupDarKovFogOfWarMask(commandBuffer, _darKovFogOfWar, _maskMaterial);
			}
			context.ExecuteCommandBuffer(commandBuffer);
		}
		finally
		{
			CommandBufferPool.Release(commandBuffer);
		}
	}

	private void EnsureMaskRT(Vector2Int size, CommandBuffer cmd)
	{
		if (!(_maskRT != null) || !(_maskRTSize == size))
		{
			ReleaseMaskRT();
			_maskRTSize = size;
			_maskRT = new RenderTexture(size.x, size.y, 0, RenderTextureFormat.R8)
			{
				name = "_DarKovFOWMask",
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp,
				useMipMap = false,
				autoGenerateMips = false,
				enableRandomWrite = false
			};
			_maskRT.Create();
			_maskRTInitialized = false;
			cmd.SetRenderTarget(_maskRT);
			cmd.ClearRenderTarget(clearDepth: false, clearColor: true, Color.black);
			_maskRTInitialized = true;
		}
	}

	private void SetupDarKovFogOfWarMask(CommandBuffer cmd, DarKovFogOfWar volume, Material mat)
	{
		Vector2Int maskTexSize = volume.maskTexSize;
		EnsureMaskRT(maskTexSize, cmd);
		cmd.SetRenderTarget(_maskRT);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, mat, 0, 0);
		cmd.SetGlobalTexture(DarKovFogOfWarShaderConstants._DarKovFOWMask, _maskRT);
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
	}

	public void Dispose()
	{
		ReleaseMaskRT();
	}

	private void ReleaseMaskRT()
	{
		if (!(_maskRT == null))
		{
			_maskRT.Release();
			CoreUtils.Destroy(_maskRT);
			_maskRT = null;
			_maskRTSize = default;
			_maskRTInitialized = false;
		}
	}
}
