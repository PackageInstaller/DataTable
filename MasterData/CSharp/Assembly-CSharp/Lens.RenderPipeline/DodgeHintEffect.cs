using System;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

public class DodgeHintEffect : MonoBehaviour
{
	public MeshRendererEffect skinMeshEffect;

	[NonSerialized]
	public Material[] materials;

	public float duration = 1f;

	public int blurIterations = 3;

	public float blurScale = 2f;

	public AnimationCurve blurIntensity = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public AnimationCurve radialScaleCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public float radialBlurScale = 0.5f;

	public int radialBlurIteration = 1;

	[Range(0f, 1f)]
	public float radialBlurRange;

	[Range(0f, 1f)]
	public float radialBlurRangeFallOff;

	public RadialBlur.RadialBlurDir radialBlurDir = RadialBlur.RadialBlurDir.Out;

	public AnimationCurve RedCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public AnimationCurve GreenCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public AnimationCurve BlueCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public AnimationCurve outLineLerpCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	[ColorUsage(true, true)]
	public Color outLineColor;

	public float outLineWidth = 0.5f;

	private MaterialPropertyBlock m_propertyBlock;

	private bool m_triggered;

	private float m_unscaledTime;

	private void OnEnable()
	{
		m_unscaledTime = 0f;
		skinMeshEffect.OnTimeChangeHandler += UpdateEffect;
		m_triggered = false;
		if (m_propertyBlock == null)
		{
			m_propertyBlock = new MaterialPropertyBlock();
		}
		skinMeshEffect.OnFreeHandler += OnFree;
	}

	private void TriggerRadialBlur()
	{
	}

	private void TriggerDimming()
	{
	}

	private void OnFree()
	{
		for (int i = 0; i < skinMeshEffect.sourceSkinnedMeshRenderer.Count; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = skinMeshEffect.sourceSkinnedMeshRenderer.get_Item(i);
			if (!(skinnedMeshRenderer == null) && !(skinnedMeshRenderer.sharedMaterial == null))
			{
				EffectUtility.SetOutlineAnimOutline(skinnedMeshRenderer.sharedMaterial, outLineColor, 0f, outLineWidth);
			}
		}
	}

	private void OnDisable()
	{
		m_unscaledTime = 0f;
		m_triggered = false;
		materials = null;
		skinMeshEffect.OnTimeChangeHandler -= UpdateEffect;
		skinMeshEffect.OnFreeHandler -= OnFree;
	}

	private void Update()
	{
	}

	public void DebugUpdate(float time)
	{
		UpdateEffect(time);
	}

	private void UpdateEffect(float _time)
	{
		if (_time / duration >= 1f)
		{
			return;
		}
		if (!m_triggered)
		{
			m_triggered = true;
			TriggerDimming();
			TriggerRadialBlur();
		}
		m_unscaledTime += Time.unscaledDeltaTime;
		for (int i = 0; i < skinMeshEffect.sourceSkinnedMeshRenderer.Count; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = skinMeshEffect.sourceSkinnedMeshRenderer.get_Item(i);
			if (!(skinnedMeshRenderer == null) && !(skinnedMeshRenderer.sharedMaterial == null))
			{
				EffectUtility.SetOutlineAnimOutline(skinnedMeshRenderer.sharedMaterial, outLineColor, outLineLerpCurve.Evaluate(m_unscaledTime / duration), outLineWidth);
			}
		}
	}
}
