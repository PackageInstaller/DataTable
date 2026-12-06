using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Render Gacha Transparent After DOF")]
public sealed class RenderGachaTransparentAfterDOF : VolumeComponent, IPostProcessComponent
{
	public BoolParameter enabled = new BoolParameter(value: false);

	public ClampedIntParameter stencilReference = new ClampedIntParameter(8, 0, 15);

	public LayerMaskParameter mainSceneLayerMask = new LayerMaskParameter(-1);

	public CompareFunctionParameter mainSceneStencilComp = new CompareFunctionParameter(CompareFunction.NotEqual);

	public LayerMaskParameter cctvSceneLayerMask = new LayerMaskParameter(0);

	public CompareFunctionParameter cctvSceneStencilComp = new CompareFunctionParameter(CompareFunction.Equal);

	public bool IsActive()
	{
		if (active)
		{
			return enabled.value;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
