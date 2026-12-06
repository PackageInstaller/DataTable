using System;
using Framework.Helper;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class DragBase : MonoBehaviour
{
	[Header("滑动灵敏度")]
	public float springTheshold = 20f;

	[Header("滑动持续时间")]
	public float duration = 0.2f;

	private BoxCollider _touch;

	private bool _isPressed;

	private bool _inMoving;

	private Action<float, float, float> _update;

	private Action _finish;

	private Vector2 _oriXY;

	private Vector2 _currentXY;

	private string _timerId;

	private void Start()
	{
		_timerId = "Switch" + GetInstanceID();
		_isPressed = false;
		_inMoving = false;
		_touch = gameObject.GetComponent<BoxCollider>();
		if (_touch == null)
		{
			_touch = gameObject.AddComponent<BoxCollider>();
		}
		VecInt2 screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
		_touch.size = new Vector3(screenSize.x, screenSize.y, _touch.size.z);
	}

	private void Update()
	{
	}

	public void RegisterCallBack(Action<float, float, float> update, Action finish)
	{
		_update = update;
		_finish = finish;
	}

	public void OnPress(bool isPressed)
	{
		if (_isPressed != isPressed && !_inMoving)
		{
			_isPressed = isPressed;
			_ = _isPressed;
		}
	}

	private void StopMove()
	{
		_inMoving = false;
		GameTimer.ClearOnce(_timerId, ignoreAction: true);
	}

	private void MovePanel(Vector2 start, Vector2 target)
	{
		Vector2 current = start;
		_inMoving = true;
		GameTimer.CreateOnce(_timerId, duration, (float time, float delta) =>
		{
			float num = time / duration;
			current = num * target + start;
			_update?.Invoke(time, delta, duration);
		}, () =>
		{
			_inMoving = false;
			_finish?.Invoke();
		});
	}
}
