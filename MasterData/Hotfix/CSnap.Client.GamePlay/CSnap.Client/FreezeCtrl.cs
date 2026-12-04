using System;
using UnityEngine;

namespace CSnap.Client;

public class FreezeCtrl : LerpEffectCtrl
{
	public Vector2[] OriginUVFlow;

	public void Init(Material[] materials, float delayTime, float durationTime, Action<LerpEffectCtrl> beginFunc, Action<FreezeCtrl, float> updateFunc, Action<LerpEffectCtrl> doneFunc, bool autoRelease = true)
	{
		Init(materials, delayTime, durationTime, beginFunc, (LerpEffectCtrl ctrl, float f) =>
		{
			updateFunc?.Invoke((FreezeCtrl)ctrl, f);
		}, doneFunc, autoRelease);
		OriginUVFlow = new Vector2[materials.Length];
		for (int num = 0; num < materials.Length; num++)
		{
			if (materials[num].shader.name.Contains("enemy"))
			{
				OriginUVFlow[num] = materials[num].GetVector(ShaderEffectUtils.UVFlowSpeedID);
			}
		}
	}

	public override void Reset()
	{
		if (TargetMaterials != null && OriginUVFlow != null)
		{
			for (int i = 0; i < TargetMaterials.Length; i++)
			{
				if (TargetMaterials[i].shader.name.Contains("enemy"))
				{
					TargetMaterials[i].SetVector(ShaderEffectUtils.UVFlowSpeedID, OriginUVFlow[i]);
				}
			}
		}
		OriginUVFlow = null;
		base.Reset();
	}
}
