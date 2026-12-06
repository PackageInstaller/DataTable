using UnityEngine;

public class XShake : HotBehaviour
{
	private float _tick;

	private float _val;

	private float _min;

	private float _max;

	private bool _shaking;

	private float _speed;

	private float _duration;

	private bool _add = true;

	private CallbackVoid _finished;

	private Vector3 _originPos;

	public override void Update()
	{
		if (!_shaking)
		{
			return;
		}
		_tick += Time.deltaTime;
		if (_tick >= _duration)
		{
			Stop();
			return;
		}
		if (_add && _val >= _max)
		{
			_add = false;
			_val = _max;
		}
		else if (!_add && _val <= _min)
		{
			_add = true;
			_val = _min;
		}
		else
		{
			_val += ((!_add) ? (Time.deltaTime * (0f - _speed)) : (Time.deltaTime * _speed));
		}
		SetPosition(_val);
	}

	public void Play(float range, float duration, int count, CallbackVoid finish = null)
	{
		_originPos = transform.localPosition;
		_val = _originPos.x;
		_min = _val - range;
		_max = _val + range;
		_duration = duration;
		_speed = (float)count * range * 4f / duration;
		_finished = finish;
		_shaking = true;
	}

	private void Stop()
	{
		_shaking = false;
		_tick = 0f;
		_val = 0f;
		if (_finished != null)
		{
			_finished();
		}
		SetPosition(_originPos.x);
	}

	private void SetPosition(float x)
	{
		transform.localPosition = new Vector3(x, _originPos.y, _originPos.z);
	}
}
