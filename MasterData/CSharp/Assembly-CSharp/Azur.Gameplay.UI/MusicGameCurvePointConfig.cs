using System;
using UnityEngine;

namespace Azur.Gameplay.UI;

[Serializable]
public class MusicGameCurvePointConfig
{
	public RectTransform pointRect;

	[Tooltip("PosY会在这个范围内规律偏移")]
	public Vector2 verticalVary;

	[Tooltip("半周期时间, 单位秒")]
	public float cycleTime;

	[Tooltip("开始飘动时的时间, 单位秒")]
	public float startFromCycleTime;

	public AnimationCurve curve;

	private float m_OneOverCycleTime;

	private float m_VerticalVaryRange;

	private bool m_IsFixedPoint;

	public float timer { get; private set; }

	public Vector2 pos { get; private set; }

	public void InitPos()
	{
		pos = new Vector2(pointRect.localPosition.x, pointRect.localPosition.y);
		if (Mathf.Approximately(verticalVary.x, verticalVary.y))
		{
			m_IsFixedPoint = true;
			return;
		}
		m_OneOverCycleTime = 1f / cycleTime;
		timer = startFromCycleTime;
		if (verticalVary.x > verticalVary.y)
		{
			verticalVary = new Vector2(verticalVary.y, verticalVary.x);
		}
		m_VerticalVaryRange = verticalVary.y - verticalVary.x;
		UpdatePos();
	}

	public void Update(float dt)
	{
		if (!m_IsFixedPoint)
		{
			timer += dt;
			UpdatePos();
		}
	}

	public void UpdatePos()
	{
		float t = timer * m_OneOverCycleTime;
		t = Mathf.PingPong(t, 1f);
		float y = curve.Evaluate(t) * m_VerticalVaryRange + verticalVary.x;
		pos = new Vector2(pos.x, y);
	}
}
