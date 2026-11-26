using System.Collections.Generic;
using Lens.Framework.Avatar;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteInEditMode]
public class EffectWarningHelper : MonoBehaviour
{
	public enum WarningType
	{
		Rectangle,
		SingleDirectionRectangle,
		Sector
	}

	[Header("Renderer")]
	public List<GameObject> outterBaseWarnings;

	public List<GameObject> innerScanWarnings;

	public List<Renderer> outterRenderers = new List<Renderer>();

	public List<Renderer> innerScanRenderers = new List<Renderer>();

	[Header("Debug")]
	public bool isTimeline;

	[Header("Debug")]
	public bool isDebug;

	public WarningType warningType = WarningType.Sector;

	[Min(0f)]
	public float warningScale = 1f;

	[Min(0f)]
	public float innerScale;

	[Range(0f, 360f)]
	public float angle = 360f;

	[Range(0f, 1f)]
	public float innerScanPercent;

	[Range(0f, 1f)]
	public float fadeControl = 1f;

	private MaterialPropertyBlock props;

	private int m_InnerScalePercent = Shader.PropertyToID("_InnerScalePercent");

	private int m_Angle = Shader.PropertyToID("_Angle");

	private void OnEnable()
	{
		if (props == null)
		{
			props = new MaterialPropertyBlock();
		}
		if (Application.isPlaying)
		{
			isDebug = false;
		}
	}

	private void OnDisable()
	{
		ClearProps();
		props = null;
		isDebug = false;
	}

	private void Update()
	{
		SetProps(isDebug || isTimeline);
		if (TryGetComponent<IEffect>(out var component))
		{
			component.Agent.SetAlpha(fadeControl, EffectConst.Sign.FadeCommon);
		}
	}

	private void SetProps(bool _isDebug = true)
	{
		if (!_isDebug)
		{
			ClearProps();
			return;
		}
		if (warningType == WarningType.Sector)
		{
			float num = warningScale * 2f;
			transform.localScale = new Vector3(num, transform.localScale.y, num);
			float num2 = Mathf.Lerp(innerScale, warningScale, innerScanPercent);
			float num3 = num2 / warningScale;
			foreach (GameObject innerScanWarning in innerScanWarnings)
			{
				innerScanWarning.transform.localScale = new Vector3(num3, innerScanWarning.transform.localScale.y, num3);
			}
			float value = Mathf.Min(innerScale / warningScale, 0.999f);
			foreach (Renderer outterRenderer in outterRenderers)
			{
				props.SetFloat(m_Angle, angle);
				props.SetFloat(m_InnerScalePercent, value);
				outterRenderer?.AZSetPropertyBlock("EffectWarningHelper", props);
			}
			{
				foreach (Renderer innerScanRenderer in innerScanRenderers)
				{
					props.SetFloat(m_Angle, angle);
					props.SetFloat(m_InnerScalePercent, Mathf.Min(innerScale / num2, 0.999f));
					innerScanRenderer?.AZSetPropertyBlock("EffectWarningHelper", props);
				}
				return;
			}
		}
		if (warningType == WarningType.Rectangle)
		{
			transform.localScale = new Vector3(warningScale, transform.localScale.y, warningScale);
			{
				foreach (GameObject innerScanWarning2 in innerScanWarnings)
				{
					innerScanWarning2.transform.localScale = new Vector3(innerScanPercent, innerScanWarning2.transform.localScale.y, innerScanPercent);
				}
				return;
			}
		}
		transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, warningScale);
		foreach (GameObject innerScanWarning3 in innerScanWarnings)
		{
			innerScanWarning3.transform.localScale = new Vector3(innerScanWarning3.transform.localScale.x, innerScanWarning3.transform.localScale.y, innerScanPercent);
		}
	}

	private void ClearProps()
	{
		props.Clear();
		foreach (Renderer outterRenderer in outterRenderers)
		{
			if (!(outterRenderer == null))
			{
				outterRenderer.AZSetPropertyBlock("EffectWarningHelper", props);
			}
		}
		foreach (Renderer innerScanRenderer in innerScanRenderers)
		{
			if (!(innerScanRenderer == null))
			{
				innerScanRenderer.AZSetPropertyBlock("EffectWarningHelper", props);
			}
		}
	}

	private void AutoSetupButton()
	{
		CollectRenderers();
	}

	private void ClearLists()
	{
		outterRenderers.Clear();
		innerScanRenderers.Clear();
	}

	private void CollectRenderers()
	{
		ClearLists();
		foreach (GameObject outterBaseWarning in outterBaseWarnings)
		{
			Renderer component = outterBaseWarning.GetComponent<Renderer>();
			if (!outterRenderers.Contains(component) && component != null)
			{
				outterRenderers.Add(component);
			}
			Renderer[] componentsInChildren = outterBaseWarning.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				if (!outterRenderers.Contains(renderer) && renderer != null)
				{
					outterRenderers.Add(renderer);
				}
			}
		}
		foreach (GameObject innerScanWarning in innerScanWarnings)
		{
			Renderer component2 = innerScanWarning.GetComponent<Renderer>();
			if (!innerScanRenderers.Contains(component2) && component2 != null)
			{
				innerScanRenderers.Add(component2);
			}
			Renderer[] componentsInChildren = innerScanWarning.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer2 in componentsInChildren)
			{
				if (!innerScanRenderers.Contains(renderer2) && renderer2 != null)
				{
					innerScanRenderers.Add(renderer2);
				}
			}
		}
	}
}
