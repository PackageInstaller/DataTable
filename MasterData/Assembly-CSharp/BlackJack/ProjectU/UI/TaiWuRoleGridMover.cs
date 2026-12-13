using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuRoleGridMover : MonoBehaviour
{
	public delegate bool TryGetGridPositionDelegate(Vector2Int _1, out Vector3 _1);

	public delegate void MoveFrameHandler(Vector3 _1, Vector3 _1, Vector3 _1, Vector3 _1);

	public delegate void ReachGridHandler(Vector2Int _1, Vector3 _1, Vector3 _1, Vector3 _1);

	public delegate void MoveSegmentCompleteHandler(Vector2Int _1, Vector3 _1, Vector3 _1, Vector3 _1);

	public delegate void MoveCompleteHandler(Vector3 _1, Vector3 _1);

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

	public void PlayMove(IList<Vector2Int> _1, TryGetGridPositionDelegate _1, TaiWuMoveConfig _1, MoveFrameHandler _1, ReachGridHandler _1, MoveSegmentCompleteHandler _1, MoveCompleteHandler _1)
	{
		StopMove();
		m_moveCoroutine = StartCoroutine(PlayMoveInternal(_1, _1, _1, _1, _1, _1, _1));
	}

	public static void BuildManhattanPath(Vector2Int _1, Vector2Int _1, List<Vector2Int> _1)
	{
		if (_1 != null)
		{
			_1.Clear();
			AppendManhattanPathSegment(_1, _1, _1);
		}
	}

	public static void BuildManhattanPathThroughPoints(Vector2Int _1, Vector2Int _1, IList<Vector2Int> _1, List<Vector2Int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		_1.Clear();
		Vector2Int vector2Int = _1;
		if (_1 != null)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				if (!(_1.get_Item(i) == _1))
				{
					AppendManhattanPathSegment(vector2Int, _1.get_Item(i), _1);
					vector2Int = _1.get_Item(i);
				}
			}
		}
		AppendManhattanPathSegment(vector2Int, _1, _1);
	}

	private static void AppendManhattanPathSegment(Vector2Int _1, Vector2Int _1, List<Vector2Int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Count == 0 || _1.get_Item(_1.Count - 1) != _1)
		{
			_1.Add(_1);
		}
		if (_1.x != _1.x)
		{
			int num = ((_1.x < _1.x) ? 1 : (-1));
			for (int i = _1.x + num; i != _1.x + num; i += num)
			{
				_1.Add(new Vector2Int(i, _1.y));
			}
		}
		if (_1.y != _1.y)
		{
			int num2 = ((_1.y < _1.y) ? 1 : (-1));
			for (int j = _1.y + num2; j != _1.y + num2; j += num2)
			{
				_1.Add(new Vector2Int(_1.x, j));
			}
		}
	}

	private IEnumerator PlayMoveInternal(IList<Vector2Int> _1, TryGetGridPositionDelegate _1, TaiWuMoveConfig _1, MoveFrameHandler _1, ReachGridHandler _1, MoveSegmentCompleteHandler _1, MoveCompleteHandler _1)
	{
		if (_1 == null || _1.Count == 0 || _1 == null)
		{
			m_moveCoroutine = null;
			_1?.Invoke(Vector3.zero, Vector3.right);
			yield break;
		}
		if (!_1(_1.get_Item(0), out var _2))
		{
			m_moveCoroutine = null;
			_1?.Invoke(Vector3.zero, Vector3.right);
			yield break;
		}
		Vector3 vector = Vector3.right;
		if (_1.Count > 1 && _1(_1.get_Item(1), out var _3))
		{
			vector = _3 - _2;
		}
		_1?.Invoke(_2, _2, Vector3.zero, vector);
		if (_1.Count == 1)
		{
			m_moveCoroutine = null;
			_1?.Invoke(_2, vector);
			yield break;
		}
		float segmentDuration = ((_1 != null) ? Mathf.Max(0.01f, _1.segmentDuration) : 0.4f);
		AnimationCurve progressCurve = ((_1 != null) ? _1.progressCurve : null);
		AnimationCurve heightCurve = ((_1 != null) ? _1.heightCurve : null);
		TaiWuMapMoveStyle style = ((_1 != null) ? _1.style : TaiWuMapMoveStyle.Line);
		float jumpHeight = ((_1 != null) ? _1.jumpHeight : 0f);
		float arriveEffectProgress = ((_1 != null) ? Mathf.Clamp01(_1.arriveEffectProgress) : 0.9f);
		Vector3 lastMoveDirection = vector;
		for (int i = 1; i < _1.Count; i++)
		{
			Vector3 start = _2;
			if (!_1(_1.get_Item(i), out var end))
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
				float num = Mathf.Clamp01(timer / segmentDuration);
				float num2 = EvaluateCurve(progressCurve, num);
				Vector3 vector2 = Vector3.LerpUnclamped(start, end, num2);
				Vector3 vector3 = vector2;
				if (style == TaiWuMapMoveStyle.JumpWithPause)
				{
					float num3 = EvaluateCurve(heightCurve, num2);
					vector3 += Vector3.up * jumpHeight * num3;
				}
				_1?.Invoke(vector2, vector3, vector2 - previousGroundPosition, moveDirection);
				if (!hasPlayedReachEffect && num2 >= arriveEffectProgress)
				{
					hasPlayedReachEffect = true;
					_1?.Invoke(_1.get_Item(i), vector2, vector3, moveDirection);
				}
				previousGroundPosition = vector2;
				timer += Time.deltaTime;
				yield return null;
			}
			_1?.Invoke(end, end, end - previousGroundPosition, moveDirection);
			if (!hasPlayedReachEffect)
			{
				_1?.Invoke(_1.get_Item(i), end, end, moveDirection);
			}
			_1?.Invoke(_1.get_Item(i), end, end, moveDirection);
			_2 = end;
			end = default;
		}
		m_moveCoroutine = null;
		_1?.Invoke(_2, lastMoveDirection);
	}

	private static float EvaluateCurve(AnimationCurve _1, float _1)
	{
		if (_1 == null || _1.length == 0)
		{
			return _1;
		}
		return _1.Evaluate(_1);
	}
}
