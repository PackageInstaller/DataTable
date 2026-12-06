namespace UnityEngine.Rendering.Universal;

public class DepthScanRenderPass : ScriptableRenderPass
{
	private class DepthScanShaderConstants
	{
		public static readonly string S_SCAN_FROM_CAMEAR = "SCAN_FROM_CAMERA";

		public static readonly string S_SCAN_FALLOFF = "SCAN_FALLOFF";

		public static readonly string S_DRAW_OUT_OF_RANGE = "DRAW_OUT_OF_RANGE";

		public static readonly int I_Intensity = Shader.PropertyToID("_Intensity");

		public static readonly int I_Distance = Shader.PropertyToID("_Distance");

		public static readonly int I_ScanStartPos = Shader.PropertyToID("_ScanStartPos");

		public static readonly int I_ScanPeriod = Shader.PropertyToID("_ScanPeriod");

		public static readonly int I_BaseColor = Shader.PropertyToID("_BaseColor");

		public static readonly int I_EdgeColor = Shader.PropertyToID("_EdgeColor");

		public static readonly int I_WaveFrontColor = Shader.PropertyToID("_WaveFrontColor");

		public static readonly int I_OutOfRangeColor = Shader.PropertyToID("_OutOfRangeColor");

		public static readonly int I_WaveFrontRange = Shader.PropertyToID("_WaveFrontRange");

		public static readonly int I_InvBaseRange = Shader.PropertyToID("_InvBaseRange");

		public static readonly int I_HeightFalloffRange = Shader.PropertyToID("_HeightFalloffRange");

		public static readonly int I_EdgeFalloffRange = Shader.PropertyToID("_EdgeFalloffRange");

		public static readonly int I_OutterFalloffRange = Shader.PropertyToID("_OutterFalloffRange");

		public static readonly int I_InnerFalloffRange = Shader.PropertyToID("_InnerFalloffRange");

		public static readonly int I_EdgeIntensity = Shader.PropertyToID("_EdgeIntensity");

		public static readonly int I_WaveFrontIntensity = Shader.PropertyToID("_WaveFrontIntensity");

		public static readonly int I_PatternIntensity = Shader.PropertyToID("_PatternIntensity");

		public static readonly int I_FresnelIntensity = Shader.PropertyToID("_FresnelIntensity");

		public static readonly int I_PatternTexture = Shader.PropertyToID("_PatternTexture");

		public static readonly int I_PatternTexture_ST = Shader.PropertyToID("_PatternTexture_ST");

		public static readonly int I_PatternMaskTexture = Shader.PropertyToID("_PatternMaskTexture");

		public static readonly int I_PatternMaskTexture_ST = Shader.PropertyToID("_PatternMaskTexture_ST");

		public static readonly int I_PatternMaskTextureOffset = Shader.PropertyToID("_PatternMaskTextureOffset");

		public static readonly int I_PatternMaskTextureIntensity = Shader.PropertyToID("_PatternMaskTextureIntensity");

		public static readonly int I_EdgeMaskTexture = Shader.PropertyToID("_EdgeMaskTexture");

		public static readonly int I_EdgeMaskTexture_ST = Shader.PropertyToID("_EdgeMaskTexture_ST");

		public static readonly int I_EdgeMaskTextureOffset = Shader.PropertyToID("_EdgeMaskTextureOffset");

		public static readonly int I_EdgeMaskTextureIntensity = Shader.PropertyToID("_EdgeMaskTextureIntensity");

		public static readonly int I_TextureSize = Shader.PropertyToID("_TextureSize");

		public DepthScanShaderConstants()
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

	private const string profilerTag = "Depth Scan Render Pass";

	private ProfilingSampler depthScanSampler = ProfilingSampler.Get(URPProfileId.DepthScan);

	private DepthScanManager depthScan;

	private Material material;

	private Vector2Int textureSize;

	public DepthScanRenderPass(RenderPassEvent renderPassEvent, Material material)
	{
		base.renderPassEvent = renderPassEvent;
		this.material = material;
	}

	public void Setup(DepthScanManager depthScan)
	{
		this.depthScan = depthScan;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		textureSize = new Vector2Int(cameraTextureDescriptor.width, cameraTextureDescriptor.height);
	}

