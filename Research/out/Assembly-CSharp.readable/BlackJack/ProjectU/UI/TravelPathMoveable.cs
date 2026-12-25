using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace BlackJack.ProjectU.UI;

public class TravelPathMoveable : MonoBehaviour
{
	[SerializeField]
	public TravelPathMoveableData m_data;

	private float m_startAtNormalized;

	private int m_startP = 1;

	private float m_pieceProgress;

	private float m_allDis;

	private List<Vector2> m_points;

	private IEnumerator m_coroutine;

	private Action m_onPlayBegin;

	private Action m_onPlayEnd;

	public UILineRenderer Path => m_data.Path;

	public float Duration => m_data.Duration;

	public float DurationStartAt => m_data.DurationStartAt;

	public bool IsForward => m_data.IsForward;

	public void Play(TravelPathMoveableData p1, Action p2 = null, Action p3 = null)
	{
		m_data = p1;
		m_onPlayBegin = p2;
		m_onPlayEnd = p3;
		Stop();
		m_coroutine = Go();
		StartCoroutine(m_coroutine);
	}

	public void Stop()
	{
		if (m_coroutine != null)
		{
			StopCoroutine(m_coroutine);
		}
		m_coroutine = null;
	}

	private void CalculateAllDistance()
	{
		m_allDis = 0f;
		for (int i = 1; i < m_points.Count; i++)
		{
			if (m_points.IsIndexValid(i) && m_points.IsIndexValid(i - 1))
			{
				m_allDis += Vector2.Distance(m_points.get_Item(i - 1), m_points.get_Item(i));
			}
		}
	}

	public IEnumerator Go()
	{
		if (Path == null || Path.DrawingPoints.Count == 0)
		{
			yield return new WaitUntil(() => Path != null && Path.DrawingPoints.Count > 0);
		}
		if (m_points == null)
		{
			m_points = new List<Vector2>();
		}
		else
		{
			m_points.Clear();
		}
		m_points.AddRange(Path.DrawingPoints);
		CalculateAllDistance();
		InvokeOnPlayBegin();
		m_startAtNormalized = DurationStartAt / Duration;
		if (m_startAtNormalized >= 1f)
		{
			SetToEndPos();
			InvokeOnPlayEnd();
			yield break;
		}
		if (IsForward)
		{
			m_startP = 1;
			float num = 0f;
			for (int num2 = 1; num2 < m_points.Count; num2++)
			{
				if (m_points.IsIndexValid(num2) && m_points.IsIndexValid(num2 - 1))
				{
					Vector2 a = m_points.get_Item(num2 - 1);
					Vector2 b = m_points.get_Item(num2);
					float num3 = Duration * Vector2.Distance(a, b) / m_allDis;
					num += num3;
					float num4 = num - num3;
					float num5 = num;
					float num6 = num4 / Duration;
					float num7 = num5 / Duration;
					if (m_startAtNormalized >= num6 && m_startAtNormalized < num7)
					{
						m_startP = num2;
						m_pieceProgress = (DurationStartAt - num4) / (num5 - num4);
						break;
					}
				}
			}
			for (int i = m_startP; i < m_points.Count; i++)
			{
				if (m_points.IsIndexValid(i) && m_points.IsIndexValid(i - 1))
				{
					Vector2 begin = m_points.get_Item(i - 1);
					Vector2 end = m_points.get_Item(i);
					float dur = Duration * Vector2.Distance(begin, end) / m_allDis;
					transform.localPosition = Vector2.Lerp(begin, end, m_pieceProgress);
					while (m_pieceProgress < 1f)
					{
						m_pieceProgress += Time.unscaledDeltaTime / dur;
						transform.localPosition = Vector2.Lerp(begin, end, m_pieceProgress);
						yield return null;
					}
					m_pieceProgress = 0f;
				}
			}
			SetToEndPos();
			InvokeOnPlayEnd();
			yield break;
		}
		m_startP = m_points.Count - 2;
		float num8 = 0f;
		for (int num9 = m_points.Count - 2; num9 >= 0; num9--)
		{
			if (m_points.IsIndexValid(num9) && m_points.IsIndexValid(num9 + 1))
			{
				Vector2 a2 = m_points.get_Item(num9 + 1);
				Vector2 b2 = m_points.get_Item(num9);
				float num10 = Duration * Vector2.Distance(a2, b2) / m_allDis;
				num8 += num10;
				float num11 = num8 - num10;
				float num12 = num8;
				float num13 = num11 / Duration;
				float num14 = num12 / Duration;
				if (m_startAtNormalized >= num13 && m_startAtNormalized < num14)
				{
					m_startP = num9;
					m_pieceProgress = (DurationStartAt - num11) / (num12 - num11);
					break;
				}
			}
		}
		for (int i = m_startP; i >= 0; i--)
		{
			if (m_points.IsIndexValid(i) && m_points.IsIndexValid(i + 1))
			{
				Vector2 end = m_points.get_Item(i + 1);
				Vector2 begin = m_points.get_Item(i);
				float dur = Duration * Vector2.Distance(end, begin) / m_allDis;
				transform.localPosition = Vector2.Lerp(end, begin, m_pieceProgress);
				while (m_pieceProgress < 1f)
				{
					m_pieceProgress += Time.unscaledDeltaTime / dur;
					transform.localPosition = Vector2.Lerp(end, begin, m_pieceProgress);
					yield return null;
				}
				m_pieceProgress = 0f;
			}
		}
		SetToEndPos();
		InvokeOnPlayEnd();
	}

	public void SetToEndPos()
	{
		if (IsForward)
		{
			if (m_points.Count > 0)
			{
				transform.localPosition = m_points.get_Item(m_points.Count - 1);
			}
		}
		else if (m_points.Count > 0)
		{
			transform.localPosition = m_points.get_Item(0);
		}
	}

	private void InvokeOnPlayBegin()
	{
		if (m_onPlayBegin != null)
		{
			m_onPlayBegin();
			m_onPlayBegin = null;
		}
	}

	private void InvokeOnPlayEnd()
	{
		if (m_onPlayEnd != null)
		{
			m_onPlayEnd();
			m_onPlayEnd = null;
		}
	}

	public TravelPathDirection GetPathDirection(bool p1 = true)
	{
		if (m_data == null || Path == null || Path.DrawingPoints == null || Path.DrawingPoints.Count <= 1)
		{
			return TravelPathDirection.None;
		}
		Vector2 vector = Path.DrawingPoints.get_Item(0);
		Vector2 vector2 = Path.DrawingPoints.get_Item(Path.DrawingPoints.Count - 1);
		if (Mathf.Abs(vector.x - vector2.x) >= Mathf.Abs(vector.y - vector2.y))
		{
			if (p1)
			{
				if (!(vector.x <= vector2.x))
				{
					return TravelPathDirection.RightToLeft;
				}
				return TravelPathDirection.LeftToRight;
			}
			if (!(vector.x <= vector2.x))
			{
				return TravelPathDirection.LeftToRight;
			}
			return TravelPathDirection.RightToLeft;
		}
		if (p1)
		{
			if (!(vector.y <= vector2.y))
			{
				return TravelPathDirection.TopToDown;
			}
			return TravelPathDirection.DownToTop;
		}
		if (!(vector.y <= vector2.y))
		{
			return TravelPathDirection.DownToTop;
		}
		return TravelPathDirection.TopToDown;
	}
}
