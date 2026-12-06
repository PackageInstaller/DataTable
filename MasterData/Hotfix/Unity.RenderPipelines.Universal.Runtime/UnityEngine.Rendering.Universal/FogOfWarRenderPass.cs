namespace UnityEngine.Rendering.Universal;

public class FogOfWarRenderPass : ScriptableRenderPass
{
	public class FogOfWarShaderConstants
	{
		public static readonly int _FOWBlurOffset = Shader.PropertyToID("_Offset");

		public static readonly int _FOWFogColor = Shader.PropertyToID("_FOWFogColor");

		public static readonly int _FOWExploredFogFactor = Shader.PropertyToID("_FOWExploredFogFactor");

		public static readonly int _FOWMapParams = Shader.PropertyToID("_FOWMapParams");

		public static readonly int _FOWMaskTex = Shader.PropertyToID("_FOWMaskTex");

		public static readonly int _FOWFullMapMaskTex = Shader.PropertyToID("_FOWFullMapMaskTex");

		public static readonly int _FOWTex = Shader.PropertyToID("_FOWTex");

		public static readonly int _MiniMapTempRT = Shader.PropertyToID("_MiniMapTempRT");

		public static readonly int _MainTex_ScaleOffset = Shader.PropertyToID("_MainTex_ScaleOffset");

		public static int[] _FOWBlurTexTemp;

		public static int[] _FOWFullMapBlurTexTemp;

		public const int MAX_FOW_BLUR_ITERATION = 8;

		public FogOfWarShaderConstants()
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

	private const string profilerTag = "Fog Of War Render Pass";

	private ProfilingSampler profilingSampler = ProfilingSampler.Get(URPProfileId.FogOfWar);

	private Material material;

	private FogOfWar m_FogOfWar;

	private RenderTargetHandle _colorRT;

	private RenderTargetHandle _depthRT;

	public FogOfWarRenderPass(RenderPassEvent renderPassEvent, Material material)
	{
		base.renderPassEvent = renderPassEvent;
		this.material = material;
	}

	public void Setup(in RenderTargetHandle colorSource, in RenderTargetHandle depthSource)
	{
		_colorRT = colorSource;
		_depthRT = depthSource;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Fog Of War Render Pass");
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		VolumeStack stack = VolumeManager.instance.stack;
		m_FogOfWar = stack.GetComponent<FogOfWar>();
		CameraData cameraData = renderingData.cameraData;
		if (m_FogOfWar.IsActive() && !cameraData.isSceneViewCamera)
		{
			using (new ProfilingScope(commandBuffer, profilingSampler))
			{
				SetupFogOfWar(commandBuffer);
			}
		}
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	private void SetupFogOfWar(CommandBuffer cmd)
	{
		Material material = this.material;
		bool renderSceneFogOfWar = m_FogOfWar.renderSceneFogOfWar;
		if ((m_FogOfWar.fowMaskTexture != null) & renderSceneFogOfWar)
		{
			material.SetColor(FogOfWarShaderConstants._FOWFogColor, m_FogOfWar.fogColor);
			material.SetVector(FogOfWarShaderConstants._FOWMapParams, m_FogOfWar.mapParams);
			cmd.SetRenderTarget(_colorRT.Identifier(), _depthRT.Identifier());
			cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, material, 0, 0);
		}
	}

	public static void InitMaskTex()
	{
		FogOfWarShaderConstants._FOWBlurTexTemp = new int[8];
		for (int i = 0; i < 8; i++)
		{
			FogOfWarShaderConstants._FOWBlurTexTemp[i] = Shader.PropertyToID("_BlurTemp" + i);
		}
		FogOfWarShaderConstants._FOWFullMapBlurTexTemp = new int[8];
		for (int j = 0; j < 8; j++)
		{
			FogOfWarShaderConstants._FOWFullMapBlurTexTemp[j] = Shader.PropertyToID("_FullMapBlurTemp" + j);
		}
	}

