using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/CrackVolume(碎屏)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("CrackVolume(碎屏)", GameRender.PropertyType.None, 1, null)]
public class CrackVolume : BaseVolume, IPostProcessComponent
{
	public ClampedFloatParameter orthoSize = new ClampedFloatParameter(0.01f, 0.01f, 5f);

	public ClampedFloatParameter widthRatio = new ClampedFloatParameter(0.5f, 0.01f, 1f);

	[IQIGameSign("Sample 开启采样", GameRender.PropertyType.Bool, 1, null)]
	public BoolParameter sample = new BoolParameter(value: true);

	private ShaderTagId shaderTag;

	private RenderTargetHandle crackCache;

	private Matrix4x4 projectionMatrix;

	private FilteringSettings filter;

	private RenderTexture crackInput;

	private const string inputName = "CrackCacheInput";

	public override string Name => CaptureID + GameRender.CrackVolume;

	public override bool IsUberPost()
	{
		return false;
	}

	protected override void OnEnabled()
	{
		crackCache = default;
		crackCache.Init("CrackCacheTemp");
		shaderTag = new ShaderTagId(GameRender.CrackVolume);
		filter = new FilteringSettings(RenderQueueRange.all);
		sample.value = true;
	}

	protected override void OnDisabled()
	{
		GameRender.Instance.ReleaseTemporaryRT(crackInput);
		crackInput = null;
	}

	private DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, ref RenderingData renderingData, SortingCriteria sortingCriteria)
	{
		Camera camera = renderingData.cameraData.camera;
		SortingSettings sortingSettings = new SortingSettings(camera);
		sortingSettings.criteria = sortingCriteria;
		SortingSettings sortingSettings2 = sortingSettings;
		DrawingSettings result = new DrawingSettings(shaderTagId, sortingSettings2);
		result.perObjectData = renderingData.perObjectData;
		result.mainLightIndex = renderingData.lightData.mainLightIndex;
		result.enableDynamicBatching = renderingData.supportsDynamicBatching;
		result.enableInstancing = camera.cameraType != CameraType.Preview;
		return result;
	}

	private void DrawCrackInput(CommandBuffer cmd, RenderTargetIdentifier input, RenderTextureDescriptor desc)
	{
		if (sample.value)
		{
			if (crackInput == null)
			{
				crackInput = GameRender.Instance.GetTemporaryRT(desc.width, desc.height, "CrackCacheInput");
			}
			cmd.Blit(input, crackInput);
			sample.value = false;
		}
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		DrawCrackInput(cmd, context.inputHandle.Identifier(), renderingData.cameraData.cameraTargetDescriptor);
		context.renderer.ExecuteCommandBuffer(cmd);
		cmd.Clear();
		SortingCriteria sortingCriteria = SortingCriteria.CommonTransparent;
		DrawingSettings drawingSettings = CreateDrawingSettings(shaderTag, ref renderingData, sortingCriteria);
		drawingSettings.overrideMaterial = null;
		drawingSettings.overrideMaterialPassIndex = 0;
		Matrix4x4 matrix4x = renderingData.cameraData.GetProjectionMatrix();
		RenderTextureDescriptor simpleCameraTargetDesc = GameRender.GetSimpleCameraTargetDesc(renderingData.cameraData.cameraTargetDescriptor);
		simpleCameraTargetDesc.graphicsFormat = GraphicsFormat.B10G11R11_UFloatPack32;
		int height = (simpleCameraTargetDesc.width = (int)(widthRatio.value * (float)simpleCameraTargetDesc.width));
		simpleCameraTargetDesc.height = height;
		projectionMatrix = Matrix4x4.Ortho(0f - orthoSize.value, orthoSize.value, 0f - orthoSize.value, orthoSize.value, 0f, 100f);
		RenderTargetIdentifier value = context.inputHandle.Identifier();
		int temporaryRT = GameRender.Instance.GetTemporaryRT(cmd, crackCache.id, simpleCameraTargetDesc);
		cmd.SetRenderTarget(crackCache.Identifier());
		cmd.ClearRenderTarget(clearDepth: false, clearColor: true, new Color(0f, 0f, 0f, 0f));
		cmd.SetProjectionMatrix(projectionMatrix);
		cmd.SetGlobalTexture(GameRender.ShaderKeywords.SourceTex, crackInput);
		context.renderer.ExecuteCommandBuffer(cmd);
		context.renderer.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filter);
		cmd.Clear();
		cmd.SetProjectionMatrix(matrix4x);
		context.inputHandle = crackCache;
		context.type = GameRender.ShaderEffectType.BlendMode;
		cmd.SetGlobalTexture(GameRender.ShaderKeywords.SourceTex, value);
		Block.AddValue(GameRender.ShaderKeywords.BlendMode, 10);
		GameRender.RenderingUnit(context);
		GameRender.Instance.ReleaseTemporaryRT(cmd, temporaryRT);
		return true;
	}

	public override void SetBool(string key, bool val)
	{
		sample.value = val;
	}

	public override bool GetBool(string key)
	{
		return sample.value;
	}

	public void PlayCrack()
	{
		sample.value = true;
	}
}
