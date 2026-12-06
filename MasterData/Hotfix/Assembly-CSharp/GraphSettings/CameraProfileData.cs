using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GraphSettings;

public class CameraProfileData : MonoBehaviour
{
	private Camera NOBOLIFIBCB;

	private UniversalAdditionalCameraData JIDFIGIPCIP;

	public void HGPFPFOEHLC(GraphicsProfile PDDLLJNOMBF)
	{
		PCNOFDALPJB();
		NOBOLIFIBCB.allowHDR = PDDLLJNOMBF.EnableCameraHDR.value;
		JIDFIGIPCIP.renderPostProcessing = JIDFIGIPCIP.needAlpha || PDDLLJNOMBF.EnableCameraPostProcessing.value || PDDLLJNOMBF.AntialiasingMode.value != AntialiasingMode.None;
		JIDFIGIPCIP.scriptableRenderer.MultiRenderTarget = PDDLLJNOMBF.MRTOn.value;
		JIDFIGIPCIP.resolutionQuality = PDDLLJNOMBF.ResolutionQuality.value;
		FAACJNEEKPB.LLKEEENDMLO(PDDLLJNOMBF.SfxLod.value);
		JIDFIGIPCIP.enableSGSR = PDDLLJNOMBF.SnapdragonGSR.value;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		universalRenderPipelineAsset.msaaSampleCount = 1;
		JIDFIGIPCIP.antialiasing = PDDLLJNOMBF.AntialiasingMode.value;
		switch (JIDFIGIPCIP.antialiasing)
		{
		case AntialiasingMode.MSAA:
			universalRenderPipelineAsset.msaaSampleCount = (int)PDDLLJNOMBF.MSAAQuality.value;
			if (SystemInfo.graphicsDeviceVendor == "ARM" && PDDLLJNOMBF.MSAAQuality == MSAAQuality.X2)
			{
				universalRenderPipelineAsset.msaaSampleCount = 4;
			}
			break;
		case AntialiasingMode.FastApproximateAntialiasing:
			JIDFIGIPCIP.fxaaQuality = PDDLLJNOMBF.FXAAQuality.value;
			break;
		}
		JIDFIGIPCIP.CloseAdditionalLightShadowForCharacter = false;
		JIDFIGIPCIP.opaqueDepthOnlyEnable = PDDLLJNOMBF.IsLobbyScene.value;
	}

	private void PCNOFDALPJB()
	{
		if (NOBOLIFIBCB == null)
		{
			NOBOLIFIBCB = GetComponent<Camera>();
		}
		if (JIDFIGIPCIP == null)
		{
			JIDFIGIPCIP = GetComponent<UniversalAdditionalCameraData>();
		}
	}

	public CameraProfileData()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
