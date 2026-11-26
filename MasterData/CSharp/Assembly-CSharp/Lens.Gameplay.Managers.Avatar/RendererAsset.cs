using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.Avatar;

public class RendererAsset : ScriptableObject
{
	[Tooltip("The name that will be given to the object that this renderer will be added to.")]
	[SerializeField]
	private string _RendererName = "";

	[Tooltip("This is the layer that the renderer object will be set to.")]
	[SerializeField]
	private int _Layer;

	[SerializeField]
	private uint _RendererLayerMask = 1u;

	[SerializeField]
	private int _RendererPriority;

	[SerializeField]
	private bool _UpdateWhenOffscreen;

	[SerializeField]
	private bool _SkinnedMotionVectors = true;

	[SerializeField]
	private MotionVectorGenerationMode _MotionVectors = MotionVectorGenerationMode.Object;

	[SerializeField]
	private bool _DynamicOccluded = true;

	[Header("Lighting")]
	[SerializeField]
	private ShadowCastingMode _CastShadows = ShadowCastingMode.On;

	[SerializeField]
	private bool _ReceiveShadows = true;

	public string RendererName => _RendererName;

	public int Layer => _Layer;

	public uint RendererLayerMask => _RendererLayerMask;

	public int RendererPriority => _RendererPriority;

	public bool UpdateWhenOffscreen => _UpdateWhenOffscreen;

	public bool SkinnedMotionVectors => _SkinnedMotionVectors;

	public MotionVectorGenerationMode MotionVectors => _MotionVectors;

	public bool DynamicOccluded => _DynamicOccluded;

	public ShadowCastingMode CastShadows => _CastShadows;

	public bool ReceiveShadows => _ReceiveShadows;

	public void ApplySettingsToRenderer(SkinnedMeshRenderer smr)
	{
		if (!string.IsNullOrEmpty(RendererName))
		{
			smr.name = RendererName;
		}
		smr.gameObject.layer = _Layer;
		smr.renderingLayerMask = _RendererLayerMask;
		smr.rendererPriority = _RendererPriority;
		smr.updateWhenOffscreen = _UpdateWhenOffscreen;
		smr.skinnedMotionVectors = _SkinnedMotionVectors;
		smr.motionVectorGenerationMode = _MotionVectors;
		smr.allowOcclusionWhenDynamic = _DynamicOccluded;
		smr.shadowCastingMode = _CastShadows;
		smr.receiveShadows = _ReceiveShadows;
	}

	public static void ResetRenderer(SkinnedMeshRenderer renderer)
	{
		renderer.gameObject.layer = 0;
		renderer.renderingLayerMask = 1u;
		renderer.rendererPriority = 0;
		renderer.updateWhenOffscreen = false;
		renderer.skinnedMotionVectors = true;
		renderer.motionVectorGenerationMode = MotionVectorGenerationMode.Object;
		renderer.allowOcclusionWhenDynamic = true;
		renderer.shadowCastingMode = ShadowCastingMode.On;
		renderer.receiveShadows = true;
	}
}
