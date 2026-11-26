using System.Collections.Generic;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteAlways]
public class RendererEffectAnim : MonoBehaviour
{
	public enum EffectType
	{
		Fade,
		Dissolve
	}

	public Animation anim;

	public List<Renderer> renderers;

	public EffectType effectType;

	public float fParam;

	public int priority;

	public bool triggerInEnable;

	private float m_prefParam;

	private int m_step;

	public void OnEnable()
	{
		if (!Application.isPlaying && !anim)
		{
			anim = GetComponent<Animation>();
		}
		m_prefParam = fParam;
		if (triggerInEnable)
		{
			Update();
		}
	}

	public void Update()
	{
		if (Mathf.Approximately(m_prefParam, fParam))
		{
			return;
		}
		if ((bool)anim)
		{
			if (anim.isPlaying)
			{
				m_step = 1;
			}
			else if (m_step == 1)
			{
				m_step = 2;
				CancelEffect();
			}
		}
		if (m_step != 2)
		{
			SetEffect();
		}
	}

	public void OnDestroy()
	{
		CancelEffect();
	}

	public void SetEffect()
	{
		m_prefParam = fParam;
		foreach (Renderer renderer in renderers)
		{
			if ((bool)renderer)
			{
				SetEffect(renderer, fParam);
			}
		}
	}

	public void CancelEffect()
	{
		foreach (Renderer renderer in renderers)
		{
			if ((bool)renderer)
			{
				CancelEffect(renderer);
			}
		}
	}

	private void SetEffect(Renderer r, float val)
	{
		switch (effectType)
		{
		case EffectType.Fade:
			r.AZSetFade(val, ERenderLayer.KAnim, priority);
			break;
		case EffectType.Dissolve:
			r.AZSetDissolve(val, ERenderLayer.KAnim, priority);
			break;
		}
	}

	private void CancelEffect(Renderer r)
	{
		switch (effectType)
		{
		case EffectType.Fade:
			r.AZCancelFade(ERenderLayer.KAnim);
			break;
		case EffectType.Dissolve:
			r.AZCancelDissolve(ERenderLayer.KAnim);
			break;
		}
	}
}
