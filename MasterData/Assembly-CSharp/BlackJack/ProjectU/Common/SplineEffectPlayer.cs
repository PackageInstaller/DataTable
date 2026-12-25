using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class SplineEffectPlayer : MonoBehaviour
{
	private int _0024PYA;

	private int _0024qYA;

	public List<SplineEffectData> m_splineEffectDatas = new List<SplineEffectData>();

	private int _0024QYA;

	private Action _0024rYA;

	public List<UIEffectData> OnStartUIEffect = new List<UIEffectData>();

	public List<UIEffectData> OnEndUIEffect = new List<UIEffectData>();

	private void Awake()
	{
	}

	private void _0024Vqb()
	{
		if (Screen.width != _0024PYA || Screen.height != _0024qYA)
		{
			_0024wqb();
			_0024PYA = Screen.width;
			_0024qYA = Screen.height;
		}
	}

	private void _0024wqb()
	{
		foreach (SplineEffectData splineEffectData in m_splineEffectDatas)
		{
			splineEffectData.m_catmullRomSpline._0024Tqb();
		}
	}

	public void _0024Wqb(Action p1 = null, bool p2 = false)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (p2)
		{
			_0024wqb();
		}
		else
		{
			_0024Vqb();
		}
		_0024QYA = 0;
		_0024rYA = p1;
		if (!gameObject.activeInHierarchy)
		{
			if (_0024rYA != null)
			{
				Action action = _0024rYA;
				_0024rYA = null;
				action();
			}
			return;
		}
		foreach (SplineEffectData splineEffectData in m_splineEffectDatas)
		{
			if (splineEffectData != null)
			{
				StartCoroutine(_0024xqb(splineEffectData));
			}
		}
	}

	private IEnumerator _0024xqb(SplineEffectData p1)
	{
		if (p1.m_catmullRomSpline == null || p1.m_catmullRomSpline.controlPoints == null || p1.m_catmullRomSpline.controlPoints.Length == 0)
		{
			_0024Xqb();
			yield break;
		}
		if (p1.m_effectPrefab == null || Mathf.Approximately(p1.m_speed, 0f))
		{
			_0024Xqb();
			yield break;
		}
		if (p1.m_delayTime > 0f)
		{
			yield return new WaitForSeconds(p1.m_delayTime);
		}
		foreach (UIEffectData item in OnStartUIEffect)
		{
			item?._0024Uqb();
		}
		if (p1.m_objectPool == null)
		{
			p1.m_objectPool = new GameObjectPoolIns();
			Transform transform = base.transform.Find("SplineEffectPool");
			if (transform == null)
			{
				GameObject gameObject = new GameObject("SplineEffectPool");
				gameObject.transform.parent = base.transform;
				gameObject.transform.localScale = Vector3.one;
				transform = gameObject.transform;
			}
			p1.m_objectPool.Setup(p1.m_effectPrefab, transform.gameObject);
		}
		CatmullRomCurve.CatmullRomPoint[] splinePoints = p1.m_catmullRomSpline.m_catmullRomCurve.splinePoints;
		GameObject gameObject2 = p1.m_objectPool.Allocate(out var _);
		gameObject2.transform.position = splinePoints[0].position;
		yield return null;
		int num = splinePoints.Length - 1;
		int num2 = 0;
		float num3 = 0f;
		int p3 = 0;
		float p4 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		float duration = p1.m_duration;
		while (num2 < num && num5 < duration)
		{
			float t = num3 / Vector3.Distance(splinePoints[num2].position, splinePoints[num2 + 1].position);
			if (p1.m_changeForwardDirection)
			{
				gameObject2.transform.forward = Vector3.Lerp(splinePoints[num2].tangent, splinePoints[num2 + 1].tangent, t);
			}
			gameObject2.transform.position = Vector3.Lerp(splinePoints[num2].position, splinePoints[num2 + 1].position, t);
			float num6 = Mathf.Clamp01(p1.m_speedCurve.Evaluate(num5 / duration));
			float num7 = p1.m_catmullRomSpline.m_catmullRomCurve.TotalDistance * num6;
			num5 += Time.deltaTime;
			float num8 = num7 - num4;
			p1.m_catmullRomSpline.m_catmullRomCurve._0024pqb(num2, num3, num8, out p3, out p4);
			num2 = p3;
			num3 = p4;
			num4 += num8;
			yield return null;
		}
		p1.m_objectPool.Return(gameObject2);
		foreach (UIEffectData item2 in OnEndUIEffect)
		{
			item2?._0024Uqb();
		}
		_0024Xqb();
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
		if (_0024rYA != null)
		{
			Action action = _0024rYA;
			_0024rYA = null;
			action();
		}
	}

	private void _0024Xqb()
	{
		_0024QYA++;
		if (_0024QYA >= m_splineEffectDatas.Count && _0024rYA != null)
		{
			Action action = _0024rYA;
			_0024rYA = null;
			action();
		}
	}
}
