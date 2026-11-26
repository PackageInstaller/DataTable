using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectRadialBlurControl : MonoBehaviour
{
	private int m_centerShaderId = Shader.PropertyToID("_Center");

	private int m_samplesShaderId = Shader.PropertyToID("_Samples");

	private int m_effectAmountShaderId = Shader.PropertyToID("_EffectAmount");

	private int m_range1ShaderId = Shader.PropertyToID("_Range1");

	private int m_range2ShaderId = Shader.PropertyToID("_Range2");

	private int m_range1FallOffShaderId = Shader.PropertyToID("_Range1FallOff");

	private int m_range2FallOffShaderId = Shader.PropertyToID("_Range2FallOff");

	private int m_maskScaleShaderId = Shader.PropertyToID("_MaskScale");

	public Renderer renderer;

	private MaterialPropertyBlock m_block;

	public float time;

	public float currentTime;

	public Vector3 center;

	public float samples;

	public float effectAmount;

	public float range1;

	public float range2;

	public float range1FallOff;

	public float range2FallOff;

	public float maskScale;

	public IEffect effect;

	public List<float> blurCurve = new List<float>(30);

	public bool free = true;

	private void Start()
	{
	}

	private void Update()
	{
		UpdateRadialBlurParam();
	}

	public void UpdateRadialBlurParam()
	{
		if (!free)
		{
			if (m_block == null)
			{
				m_block = new MaterialPropertyBlock();
			}
			if (currentTime > time)
			{
				Stop();
				return;
			}
			currentTime += Time.deltaTime;
			float value = effectAmount * GetCurrentRate(blurCurve, currentTime, time);
			renderer.AZGetPropertyBlock("EffectRadialBlurControl", m_block);
			m_block.SetVector(m_centerShaderId, center);
			m_block.SetFloat(m_samplesShaderId, samples);
			m_block.SetFloat(m_effectAmountShaderId, value);
			m_block.SetFloat(m_range1ShaderId, range1);
			m_block.SetFloat(m_range2ShaderId, range2);
			m_block.SetFloat(m_range1FallOffShaderId, range1FallOff);
			m_block.SetFloat(m_range2FallOffShaderId, range2FallOff);
			m_block.SetFloat(m_maskScaleShaderId, maskScale);
			renderer.AZSetPropertyBlock("EffectRadialBlurControl", m_block);
		}
	}

	public void UpdateRadialBlurParam(float samp, float amount)
	{
		if (m_block == null)
		{
			m_block = new MaterialPropertyBlock();
		}
		renderer.AZGetPropertyBlock("EffectRadialBlurControl", m_block);
		m_block.SetVector(m_centerShaderId, center);
		samp = Mathf.Max(3f, samp);
		samp = Mathf.Min(15f, samp);
		m_block.SetFloat(m_samplesShaderId, samp);
		amount = Mathf.Max(0f, amount);
		amount = Mathf.Min(2f, amount);
		m_block.SetFloat(m_effectAmountShaderId, amount);
		m_block.SetFloat(m_range1ShaderId, range1);
		m_block.SetFloat(m_range2ShaderId, range2);
		m_block.SetFloat(m_range1FallOffShaderId, range1FallOff);
		m_block.SetFloat(m_range2FallOffShaderId, range2FallOff);
		m_block.SetFloat(m_maskScaleShaderId, maskScale);
		renderer.AZSetPropertyBlock("EffectRadialBlurControl", m_block);
	}

	public void Stop()
	{
		ClearRadialBlurParam();
		free = true;
	}

	private void ClearRadialBlurParam()
	{
		if (m_block != null && !(renderer == null))
		{
			renderer.AZGetPropertyBlock("EffectRadialBlurControl", m_block);
			m_block.SetFloat(m_effectAmountShaderId, 0f);
			renderer.AZSetPropertyBlock("EffectRadialBlurControl", m_block);
		}
	}

	public float GetCurrentRate(List<float> curveList, float currentTime, float totalTime)
	{
		int b = Mathf.RoundToInt(currentTime / totalTime * 29f);
		b = Mathf.Min(curveList.Count - 1, b);
		b = Mathf.Max(0, b);
		return curveList.get_Item(b);
	}

	public void StartRadialBlur(float time)
	{
		ClearRadialBlurParam();
		this.time = time;
		currentTime = 0f;
		free = false;
	}

	private void OnDisable()
	{
		ClearRadialBlurParam();
		free = true;
	}
}
