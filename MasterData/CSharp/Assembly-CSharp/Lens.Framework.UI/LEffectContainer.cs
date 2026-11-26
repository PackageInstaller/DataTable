using System;
using System.Collections;
using Lens.Framework.UI.CoroutineTween;
using Lens.Framework.UI.Events;
using UnityEngine;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LEffectContainer", 10)]
public class LEffectContainer : LPrefabContainer
{
	[Serializable]
	public class EffectEndEvent : UnityEvent2
	{
	}

	public Transform moveTarget;

	public AnimationCurve moveCurve;

	public float effectTime = -1f;

	[SerializeField]
	private EffectEndEvent m_onEnd = new EffectEndEvent();

	private YTweenRunner<YAnimationCurveTween> scaleTweenRunner;

	private Vector3 m_moveDirection;

	private Vector3 m_crossDirection;

	private float m_speed;

	public EffectEndEvent onEnd
	{
		get
		{
			return m_onEnd;
		}
		set
		{
			m_onEnd = value;
		}
	}

	protected override void OnLoadedPrefab()
	{
		base.OnLoadedPrefab();
		if (effectTime <= 0f)
		{
			effectTime = GetParticleTime(transform);
		}
		if (effectTime <= 0f)
		{
			effectTime = moveCurve.length;
		}
		if ((bool)moveTarget)
		{
			DoTween(effectTime);
		}
		StartCoroutine(EWait(effectTime, m_onEnd.Invoke));
	}

	private void Awake()
	{
		scaleTweenRunner = new YTweenRunner<YAnimationCurveTween>();
		scaleTweenRunner.Init(this);
	}

	private void DoTween(float time)
	{
		m_moveDirection = Vector3.Normalize(moveTarget.position - transform.position);
		m_crossDirection = Vector3.Normalize(Vector3.Cross(m_moveDirection, Vector3.back));
		m_speed = Vector3.Distance(moveTarget.position, transform.position) / effectTime;
		YAnimationCurveTween info = default;
		info.AddOnChangedCallback(SetMove);
		info.animationCurve = moveCurve;
		info.duration = time;
		scaleTweenRunner.StartTween(info);
	}

	private void SetMove(float f)
	{
		if (moveTarget != null)
		{
			prefab.transform.position += m_moveDirection * Time.deltaTime * m_speed + m_crossDirection * f;
		}
	}

	private float GetParticleTime(Transform trans)
	{
		ParticleSystem[] componentsInChildren = trans.GetComponentsInChildren<ParticleSystem>();
		float num = -1f;
		ParticleSystem[] array = componentsInChildren;
		foreach (ParticleSystem particleSystem in array)
		{
			if (particleSystem.emission.enabled && !particleSystem.main.loop)
			{
				float num2 = 0f;
				num2 = ((!(particleSystem.emission.rateOverTimeMultiplier <= 0f)) ? (particleSystem.main.startDelayMultiplier + Mathf.Max(particleSystem.main.duration, particleSystem.main.startLifetimeMultiplier)) : (particleSystem.main.startDelayMultiplier + particleSystem.main.startLifetimeMultiplier));
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	private IEnumerator EWait(float time, Action callback)
	{
		float t = Time.time;
		while (!(Time.time - t >= time))
		{
			yield return null;
		}
		prefab.gameObject.SetActive(value: false);
		callback();
	}
}
