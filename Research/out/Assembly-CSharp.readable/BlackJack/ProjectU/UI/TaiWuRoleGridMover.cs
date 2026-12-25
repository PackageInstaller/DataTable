using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuRoleGridMover : MonoBehaviour
{
	public delegate bool TryGetGridPositionDelegate(Vector2Int p1, out Vector3 p2);

	public delegate void MoveFrameHandler(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4);

	public delegate void ReachGridHandler(Vector2Int p1, Vector3 p2, Vector3 p3, Vector3 p4);

	public delegate void MoveSegmentCompleteHandler(Vector2Int p1, Vector3 p2, Vector3 p3, Vector3 p4);

	public delegate void MoveCompleteHandler(Vector3 p1, Vector3 p2);

	private Coroutine m_moveCoroutine;

	public bool IsPlaying => m_moveCoroutine != null;

	public void StopMove()
	{
		if (m_moveCoroutine != null)
		{
			StopCoroutine(m_moveCoroutine);
			m_moveCoroutine = null;
		}
	}

	public void PlayMove(IList<Vector2Int> p1, TryGetGridPositionDelegate p2, TaiWuMoveConfig p3, MoveFrameHandler p4, ReachGridHandler p5, MoveSegmentCompleteHandler p6, MoveCompleteHandler p7)
	{
		StopMove();
		m_moveCoroutine = StartCoroutine(PlayMoveInternal(p1, p2, p3, p4, p5, p6, p7));
	}

	public static void BuildManhattanPath(Vector2Int p1, Vector2Int p2, List<Vector2Int> p3)
	{
		if (p3 != null)
		{
			p3.Clear();
			AppendManhattanPathSegment(p1, p2, p3);
		}
	}

	public static void BuildManhattanPathThroughPoints(Vector2Int p1, Vector2Int p2, IList<Vector2Int> p3, List<Vector2Int> p4)
	{
		if (p4 == null)
		{
			return;
		}
		p4.Clear();
		Vector2Int p5 = p1;
		if (p3 != null)
		{
			for (int i = 0; i < p3.Count; i++)
			{
				if (!(p3.get_Item(i) == p2))
				{
					AppendManhattanPathSegment(p5, p3.get_Item(i), p4);
					p5 = p3.get_Item(i);
				}
			}
		}
		AppendManhattanPathSegment(p5, p2, p4);
	}

	private static void AppendManhattanPathSegment(Vector2Int p1, Vector2Int p2, List<Vector2Int> p3)
	{
		if (p3 == null)
		{
			return;
		}
		if (p3.Count == 0 || p3.get_Item(p3.Count - 1) != p1)
		{
			p3.Add(p1);
		}
		if (p1.x != p2.x)
		{
			int num = ((p1.x < p2.x) ? 1 : (-1));
			for (int i = p1.x + num; i != p2.x + num; i += num)
			{
				p3.Add(new Vector2Int(i, p1.y));
			}
		}
		if (p1.y != p2.y)
		{
			int num2 = ((p1.y < p2.y) ? 1 : (-1));
			for (int j = p1.y + num2; j != p2.y + num2; j += num2)
			{
				p3.Add(new Vector2Int(p2.x, j));
			}
		}
	}

	private IEnumerator PlayMoveInternal(IList<Vector2Int> p1, TryGetGridPositionDelegate p2, TaiWuMoveConfig p3, MoveFrameHandler p4, ReachGridHandler p5, MoveSegmentCompleteHandler p6, MoveCompleteHandler p7)
	{
		if (p1 == null || p1.Count == 0 || p2 == null)
		{
			m_moveCoroutine = null;
			p7?.Invoke(Vector3.zero, Vector3.right);
			yield break;
		}
		if (!p2(p1.get_Item(0), out var p8))
		{
			m_moveCoroutine = null;
			p7?.Invoke(Vector3.zero, Vector3.right);
			yield break;
		}
		Vector3 vector = Vector3.right;
		if (p1.Count > 1 && p2(p1.get_Item(1), out var p9))
		{
			vector = p9 - p8;
		}
		p4?.Invoke(p8, p8, Vector3.zero, vector);
		if (p1.Count == 1)
		{
			m_moveCoroutine = null;
			p7?.Invoke(p8, vector);
			yield break;
		}
		float segmentDuration = ((p3 != null) ? Mathf.Max(0.01f, p3.segmentDuration) : 0.4f);
		AnimationCurve progressCurve = ((p3 != null) ? p3.progressCurve : null);
		AnimationCurve heightCurve = ((p3 != null) ? p3.heightCurve : null);
		TaiWuMapMoveStyle style = ((p3 != null) ? p3.style : TaiWuMapMoveStyle.Line);
		float jumpHeight = ((p3 != null) ? p3.jumpHeight : 0f);
		float arriveEffectProgress = ((p3 != null) ? Mathf.Clamp01(p3.arriveEffectProgress) : 0.9f);
		Vector3 lastMoveDirection = vector;
		for (int i = 1; i < p1.Count; i++)
		{
			Vector3 start = p8;
			if (!p2(p1.get_Item(i), out var end))
			{
				continue;
			}
			Vector3 moveDirection = end - start;
			lastMoveDirection = moveDirection;
			Vector3 previousGroundPosition = start;
			bool hasPlayedReachEffect = false;
			float timer = 0f;
			while (timer < segmentDuration)
			{
				float p10 = Mathf.Clamp01(timer / segmentDuration);
				float num = EvaluateCurve(progressCurve, p10);
				Vector3 vector2 = Vector3.LerpUnclamped(start, end, num);
				Vector3 vector3 = vector2;
				if (style == TaiWuMapMoveStyle.JumpWithPause)
				{
					float num2 = EvaluateCurve(heightCurve, num);
					vector3 += Vector3.up * jumpHeight * num2;
				}
				p4?.Invoke(vector2, vector3, vector2 - previousGroundPosition, moveDirection);
				if (!hasPlayedReachEffect && num >= arriveEffectProgress)
				{
					hasPlayedReachEffect = true;
					p5?.Invoke(p1.get_Item(i), vector2, vector3, moveDirection);
				}
				previousGroundPosition = vector2;
				timer += Time.deltaTime;
				yield return null;
			}
			p4?.Invoke(end, end, end - previousGroundPosition, moveDirection);
			if (!hasPlayedReachEffect)
			{
				p5?.Invoke(p1.get_Item(i), end, end, moveDirection);
			}
			p6?.Invoke(p1.get_Item(i), end, end, moveDirection);
			p8 = end;
			end = default;
		}
		m_moveCoroutine = null;
		p7?.Invoke(p8, lastMoveDirection);
	}

	private static float EvaluateCurve(AnimationCurve p1, float p2)
	{
		if (p1 == null || p1.length == 0)
		{
			return p2;
		}
		return p1.Evaluate(p2);
	}
}
