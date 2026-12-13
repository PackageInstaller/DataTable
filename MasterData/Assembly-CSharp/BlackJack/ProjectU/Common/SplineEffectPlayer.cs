using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class SplineEffectPlayer : MonoBehaviour
{
	private int _0024bWA;

	private int _0024BWA;

	public List<SplineEffectData> m_splineEffectDatas = new List<SplineEffectData>();

	private int _0024cWA;

	private Action _0024CWA;

	public List<UIEffectData> OnStartUIEffect = new List<UIEffectData>();

	public List<UIEffectData> OnEndUIEffect = new List<UIEffectData>();

	private void Awake()
	{
	}

	private void _0024KPb()
	{
		if (Screen.width != _0024bWA || Screen.height != _0024BWA)
		{
			_0024lPb();
			_0024bWA = Screen.width;
			_0024BWA = Screen.height;
		}
	}

	private void _0024lPb()
	{
		foreach (SplineEffectData splineEffectData in m_splineEffectDatas)
		{
			splineEffectData.m_catmullRomSpline._0024IPb();
		}
	}

	public void _0024LPb(Action _1 = null, bool _1 = false)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (_1)
		{
			_0024lPb();
		}
		else
		{
			_0024KPb();
		}
		_0024cWA = 0;
		_0024CWA = _1;
		if (!gameObject.activeInHierarchy)
		{
			if (_0024CWA != null)
			{
				Action action = _0024CWA;
				_0024CWA = null;
				action();
			}
			return;
		}
		foreach (SplineEffectData splineEffectData in m_splineEffectDatas)
		{
			if (splineEffectData != null)
			{
				StartCoroutine(_0024mPb(splineEffectData));
			}
		}
	}

	private IEnumerator _0024mPb(SplineEffectData _1)
	{
		if (_1.m_catmullRomSpline == null || _1.m_catmullRomSpline.controlPoints == null || _1.m_catmullRomSpline.controlPoints.Length == 0)
		{
			_0024MPb();
			yield break;
		}
		if (_1.m_effectPrefab == null || Mathf.Approximately(_1.m_speed, 0f))
		{
			_0024MPb();
			yield break;
		}
		if (_1.m_delayTime > 0f)
		{
			yield return new WaitForSeconds(_1.m_delayTime);
		}
		foreach (UIEffectData item in OnStartUIEffect)
		{
			item?._0024JPb();
		}
		if (_1.m_objectPool == null)
		{
			_1.m_objectPool = new GameObjectPoolIns();
			Transform transform = base.transform.Find("SplineEffectPool");
			if (transform == null)
			{
				GameObject gameObject = new GameObject("SplineEffectPool");
				gameObject.transform.parent = base.transform;
				gameObject.transform.localScale = Vector3.one;
				transform = gameObject.transform;
			}
			_1.m_objectPool.Setup(_1.m_effectPrefab, transform.gameObject);
		}
		CatmullRomCurve.CatmullRomPoint[] splinePoints = _1.m_catmullRomSpline.m_catmullRomCurve.splinePoints;
		GameObject gameObject2 = _1.m_objectPool.Allocate(out var _);
		gameObject2.transform.position = splinePoints[0].position;
		yield return null;
		int num = splinePoints.Length - 1;
		int num2 = 0;
		float num3 = 0f;
		int _3 = 0;
		float _4 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		float duration = _1.m_duration;
		while (num2 < num && num5 < duration)
		{
			float t = num3 / Vector3.Distance(splinePoints[num2].position, splinePoints[num2 + 1].position);
			if (_1.m_changeForwardDirection)
			{
				gameObject2.transform.forward = Vector3.Lerp(splinePoints[num2].tangent, splinePoints[num2 + 1].tangent, t);
			}
			gameObject2.transform.position = Vector3.Lerp(splinePoints[num2].position, splinePoints[num2 + 1].position, t);
			float num6 = Mathf.Clamp01(_1.m_speedCurve.Evaluate(num5 / duration));
			float num7 = _1.m_catmullRomSpline.m_catmullRomCurve.TotalDistance * num6;
			num5 += Time.deltaTime;
			float num8 = num7 - num4;
			_1.m_catmullRomSpline.m_catmullRomCurve._0024ePb(num2, num3, num8, out _3, out _4);
			num2 = _3;
			num3 = _4;
			num4 += num8;
			yield return null;
		}
		_1.m_objectPool.Return(gameObject2);
		foreach (UIEffectData item2 in OnEndUIEffect)
		{
			item2?._0024JPb();
		}
		_0024MPb();
	}

	private void OnDisable()
	{
		StopAllCoroutines();
		foreach (SplineEffectData splineEffectData in m_splineEffectDatas)
		{
			if (splineEffectData != null && splineEffectData.m_objectPool != null)
			{
				splineEffectData.m_objectPool.Deactive();
			}
		}
		if (_0024CWA != null)
		{
			Action action = _0024CWA;
			_0024CWA = null;
			action();
		}
	}

	private void _0024MPb()
	{
		_0024cWA++;
		if (_0024cWA >= m_splineEffectDatas.Count && _0024CWA != null)
		{
			Action action = _0024CWA;
			_0024CWA = null;
			action();
		}
	}
}
