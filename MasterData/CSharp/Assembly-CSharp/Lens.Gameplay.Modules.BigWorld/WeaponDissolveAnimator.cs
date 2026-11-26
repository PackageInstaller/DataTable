using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponDissolveAnimator : MonoBehaviour
{
	[Serializable]
	[SerializeField]
	public enum WeaponAnimationKeyEventType
	{
		None,
		PlayDissolveEffect,
		ShowWeapon,
		HideWeapon
	}

	[Serializable]
	[SerializeField]
	public struct WeaponAnimationKeyEvent
	{
		public int frame;

		public WeaponAnimationKeyEventType keyEventType;
	}

	[Serializable]
	[SerializeField]
	public class WeaponDissolveAnimationInfo
	{
		public int frameCount = 30;

		public AnimationCurve textureDissolveValueCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public AnimationCurve uvDissolveValueCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		public AnimationCurve diffuseColorAlphaCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		public AnimationCurve emissionIntensityCurve = AnimationCurve.Linear(0f, 3f, 1f, 5f);

		public List<WeaponAnimationKeyEvent> events = new List<WeaponAnimationKeyEvent>();
	}

	[HideInInspector]
	public int currentAnimationType;

	[HideInInspector]
	public int currentFrame = -1;

	private float m_playTime;

	private float m_totalTime;

	public Action onShowWeapon;

	public Action onHideWeapon;

	public Action onPlayDissolveEffect;

	public Action onAnimationFinish;

	[SerializeField]
	public WeaponDissolveAnimationInfo weaponAppearAnimation;

	[SerializeField]
	public WeaponDissolveAnimationInfo weaponDisAppearAnimation;

	private WeaponDissolveAnimationInfo m_currentWeaponAnimation;

	[HideInInspector]
	public float frameRate => TimeManager.fixedDeltaTime;

	[HideInInspector]
	public bool isPlaying { get; private set; }

	public float TextureDissolveValue { get; private set; }

	public float UvDissolveValue { get; private set; }

	public float DiffuseColorAlpha { get; private set; }

	public float EmissionIntensity { get; private set; }

	public void SetTextureDissolveValue(float _Var)
	{
		TextureDissolveValue = _Var;
	}

	public void SetUvDissolveValue(float _uvDissolveValue)
	{
		UvDissolveValue = _uvDissolveValue;
	}

	public void SetDiffuseColorAlpha(float _DiffuseColorAlpha)
	{
		DiffuseColorAlpha = _DiffuseColorAlpha;
	}

	public void SetEmissionIntensity(float _EmissionIntensity)
	{
		EmissionIntensity = _EmissionIntensity;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (isPlaying)
		{
			UpdateAnimation(Time.deltaTime);
		}
	}

	private void UpdateAnimation(float dt)
	{
		m_playTime += dt;
		int num = Mathf.CeilToInt(m_playTime / frameRate);
		if (num <= currentFrame)
		{
			return;
		}
		currentFrame = num;
		Evaluate(m_playTime);
		for (int i = 0; i < m_currentWeaponAnimation.events.Count; i++)
		{
			if (m_currentWeaponAnimation.events.get_Item(i).frame == currentFrame)
			{
				TriggerKeyEvent(m_currentWeaponAnimation.events.get_Item(i).keyEventType);
			}
		}
		if (currentFrame > m_currentWeaponAnimation.frameCount)
		{
			isPlaying = false;
			m_playTime = 0f;
			onAnimationFinish?.Invoke();
			m_currentWeaponAnimation = null;
		}
	}

	public void Evaluate(float time)
	{
		float a = time / m_totalTime;
		a = Mathf.Min(a, 1f);
		SetUvDissolveValue(m_currentWeaponAnimation.uvDissolveValueCurve.Evaluate(a));
		SetEmissionIntensity(m_currentWeaponAnimation.emissionIntensityCurve.Evaluate(a));
		SetDiffuseColorAlpha(m_currentWeaponAnimation.diffuseColorAlphaCurve.Evaluate(a));
		SetTextureDissolveValue(m_currentWeaponAnimation.textureDissolveValueCurve.Evaluate(a));
	}

	private void TriggerKeyEvent(WeaponAnimationKeyEventType type)
	{
		switch (type)
		{
		case WeaponAnimationKeyEventType.HideWeapon:
			onHideWeapon?.Invoke();
			break;
		case WeaponAnimationKeyEventType.ShowWeapon:
			onShowWeapon?.Invoke();
			break;
		case WeaponAnimationKeyEventType.PlayDissolveEffect:
			onPlayDissolveEffect?.Invoke();
			break;
		}
	}

	public void Play(int index)
	{
		m_currentWeaponAnimation = null;
		if (index == 0)
		{
			m_currentWeaponAnimation = weaponAppearAnimation;
		}
		else
		{
			m_currentWeaponAnimation = weaponDisAppearAnimation;
		}
		currentAnimationType = index;
		isPlaying = true;
		m_playTime = 0f;
		m_totalTime = (float)m_currentWeaponAnimation.frameCount * frameRate;
		currentFrame = -1;
		UpdateAnimation(0f);
	}

	public void Play(int index, float factor)
	{
		m_currentWeaponAnimation = null;
		if (index == 0)
		{
			m_currentWeaponAnimation = weaponAppearAnimation;
		}
		else
		{
			m_currentWeaponAnimation = weaponDisAppearAnimation;
		}
		currentAnimationType = index;
		isPlaying = true;
		m_totalTime = (float)m_currentWeaponAnimation.frameCount * frameRate;
		m_playTime = m_totalTime * factor;
		currentFrame = -1;
		UpdateAnimation(0f);
		if (!(factor >= 1f))
		{
			return;
		}
		for (int i = 0; i < m_currentWeaponAnimation.frameCount; i++)
		{
			for (int j = 0; j < m_currentWeaponAnimation.events.Count; j++)
			{
				if (m_currentWeaponAnimation.events.get_Item(j).frame == i)
				{
					TriggerKeyEvent(m_currentWeaponAnimation.events.get_Item(j).keyEventType);
				}
			}
		}
	}

	public void Stop()
	{
		isPlaying = false;
	}
}
