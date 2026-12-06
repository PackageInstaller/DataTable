using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GaussianBlurRendererFeature : ScriptableRendererFeature
{
	[Serializable]
	public class GaussianBlurSettings
	{
		public bool isEnabled;

		public GaussianBlurSettings()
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

	private GaussianBlurRenderPass gaussianBlurRenderPass;

	public GaussianBlurSettings settings;

	public override void Create()
	{
		gaussianBlurRenderPass = new GaussianBlurRenderPass(settings);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		PlanarReflectionVolume component = VolumeManager.instance.stack.GetComponent<PlanarReflectionVolume>();
		if (settings.isEnabled && component != null && component.IsActive())
		{
			gaussianBlurRenderPass.Setup(component);
			renderer.EnqueuePass(gaussianBlurRenderPass);
		}
	}
}
