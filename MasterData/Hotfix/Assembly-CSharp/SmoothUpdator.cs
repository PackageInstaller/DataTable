using System;
using System.Collections.Generic;
using UnityEngine;

public class SmoothUpdator : IDisposable
{
	private static List<SmoothUpdator> _updatorPool = new List<SmoothUpdator>();

	private static bool _outerUpdate;

	private float _to;

	private float _time;

	private float _speed;

	private float _value;

	private float _epsilon = 0.0001f;

	private Action<float> _updateAction;

	private Action _finishAction;

	private bool _canOuterUpdate;

	private Dictionary<float, Action> _dictListener;

	private List<float> _discards;

	public static SmoothUpdator Create(float from, float to, float time, Action<float> updateAction, Action finishAction, bool canOuterUpdate = true)
	{
		SmoothUpdator smoothUpdator = new SmoothUpdator(from, to, time, updateAction, finishAction, canOuterUpdate);
		_updatorPool.Add(smoothUpdator);
		return smoothUpdator;
	}

	public static Action EnterOuterUpdate()
	{
		_outerUpdate = true;
		return OuterUpdateExec;
	}

	public static void ExitOuterUpdate()
	{
		_outerUpdate = false;
	}

	public static void Update()
	{
		UpdateExec(innerUpdate: true, !_outerUpdate);
	}

	public static void Clear()
	{
		_updatorPool.Clear();
	}

	public static void Remove(SmoothUpdator su)
	{
		for (int num = _updatorPool.Count - 1; num >= 0; num--)
		{
			_updatorPool.get_Item(num);
			if (_updatorPool.get_Item(num) == su)
			{
				_updatorPool.RemoveAt(num);
				break;
			}
		}
	}

	public void AddListener(float cond, Action action)
	{
		if (_dictListener == null)
		{
			_dictListener = new Dictionary<float, Action>();
		}
		if (_discards == null)
		{
			_discards = new List<float>();
		}
		if (_dictListener.TryGetValue(cond, out var _))
		{
			_dictListener.set_Item(cond, action);
		}
		else
		{
			_dictListener.Add(cond, action);
		}
	}

	public void CancelUpdate()
	{
		_updateAction = null;
		_dictListener.Clear();
	}

	public void SetEpsilon(float epsilon)
	{
		_epsilon = epsilon;
	}

	public void Dispose()
	{
	}

	private static void OuterUpdateExec()
	{
		UpdateExec(innerUpdate: false, outerUpdate: true);
	}

	private static void UpdateExec(bool innerUpdate, bool outerUpdate)
	{
		for (int num = _updatorPool.Count - 1; num >= 0; num--)
		{
			SmoothUpdator smoothUpdator = _updatorPool.get_Item(num);
			if ((outerUpdate && smoothUpdator._canOuterUpdate) || (innerUpdate && !smoothUpdator._canOuterUpdate))
			{
				smoothUpdator.Tick();
				if (smoothUpdator.IsFinished())
				{
					_updatorPool.RemoveAt(num);
				}
			}
		}
	}

	private SmoothUpdator(float from, float to, float time, Action<float> updateAction, Action finishAction, bool canOuterUpdate)
	{
		_value = from;
		_to = to;
		_time = time;
		_updateAction = updateAction;
		_finishAction = finishAction;
		_canOuterUpdate = canOuterUpdate;
	}

	private bool IsFinished()
	{
		return Mathf.Abs(_value - _to) < _epsilon;
	}

	private void Tick()
	{
		_value = Mathf.SmoothDamp(_value, _to, ref _speed, _time);
		_updateAction?.Invoke(_value);
		if (_dictListener != null)
		{
			foreach (KeyValuePair<float, Action> item in _dictListener)
			{
				if (_value >= item.Key)
				{
					item.Value?.Invoke();
					_discards.Add(item.Key);
				}
			}
			for (int i = 0; i < _discards.Count; i++)
			{
				_dictListener.Remove(_discards.get_Item(i));
			}
			_discards.Clear();
		}
		if (IsFinished())
		{
			_finishAction?.Invoke();
		}
	}
}
