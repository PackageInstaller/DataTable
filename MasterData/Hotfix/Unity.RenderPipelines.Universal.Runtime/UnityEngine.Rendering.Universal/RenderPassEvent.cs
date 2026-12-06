using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal;

[MovedFrom("UnityEngine.Rendering.LWRP")]
public enum RenderPassEvent
{
	BeforeRendering = 0,
	BeforeRenderingShadows = 50,
	AfterRenderingShadows = 100,
	BeforeRenderingPrepasses = 150,
	AfterRenderingPrePasses = 200,
	BeforeRenderingOpaques = 250,
	AfterRenderingOpaques = 300,
	BeforeRenderingSkybox = 350,
	AfterRenderingSkybox = 400,
	CopyDepth = 410,
	BeforeRenderingOpaquePostProcessing = 420,
	AfterRenderingOpaquePostProcessing = 430,
	CopyColor = 440,
	BeforeRenderingTransparents = 450,
	AfterRenderingTransparents = 500,
	BeforeRenderingPostProcessing = 550,
	AfterRenderingPostProcessing = 600,
	AfterRendering = 1000
}
