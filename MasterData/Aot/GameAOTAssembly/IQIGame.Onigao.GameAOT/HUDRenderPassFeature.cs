using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Onigao.GameAOT;

public class HUDRenderPassFeature : ScriptableRendererFeature
{
	private class CustomRenderPass : ScriptableRenderPass
	{
		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (GetCmdBuffer != null)
			{
				CommandBuffer commandBuffer = GetCmdBuffer();
				if (commandBuffer != null && commandBuffer.sizeInBytes > 0)
				{
					context.ExecuteCommandBuffer(commandBuffer);
				}
			}
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
		}
	}

	public static Func<Camera> GetHUDMainCamera;

	public static Func<CommandBuffer> GetCmdBuffer;

	private CustomRenderPass m_ScriptablePass;

	public override void Create()
	{
		m_ScriptablePass = new CustomRenderPass();
		m_ScriptablePass.renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (GetHUDMainCamera != null && !(renderingData.cameraData.camera != GetHUDMainCamera()))
		{
			renderer.EnqueuePass(m_ScriptablePass);
		}
	}
}
