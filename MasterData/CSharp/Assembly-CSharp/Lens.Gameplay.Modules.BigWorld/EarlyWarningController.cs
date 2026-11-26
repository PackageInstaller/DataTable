using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EarlyWarningController : IClass
{
	public IEffect effect;

	public List<GameObject> outterBaseWarnings;

	public List<GameObject> innerScanWarnings;

	public List<Renderer> outterRenderers;

	public List<Renderer> innerScanRenderers;

	public SkillEarlyWaringBehaviorData.EarlyWaringType warningType;

	public float circleRadius = 1f;

	public float circleInnerRadius;

	public float circleAngle = 360f;

	public bool singleDir;

	public float rectangleHeight = 1f;

	public float rectangleWidth = 1f;

	public float fadeControl;

	public float scanPercent;

	private MaterialPropertyBlock m_props = new MaterialPropertyBlock();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(IEffect effect, EffectWarningHelper effectWarningHelper)
	{
		this.effect = effect;
		if (!(effectWarningHelper == null))
		{
			effectWarningHelper.enabled = false;
			outterBaseWarnings = effectWarningHelper.outterBaseWarnings;
			innerScanWarnings = effectWarningHelper.innerScanWarnings;
			outterRenderers = effectWarningHelper.outterRenderers;
			innerScanRenderers = effectWarningHelper.innerScanRenderers;
		}
	}

	public void SetProps()
	{
		if (effect != null)
		{
			switch (warningType)
			{
			case SkillEarlyWaringBehaviorData.EarlyWaringType.CommonCircle:
				UpdateCircleProps();
				break;
			case SkillEarlyWaringBehaviorData.EarlyWaringType.CommonRectange:
				UpdateRectangleProps();
				break;
			}
			effect.Agent.SetAlpha(fadeControl, EffectConst.Sign.FadeCommon);
		}
	}

	private void UpdateCircleProps()
	{
		float num = circleRadius * 2f;
		effect.transform.localScale = new Vector3(num, effect.transform.localScale.y, num);
		float num2 = Mathf.Lerp(circleInnerRadius, circleRadius, scanPercent);
		float num3 = ((circleRadius == 0f) ? 0f : (num2 / circleRadius));
		foreach (GameObject innerScanWarning in innerScanWarnings)
		{
			innerScanWarning.transform.localScale = new Vector3(num3, innerScanWarning.transform.localScale.y, num3);
		}
		float value = ((circleRadius == 0f) ? 0f : Mathf.Min(circleInnerRadius / circleRadius, 0.999f));
		foreach (Renderer outterRenderer in outterRenderers)
		{
			m_props.SetFloat(MaterialPropId.AngleId, circleAngle);
			m_props.SetFloat(MaterialPropId.InnerScalePercentId, value);
			outterRenderer?.AZSetPropertyBlock("EarlyWarningController", m_props);
		}
		foreach (Renderer innerScanRenderer in innerScanRenderers)
		{
			m_props.SetFloat(MaterialPropId.AngleId, circleAngle);
			m_props.SetFloat(MaterialPropId.InnerScalePercentId, Mathf.Min(circleInnerRadius / num2, 0.999f));
			innerScanRenderer?.AZSetPropertyBlock("EarlyWarningController", m_props);
		}
	}

	private void UpdateRectangleProps()
	{
		effect.transform.localScale = new Vector3(rectangleWidth, effect.transform.localScale.y, rectangleHeight);
		if (!singleDir)
		{
			new Vector3(scanPercent, 1f, scanPercent);
		}
		else
		{
			new Vector3(1f, 1f, scanPercent);
		}
		foreach (GameObject innerScanWarning in innerScanWarnings)
		{
			innerScanWarning.transform.localScale = new Vector3(singleDir ? innerScanWarning.transform.localScale.x : scanPercent, innerScanWarning.transform.localScale.y, scanPercent);
		}
	}

	public void ClearProps()
	{
		if (effect == null)
		{
			return;
		}
		m_props.Clear();
		foreach (Renderer outterRenderer in outterRenderers)
		{
			outterRenderer?.AZSetPropertyBlock("EarlyWarningController", m_props);
		}
		foreach (Renderer innerScanRenderer in innerScanRenderers)
		{
			innerScanRenderer?.AZSetPropertyBlock("EarlyWarningController", m_props);
		}
	}

	public void OnReset()
	{
		effect = null;
		outterBaseWarnings = null;
		innerScanWarnings = null;
		outterRenderers = null;
		innerScanRenderers = null;
	}
}
