using System;
using UnityEngine;
using UnityEngine.Rendering.Azur;

[Serializable]
public class VTFeedbackFeature : ScriptableRendererFeature
{
	[Header("Feedback配置")]
	public Material feedbackMaterial;

	public Shader downsampleShader;

	public RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingOpaques;

	private FeedbackRenderPass _feedbackPass;

	public override void Create()
	{
		if (!(feedbackMaterial == null))
		{
			_feedbackPass = new FeedbackRenderPass(feedbackMaterial, downsampleShader);
			_feedbackPass.renderPassEvent = renderPassEvent;
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (_feedbackPass != null && feedbackMaterial != null)
		{
			renderer.EnqueuePass(_feedbackPass);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && _feedbackPass != null)
		{
			_feedbackPass.Dispose();
			_feedbackPass = null;
		}
	}
}
