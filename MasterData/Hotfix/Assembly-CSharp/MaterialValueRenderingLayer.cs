using UnityEngine;

public class MaterialValueRenderingLayer : MaterialValueBase
{
	public uint value = 1u;

	public MaterialValueRenderingLayer()
	{
		_typeName = "RenderingLayer";
		_tickForMaterial = false;
	}

	public override void Init()
	{
	}

	public override void Tick(Material mat, float time)
	{
	}

	public override void Tick(Renderer renderer, float time)
	{
		if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Init)
		{
			if (!renderer.IsRenderingLayerMaskValid(value))
			{
				renderer.AddRenderingLayerMask(value);
			}
		}
		else if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Running)
		{
			if (!renderer.IsRenderingLayerMaskValid(value))
			{
				renderer.AddRenderingLayerMask(value);
			}
		}
		else if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Term && restore && renderer.IsRenderingLayerMaskValid(value))
		{
			renderer.RemoveRenderingLayerMask(value);
		}
	}

	public override object GetValue(Renderer item)
	{
		return item.IsRenderingLayerMaskValid(value);
	}
}
