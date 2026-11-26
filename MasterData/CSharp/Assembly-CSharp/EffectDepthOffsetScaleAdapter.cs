using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteInEditMode]
public class EffectDepthOffsetScaleAdapter : SubEffectBase
{
	public float depthOffset = -1f;

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	private void Start()
	{
		ApplyDepthOffset();
	}

	protected override void Bind(IModel model)
	{
		ApplyDepthOffset();
	}

	private void ApplyDepthOffset()
	{
		Renderer component = GetComponent<Renderer>();
		if (!(component == null))
		{
			Vector3 lossyScale = transform.lossyScale;
			float num = (lossyScale.x + lossyScale.y + lossyScale.z) / 3f;
			float value = depthOffset * num;
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			component.AZGetPropertyBlock("EffectDepthOffsetScaleAdapter", materialPropertyBlock);
			materialPropertyBlock.SetFloat(MaterialPropId.DepthOffset, value);
			component.AZSetPropertyBlock("EffectDepthOffsetScaleAdapter", materialPropertyBlock);
		}
	}
}
