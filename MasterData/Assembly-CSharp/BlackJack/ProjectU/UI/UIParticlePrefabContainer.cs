using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UIParticlePrefabContainer : PrefabResourceContainer
{
	public bool m_playOnAwake = true;

	public float m_playDuration;

	private bool m_isPlaying;

	private GameObject m_particleObj;

	private List<ParticleSystem> m_particleSystem = new List<ParticleSystem>();

	private Dictionary<string, bool> m_fxAlphaEnableDic = new Dictionary<string, bool>();

	private Dictionary<string, List<float>> m_fxAlphaValueDic = new Dictionary<string, List<float>>();

	private void OnEnable()
	{
		if (m_playOnAwake)
		{
			Play();
		}
	}

	public void Play()
	{
		if (null != m_particleObj)
		{
			PlayInternal();
		}
		else if (AssetList.Count > 0)
		{
			StartCoroutine(GetAssetAsync(AssetList.get_Item(0).Name, OnLoadEnd).GetEnumerator());
		}
		if (m_playDuration > float.Epsilon)
		{
			StartCoroutine(PlayDurationCoroutine());
		}
	}

	public void Hide()
	{
		m_isPlaying = false;
		m_particleObj.SetActiveSafely(p2: false);
	}

	public void SetFxAlphaValue(float p1)
	{
		foreach (ParticleSystem item in m_particleSystem)
		{
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = item.colorOverLifetime;
			colorOverLifetime.enabled = true;
			ParticleSystem.MinMaxGradient color = colorOverLifetime.color;
			GradientAlphaKey[] alphaKeys = color.gradient.alphaKeys;
			for (int i = 0; i < alphaKeys.Length; i++)
			{
				float valueSafely = m_fxAlphaValueDic.get_Item(item.transform.name).GetValueSafely(i, 0f);
				alphaKeys[i].alpha = Mathf.Clamp(p1, 0f, valueSafely);
			}
			color.gradient.alphaKeys = alphaKeys;
			colorOverLifetime.color = color;
			if (Math.Abs(p1 - 1f) < float.Epsilon)
			{
				colorOverLifetime.enabled = m_fxAlphaEnableDic.get_Item(item.gameObject.transform.name);
			}
		}
	}

	private void OnLoadEnd(UnityEngine.Object p1)
	{
		GameObject gameObject = p1 as GameObject;
		if (null == gameObject)
		{
			return;
		}
		m_particleObj = GameObjectUtility.CreateObject(gameObject, transform);
		m_fxAlphaValueDic.Clear();
		m_fxAlphaEnableDic.Clear();
		ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>();
		m_particleSystem.AddRange(componentsInChildren);
		ParticleSystem[] array = componentsInChildren;
		foreach (ParticleSystem particleSystem in array)
		{
			m_fxAlphaValueDic.set_Item(particleSystem.gameObject.transform.name, new List<float>());
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
			m_fxAlphaEnableDic.set_Item(particleSystem.gameObject.transform.name, colorOverLifetime.enabled);
			GradientAlphaKey[] alphaKeys = colorOverLifetime.color.gradient.alphaKeys;
			for (int j = 0; j < alphaKeys.Length; j++)
			{
				GradientAlphaKey gradientAlphaKey = alphaKeys[j];
				m_fxAlphaValueDic.get_Item(particleSystem.gameObject.transform.name).Add(gradientAlphaKey.alpha);
			}
		}
		PlayInternal();
	}

	private void PlayInternal()
	{
		if (!(null == m_particleObj) && !m_isPlaying)
		{
			m_isPlaying = true;
			m_particleObj.SetActive(value: false);
			m_particleObj.SetActive(value: true);
		}
	}

	private IEnumerator PlayDurationCoroutine()
	{
		yield return new WaitForSeconds(m_playDuration);
		Hide();
	}
}