	public static void SetupFogOfWarMask(CommandBuffer cmd, FogOfWar fogOfWarVolume, Material fogOfWarMat)
	{
		if (fogOfWarVolume.fowMaskTexture == null)
		{
			return;
		}
		bool renderMiniMapFogOfWar = fogOfWarVolume.renderMiniMapFogOfWar;
		Texture2D fowMaskTexture = fogOfWarVolume.fowMaskTexture;
		int width = fowMaskTexture.width * 2;
		int height = fowMaskTexture.height * 2;
		fogOfWarMat.SetColor(FogOfWarShaderConstants._FOWFogColor, fogOfWarVolume.fogColor);
		fogOfWarMat.SetFloat(FogOfWarShaderConstants._FOWExploredFogFactor, fogOfWarVolume.exploredFogFactor);
		if (fowMaskTexture != null)
		{
			cmd.GetTemporaryRT(FogOfWarShaderConstants._FOWMaskTex, width, height, 0, FilterMode.Bilinear);
			fogOfWarMat.SetFloat(FogOfWarShaderConstants._FOWBlurOffset, fogOfWarVolume.blurOffset);
			cmd.Blit(fowMaskTexture, FogOfWarShaderConstants._FOWMaskTex, fogOfWarMat, 1);
			int num = FogOfWarShaderConstants._FOWMaskTex;
			for (int i = 0; i <= fogOfWarVolume.blurIteration; i++)
			{
				cmd.GetTemporaryRT(FogOfWarShaderConstants._FOWBlurTexTemp[i], width, height, 0, FilterMode.Bilinear);
				cmd.Blit(num, FogOfWarShaderConstants._FOWBlurTexTemp[i], fogOfWarMat, 1);
				cmd.ReleaseTemporaryRT(num);
				num = FogOfWarShaderConstants._FOWBlurTexTemp[i];
			}
			if ((fogOfWarMat != null) & renderMiniMapFogOfWar)
			{
				Vector2 vector = new Vector2(fowMaskTexture.width, fowMaskTexture.height);
				Vector2 vector2 = fogOfWarVolume.miniMapMaskTextureSize / vector;
				Vector2 vector3 = (vector - fogOfWarVolume.miniMapMaskTextureSize) / 2f / vector;
				cmd.GetTemporaryRT(FogOfWarShaderConstants._MiniMapTempRT, fowMaskTexture.width, fowMaskTexture.height, 0);
				cmd.Blit(num, FogOfWarShaderConstants._MiniMapTempRT, fogOfWarMat, 2);
				fogOfWarMat.SetVector(FogOfWarShaderConstants._MainTex_ScaleOffset, new Vector4(vector2.x, vector2.y, vector3.x, vector3.y));
				cmd.Blit(FogOfWarShaderConstants._MiniMapTempRT, fogOfWarVolume.miniMapRTId, fogOfWarMat, 3);
			}
			cmd.SetGlobalTexture(FogOfWarShaderConstants._FOWTex, num);
			cmd.ReleaseTemporaryRT(FogOfWarShaderConstants._FOWBlurTexTemp[fogOfWarVolume.blurIteration]);
		}
		if (!fogOfWarVolume.needRenderFullMap)
		{
			return;
		}
		Texture2D fowFullMaskTexture = fogOfWarVolume.fowFullMaskTexture;
		int width2 = fowFullMaskTexture.width;
		int height2 = fowFullMaskTexture.height;
		if (fowFullMaskTexture != null)
		{
			cmd.GetTemporaryRT(FogOfWarShaderConstants._FOWFullMapMaskTex, width2, height2, 0);
			fogOfWarMat.SetFloat(FogOfWarShaderConstants._FOWBlurOffset, fogOfWarVolume.blurOffset);
			cmd.Blit(fowFullMaskTexture, FogOfWarShaderConstants._FOWFullMapMaskTex, fogOfWarMat, 1);
			int num2 = FogOfWarShaderConstants._FOWFullMapMaskTex;
			for (int j = 0; j <= fogOfWarVolume.blurIteration; j++)
			{
				cmd.GetTemporaryRT(FogOfWarShaderConstants._FOWFullMapBlurTexTemp[j], width2, height2, 0);
				cmd.Blit(num2, FogOfWarShaderConstants._FOWFullMapBlurTexTemp[j], fogOfWarMat, 1);
				cmd.ReleaseTemporaryRT(num2);
				num2 = FogOfWarShaderConstants._FOWFullMapBlurTexTemp[j];
			}
			if (fogOfWarMat != null)
			{
				fogOfWarVolume.needRenderFullMap = false;
				cmd.Blit(num2, fogOfWarVolume.fullMapRTId, fogOfWarMat, 2);
			}
			cmd.ReleaseTemporaryRT(num2);
		}
	}
}