	private void DoDepthScan(CommandBuffer cmd)
	{
		if (depthScan.scanFromCamera)
		{
			material.EnableKeyword(DepthScanShaderConstants.S_SCAN_FROM_CAMEAR);
		}
		else
		{
			material.DisableKeyword(DepthScanShaderConstants.S_SCAN_FROM_CAMEAR);
		}
		if (depthScan.scanFalloff)
		{
			material.EnableKeyword(DepthScanShaderConstants.S_SCAN_FALLOFF);
		}
		else
		{
			material.DisableKeyword(DepthScanShaderConstants.S_SCAN_FALLOFF);
		}
		if (depthScan.drawOutOfRange)
		{
			material.EnableKeyword(DepthScanShaderConstants.S_DRAW_OUT_OF_RANGE);
		}
		else
		{
			material.DisableKeyword(DepthScanShaderConstants.S_DRAW_OUT_OF_RANGE);
		}
		DepthScanConfigData data = depthScan.data;
		material.SetFloat(DepthScanShaderConstants.I_Intensity, depthScan.intensity);
		material.SetFloat(DepthScanShaderConstants.I_Distance, depthScan.distance);
		material.SetVector(DepthScanShaderConstants.I_ScanStartPos, depthScan.scanStartPos);
		material.SetFloat(DepthScanShaderConstants.I_ScanPeriod, depthScan.scanPeriod);
		material.SetColor(DepthScanShaderConstants.I_BaseColor, data.baseColor);
		material.SetColor(DepthScanShaderConstants.I_EdgeColor, data.edgeColor);
		material.SetColor(DepthScanShaderConstants.I_WaveFrontColor, data.waveFrontColor);
		material.SetColor(DepthScanShaderConstants.I_OutOfRangeColor, data.outOfRangeColor);
		material.SetFloat(DepthScanShaderConstants.I_WaveFrontRange, data.waveFrontRange);
		material.SetFloat(DepthScanShaderConstants.I_InvBaseRange, data.invBaseRange);
		material.SetVector(DepthScanShaderConstants.I_HeightFalloffRange, data.heightFalloffRange);
		material.SetVector(DepthScanShaderConstants.I_EdgeFalloffRange, data.edgeFalloffRange);
		material.SetVector(DepthScanShaderConstants.I_OutterFalloffRange, data.outterFalloffRange);
		material.SetVector(DepthScanShaderConstants.I_InnerFalloffRange, data.innerFalloffRange);
		material.SetFloat(DepthScanShaderConstants.I_EdgeIntensity, data.edgeIntensity);
		material.SetFloat(DepthScanShaderConstants.I_WaveFrontIntensity, data.waveFrontIntensity);
		material.SetFloat(DepthScanShaderConstants.I_PatternIntensity, data.patternIntensity);
		material.SetFloat(DepthScanShaderConstants.I_FresnelIntensity, data.fresnelIntensity);
		material.SetTexture(DepthScanShaderConstants.I_PatternTexture, data.patternTexture_R);
		material.SetVector(DepthScanShaderConstants.I_PatternTexture_ST, data.patternTextureST);
		material.SetTexture(DepthScanShaderConstants.I_PatternMaskTexture, data.patternMaskTexture_R);
		material.SetVector(DepthScanShaderConstants.I_PatternMaskTexture_ST, data.patternMaskTextureST);
		material.SetVector(DepthScanShaderConstants.I_PatternMaskTextureOffset, data.patternMaskTextureOffset);
		material.SetFloat(DepthScanShaderConstants.I_PatternMaskTextureIntensity, data.patternMaskTextureIntensity);
		material.SetTexture(DepthScanShaderConstants.I_EdgeMaskTexture, data.edgeMaskTexture_R);
		material.SetVector(DepthScanShaderConstants.I_EdgeMaskTexture_ST, data.edgeMaskTextureST);
		material.SetVector(DepthScanShaderConstants.I_EdgeMaskTextureOffset, data.edgeMaskTextureOffset);
		material.SetFloat(DepthScanShaderConstants.I_EdgeMaskTextureIntensity, data.edgeMaskTextureIntensity);
		material.SetVector(DepthScanShaderConstants.I_TextureSize, new Vector4(textureSize.x, textureSize.y, 1f / (float)textureSize.x, 1f / (float)textureSize.y));
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, material, 0, 0);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Depth Scan Render Pass");
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		using (new ProfilingScope(commandBuffer, depthScanSampler))
		{
			DoDepthScan(commandBuffer);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}
}
