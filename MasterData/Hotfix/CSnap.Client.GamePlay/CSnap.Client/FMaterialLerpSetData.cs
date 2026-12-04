using UnityEngine;

namespace CSnap.Client;

public struct FMaterialLerpSetData(FShaderEffectHandle inHandle, Material[] inMaterials, EffectType inEffectType, bool inCreateImmediately, float inDelayTime, float inSwitchDurationTime, bool inAutoRelease = true, AnimationCurve inAnimationCurve = null)
{
	public Material[] materials = inMaterials;

	public EffectType effectType = inEffectType;

	public float delayTime = inDelayTime;

	public float switchDurationTime = inSwitchDurationTime;

	public bool autoRelease = inAutoRelease;

	public bool createImmediately = inCreateImmediately;

	public FShaderEffectHandle handle = inHandle;

	public AnimationCurve animationCurve = inAnimationCurve;
}
