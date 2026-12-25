using System;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class SplineEffectData
{
	public CatmullRomSpline m_catmullRomSpline;

	public GameObject m_effectPrefab;

	[Range(1f, 1000f)]
	public float m_speed;

	[Range(0.1f, 100f)]
	public float m_duration;

	public AnimationCurve m_speedCurve;

	public bool m_changeForwardDirection;

	public float m_delayTime;

	public GameObjectPoolIns m_objectPool;
}
