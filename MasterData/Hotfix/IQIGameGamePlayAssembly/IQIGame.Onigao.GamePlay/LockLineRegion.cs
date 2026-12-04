using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LockLineRegion : MonoBehaviour
{
	[SerializeField]
	private Transform _start;

	[SerializeField]
	private Transform _end;

	[SerializeField]
	private LineRenderer _line;

	[SerializeField]
	private Transform _arrow;

	[SerializeField]
	[Min(0f)]
	private float _arcHeight = 1.5f;

	[SerializeField]
	[Range(2f, 64f)]
	private int _segments = 24;

	[SerializeField]
	private Vector3 _arrowEulerOffset;

	private Vector3[] _points;

	private Vector3 _lastStart;

	private Vector3 _lastEnd;

	private bool _dirty = true;

	public Transform startPoint => _start;

	public Transform endPoint => _end;

	private void OnEnable()
	{
		_dirty = true;
	}

	private void OnValidate()
	{
		_segments = Mathf.Clamp(_segments, 2, 64);
		_arcHeight = Mathf.Max(0f, _arcHeight);
		_dirty = true;
	}

	private void LateUpdate()
	{
		if (_start == null || _end == null || _line == null)
		{
			return;
		}
		Vector3 position = _start.position;
		Vector3 position2 = _end.position;
		if (!_dirty && position == _lastStart && position2 == _lastEnd)
		{
			return;
		}
		_dirty = false;
		_lastStart = position;
		_lastEnd = position2;
		if (_points == null || _points.Length != _segments + 1)
		{
			_points = new Vector3[_segments + 1];
		}
		Vector3 vector = (position + position2) * 0.5f + Vector3.up * (2f * _arcHeight);
		for (int i = 0; i <= _segments; i++)
		{
			float num = (float)i / (float)_segments;
			float num2 = 1f - num;
			_points[i] = num2 * num2 * position + 2f * num2 * num * vector + num * num * position2;
		}
		_line.useWorldSpace = true;
		_line.positionCount = _points.Length;
		_line.SetPositions(_points);
		if (_arrow != null)
		{
			bool flag = (position2 - position).sqrMagnitude > 1E-06f;
			_arrow.gameObject.SetActive(flag);
			_arrow.position = position2;
			if (flag)
			{
				_arrow.rotation = Quaternion.LookRotation(position2 - vector) * Quaternion.Euler(_arrowEulerOffset);
			}
		}
	}
}
