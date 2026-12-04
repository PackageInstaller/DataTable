using System;
using UnityEngine;

namespace CSnap.Client;

public class FresnelCtrl : LerpEffectCtrl
{
	private Color[] OriginFresnelColor;

	private float[] OriginFresnelPower;

	private float[] OriginFresnelIntensity;

	private float[] OriginFresnelWidth;

	public void Init(Material[] materials, float delayTime, float durationTime, Action<LerpEffectCtrl> beginFunc, Action<FreezeCtrl, float> updateFunc, Action<LerpEffectCtrl> doneFunc, bool autoRelease = true)
	{
		Init(materials, delayTime, durationTime, beginFunc, (LerpEffectCtrl ctrl, float f) =>
		{
			updateFunc?.Invoke((FreezeCtrl)ctrl, f);
		}, doneFunc, autoRelease);
		OriginFresnelColor = new Color[materials.Length];
		OriginFresnelPower = new float[materials.Length];
		OriginFresnelIntensity = new float[materials.Length];
		OriginFresnelWidth = new float[materials.Length];
		for (int num = 0; num < materials.Length; num++)
		{
			OriginFresnelColor[num] = materials[num].GetColor(ShaderEffectUtils.FresnelColorID);
			OriginFresnelPower[num] = materials[num].GetFloat(ShaderEffectUtils.FresnelPowerID);
			OriginFresnelIntensity[num] = materials[num].GetFloat(ShaderEffectUtils.FresnelIntensityID);
			OriginFresnelWidth[num] = materials[num].GetFloat(ShaderEffectUtils.FresnelWidthID);
		}
	}

	public override void Reset()
	{
		if (TargetMaterials != null && OriginFresnelColor != null && OriginFresnelPower != null && OriginFresnelIntensity != null && OriginFresnelWidth != null)
		{
			for (int i = 0; i < TargetMaterials.Length; i++)
			{
				TargetMaterials[i].SetColor(ShaderEffectUtils.FresnelColorID, OriginFresnelColor[i]);
				TargetMaterials[i].SetFloat(ShaderEffectUtils.FresnelPowerID, OriginFresnelPower[i]);
				TargetMaterials[i].SetFloat(ShaderEffectUtils.FresnelIntensityID, OriginFresnelIntensity[i]);
				TargetMaterials[i].SetFloat(ShaderEffectUtils.FresnelWidthID, OriginFresnelWidth[i]);
			}
		}
		OriginFresnelColor = null;
		OriginFresnelPower = null;
		OriginFresnelIntensity = null;
		OriginFresnelWidth = null;
		base.Reset();
	}
}
