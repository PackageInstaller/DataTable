using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SparseShadowTree;

public class DualShadowMapRendererFeature : ScriptableRendererFeature
{
	public LayerMask opaqueLayerMask;

	public float shadowResolution = 4096f;

	public float depthBias = 1f;

	public float normalBias = 1f;

	public Material overrideMaterial;

	private KHEODGOBDML _renderPass;

	private GFMBOHIONIH _combinePass;

	private void OnDisable()
	{
		_combinePass?.BHAEOCEKPLG();
	}

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer PIKMELFJMGI, ref RenderingData GJCEDKMLBNI)
	{
	}
}
