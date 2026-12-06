using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal.Internal;

public class StreakRenderPass : ScriptableRenderPass
{
	internal const int k_MaxPyramidSize = 16;

	internal static readonly int _HighTexture = Shader.PropertyToID("_HighTexture");

	internal static readonly int _InputTexture = Shader.PropertyToID("_InputTexture");

	internal static readonly int _SourceTexture = Shader.PropertyToID("_SourceTexture");

	internal static readonly int _Threshold = Shader.PropertyToID("_Threshold");

	internal static readonly int _Stretch = Shader.PropertyToID("_Stretch");

	internal static readonly int _Intensity = Shader.PropertyToID("_Intensity");

	internal static readonly int _Color = Shader.PropertyToID("_Color");

	internal static readonly string k_RenderStreakTag = "Render Streak Pass";

	internal static int[] pyramidDowns;

	internal static int[] pyramidUps;

	public Streak Settings;

	public Material Material;

	public StreakRenderPass()
	{
		pyramidDowns = new int[16];
		pyramidUps = new int[16];
		for (int i = 0; i < 16; i++)
		{
			pyramidDowns[i] = Shader.PropertyToID("_ColorPyramidDowns_" + i);
			pyramidUps[i] = Shader.PropertyToID("_ColorPyramidUps_" + i);
		}
	}

	public void Setup(Streak settings, Material material)
	{
		Settings = settings;
		Material = material;
	}

	internal void Render(CommandBuffer cmd, RenderTargetIdentifier source, RenderTextureDescriptor sourceDescriptor)
	{
		GraphicsFormat graphicsFormat = GraphicsFormat.B10G11R11_UFloatPack32;
		RenderTextureDescriptor desc = sourceDescriptor;
		desc.depthBufferBits = 0;
		desc.msaaSamples = 1;
		cmd.GetTemporaryRT(_InputTexture, desc);
		int num = sourceDescriptor.width;
		int height = sourceDescriptor.height >> 1;
		desc.graphicsFormat = graphicsFormat;
		int i;
		for (i = 0; i < 16; i++)
		{
			if (num <= 4)
			{
				break;
			}
			desc.width = num;
			desc.height = height;
			cmd.GetTemporaryRT(pyramidDowns[i], desc, FilterMode.Bilinear);
			cmd.GetTemporaryRT(pyramidUps[i], desc, FilterMode.Bilinear);
			num >>= 1;
		}
		int num2 = i;
		Material.SetFloat(_Threshold, Settings.threshold.value);
		Material.SetFloat(_Stretch, Settings.stretch.value);
		Material.SetFloat(_Intensity, Settings.intensity.value);
		Material.SetColor(_Color, Settings.tint.value);
		cmd.SetGlobalTexture(_SourceTexture, source);
		cmd.Blit(source, pyramidDowns[0], Material, 0);
		for (i = 0; i + 1 < num2; i++)
		{
			cmd.SetGlobalTexture(_SourceTexture, pyramidDowns[i]);
			cmd.Blit(pyramidDowns[i], pyramidDowns[i + 1], Material, 1);
		}
		int num3 = pyramidDowns[i + 1];
		while (i >= 0)
		{
			cmd.SetGlobalTexture(_HighTexture, num3);
			cmd.SetGlobalTexture(_SourceTexture, pyramidDowns[i]);
			cmd.Blit(pyramidDowns[i], pyramidUps[i], Material, 2);
			num3 = pyramidUps[i];
			i--;
		}
		cmd.SetGlobalTexture(_SourceTexture, source);
		cmd.Blit(source, _InputTexture);
		cmd.SetGlobalTexture(_SourceTexture, pyramidUps[0]);
		cmd.Blit(pyramidUps[0], source, Material, 3);
		for (i = 0; i < num2; i++)
		{
			cmd.ReleaseTemporaryRT(pyramidDowns[i]);
			cmd.ReleaseTemporaryRT(pyramidUps[i]);
		}
		cmd.ReleaseTemporaryRT(_InputTexture);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (renderer is ForwardRenderer forwardRenderer && !(Settings == null) && !(Material == null))
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get(k_RenderStreakTag);
			commandBuffer.Clear();
			Render(commandBuffer, forwardRenderer.activeCameraColorAttachment.Identifier(), renderingData.cameraData.cameraTargetDescriptor);
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
			commandBuffer.Clear();
		}
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
	}
}
