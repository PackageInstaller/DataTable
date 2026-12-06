using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnityEngine.Experimental.Rendering.Universal;

public class DarkTarkovFadeObjectsRenderPass : RenderObjectsPass
{
	private static readonly int _EnableAlphaFadeEffectPropId = Shader.PropertyToID("_EnableAlphaFadeEffect");

	public DarkTarkovFadeObjectsRenderPass(string profilerTag, RenderPassEvent renderPassEvent, string[] shaderTags, RenderQueueType renderQueueType, int layerMask, RenderObjects.CustomCameraSettings cameraSettings, string cullCameraName)
		: base(profilerTag, renderPassEvent, shaderTags, renderQueueType, layerMask, cameraSettings, cullCameraName)
	{
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		base.Configure(cmd, cameraTextureDescriptor);
		cmd.SetGlobalFloat(_EnableAlphaFadeEffectPropId, 1f);
	}

	public override void BeforeExecuteCommandBuffer(CommandBuffer cmd)
	{
		base.BeforeExecuteCommandBuffer(cmd);
		cmd.SetGlobalFloat(_EnableAlphaFadeEffectPropId, 0f);
	}
}
