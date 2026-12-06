using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PBKGOLONOFB
{
	public PBKGOLONOFB()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static ScriptableRendererFeature NHLNEPBMCFC(string LOFOELMBDBM)
	{
		foreach (ScriptableRendererFeature rendererFeature in (GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset).scriptableRenderer.rendererFeatures)
		{
			if (rendererFeature.name == LOFOELMBDBM)
			{
				return rendererFeature;
			}
		}
		return null;
	}
}
