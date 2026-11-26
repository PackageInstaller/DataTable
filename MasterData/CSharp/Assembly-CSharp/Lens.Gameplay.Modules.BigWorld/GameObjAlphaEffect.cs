using System;
using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class GameObjAlphaEffect : ModelEffectItem, IUpdate
{
	private readonly List<Material> m_matCacheList = new List<Material>();

	private float m_fadeTime;

	private float m_startVal;

	private float m_endVal = 1f;

	public override void OnReset()
	{
		ClearMaterialCache();
		base.OnReset();
		m_fadeTime = 0f;
	}

	private void ClearMaterialCache()
	{
		m_matCacheList.Clear();
	}

	public override void Stop(bool runCb)
	{
		base.Stop(runCb);
		foreach (Material matCache in m_matCacheList)
		{
			if (matCache != null)
			{
				EffectUtility.SetFadeClip(matCache, m_endVal, withFadeOn: false);
			}
		}
		ClearMaterialCache();
		if (null != m_go)
		{
			m_go.SetActive(value: false);
		}
		if (runCb)
		{
			m_endCb?.Invoke(sID);
		}
	}

	public override void Init(int sId, GameObject go, float duration, ModelEffectInfo info, Action<int> endCb)
	{
		ClearMaterialCache();
		m_fadeTime = 0f;
		base.Init(sId, go, duration, info, endCb);
		if (null == go)
		{
			isFinish = true;
			return;
		}
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>(includeInactive: true);
		if (componentsInChildren.Length == 0)
		{
			isFinish = true;
			return;
		}
		m_startVal = info.lerpData.startVal;
		m_endVal = info.lerpData.endVal;
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (!renderer)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if ((bool)material)
				{
					m_matCacheList.Add(material);
					EffectUtility.EnableFadeOnKeyword(material, enable: true);
					EffectUtility.SetFadeClip(material, m_startVal, withFadeOn: false);
				}
			}
		}
		go.SetActive(value: true);
	}

	public override bool TryGetProgressValue(out float value)
	{
		float t = ((m_duration > 0f) ? Mathf.Clamp01(m_fadeTime / m_duration) : 1f);
		value = Mathf.Lerp(m_startVal, m_endVal, t);
		return true;
	}

	public override void SetStartValue(float startValue)
	{
		float num = Mathf.Abs(m_endVal - m_startVal);
		m_startVal = startValue;
		float num2 = Mathf.Abs(m_endVal - m_startVal);
		if (num > 0.0001f)
		{
			m_duration *= Mathf.Clamp01(num2 / num);
		}
		m_duration = Mathf.Max(m_duration, 0.01f);
		foreach (Material matCache in m_matCacheList)
		{
			EffectUtility.SetFadeClip(matCache, startValue, withFadeOn: false);
		}
	}

	public override void OnUpdateImp()
	{
		using (new ProfilerScopeName("GameObjAlphaEffect::OnUpdate"))
		{
			if (isFinish || !m_go)
			{
				isFinish = true;
				return;
			}
			if (m_duration < 0.01f)
			{
				isFinish = true;
				return;
			}
			m_fadeTime += Time.deltaTime;
			float num = m_fadeTime / m_duration;
			float value = Mathf.Lerp(m_startVal, m_endVal, num);
			foreach (Material matCache in m_matCacheList)
			{
				if (matCache != null)
				{
					EffectUtility.SetFadeClip(matCache, value, withFadeOn: false);
				}
			}
			if (num >= 1f)
			{
				isFinish = true;
				m_endCb?.Invoke(sID);
			}
		}
	}

	public override void OnLateUpdate()
	{
	}
}
