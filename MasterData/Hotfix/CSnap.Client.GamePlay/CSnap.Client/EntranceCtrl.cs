using System;
using UnityEngine;

namespace CSnap.Client;

public class EntranceCtrl : LerpEffectCtrl
{
	public float[] GlitchIntensity;

	public void Init(Material[] materials, float delayTime, float durationTime, Action<LerpEffectCtrl> beginFunc, Action<EntranceCtrl, float> updateFunc, Action<LerpEffectCtrl> doneFunc, bool autoRelease = true)
	{
		Init(materials, delayTime, durationTime, beginFunc, (LerpEffectCtrl ctrl, float f) =>
		{
			updateFunc?.Invoke((EntranceCtrl)ctrl, f);
		}, doneFunc, autoRelease);
		GlitchIntensity = new float[materials.Length];
		for (int num = 0; num < materials.Length; num++)
		{
			GlitchIntensity[num] = materials[num].GetFloat(ShaderEffectUtils.GlitchIntensityID);
		}
	}

	public override void Reset()
	{
		if (TargetMaterials != null && GlitchIntensity != null)
		{
			for (int i = 0; i < TargetMaterials.Length; i++)
			{
				TargetMaterials[i].SetFloat(ShaderEffectUtils.UVFlowSpeedID, GlitchIntensity[i]);
			}
		}
		GlitchIntensity = null;
		base.Reset();
	}
}
