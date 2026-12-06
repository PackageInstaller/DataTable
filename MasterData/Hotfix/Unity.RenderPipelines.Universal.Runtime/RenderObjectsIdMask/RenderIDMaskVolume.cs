using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderObjectsIdMask;

[Serializable]
[VolumeComponentMenu("GF2/RenderIDMaskVolume")]
public class RenderIDMaskVolume : VolumeComponent
{
	public BoolParameter enabled = new BoolParameter(value: false, overrideState: true);

	public BoolParameter zTestMode = new BoolParameter(value: true, overrideState: true);

	public LayerMaskParameter layerMask = new LayerMaskParameter(-1, overrideState: true);

	public RenderingLayerIDMaskParameter renderingLayerIDMask = new RenderingLayerIDMaskParameter(RenderingLayerIDMask.Nothing, overrideState: true);

	public bool GetEnabled()
	{
		if (enabled.overrideState)
		{
			return enabled.value;
		}
		return false;
	}

	public bool TryGetLayerMask(out LayerMask layerMask)
	{
		layerMask = this.layerMask.value;
		if (this.layerMask.overrideState)
		{
			return (int)layerMask != 0;
		}
		return false;
	}

	public bool TryGetRenderingLayerIDMask(out RenderingLayerIDMask renderingLayerIDMask)
	{
		renderingLayerIDMask = this.renderingLayerIDMask.value;
		if (this.renderingLayerIDMask.overrideState)
		{
			return renderingLayerIDMask != RenderingLayerIDMask.Nothing;
		}
		return false;
	}
}
